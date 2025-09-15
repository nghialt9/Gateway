using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.Card;
using Plugins.ApplicationGateway.Models.CAS;
using Plugins.ApplicationGateway.Models.Disbursement;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using ServiceStack.Text;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Timer = System.Timers.Timer;

namespace Plugins.ApplicationGateway.Business
{
    public static class ApplicationBusiness
    {
        private static readonly SemaphoreSlim DownloadGate = new SemaphoreSlim(50, 50);
        internal static readonly Timer TimerProcessData;
        private static readonly Semaphore SemaphoreProcessData = new Semaphore(10, 10, FunctionBase.GetGUID());
        private static readonly int TimeRetry = PluginSetting.Get<int>(PluginSettingEnum.TimeRetry);
        private static readonly ConcurrentDictionary<string, string> InProcessDictionary = new ConcurrentDictionary<string, string>();
        private static readonly int SecondRetryManual = 60;
        private static readonly string LinkDefault = PluginSetting.Get(PluginSettingEnum.LinkDefault);
        private static readonly string RejectNotifyVnPay = PluginSetting.Get(PluginSettingEnum.RejectNotifyVnPay);
        private static readonly string SendbackNotifyVnPay = PluginSetting.Get(PluginSettingEnum.SendbackNotifyVnPay);
        private static readonly string SendbackNotifyCSEmail = PluginSetting.Get(PluginSettingEnum.SendbackNotifyCSEmail);
        private static readonly string SendbackNotifyCS = PluginSetting.Get(PluginSettingEnum.SendbackNotifyCS);
        private static readonly string SendbackNotifyCSEmailTitle = "Kết quả phê duyệt Hồ Sơ {0}";
        private static readonly SemaphoreSlim WorkerGate = new SemaphoreSlim(20, 20);

        static ApplicationBusiness()
        {
            TimerProcessData = new Timer(UnitEnum.Minute * 1);
            TimerProcessData.Elapsed += Process;
            TimerProcessData.AutoReset = true;
            TimerProcessData.Start();

            LogController.LogInfo("Starting F1RetryWorker on a background thread...");

            Task.Run(() =>
            {
                try
                {
                    F1RetryWorker worker = new F1RetryWorker();
                    worker.Start();
                }
                catch (Exception ex)
                {
                    LogController.LogError($"The F1RetryWorker has crashed unexpectedly - {ex}");
                }
            });
        }

        public static void Initialize()
        {
        }

        //tránh 2 luồng xử lý cùng một key
        private sealed class Gate
        {
            internal readonly SemaphoreSlim Sem = new SemaphoreSlim(1, 1);
            internal int RefCount; // số holder + waiter
        }

        private static readonly ConcurrentDictionary<string, Gate> KeyGates =
            new ConcurrentDictionary<string, Gate>(StringComparer.Ordinal);

        private static void WithKeyGate(string key, Action work)
        {
            LogController.LogInfo($"[{key}] entered gate…");
            var gate = KeyGates.GetOrAdd(key, _ => new Gate());
            Interlocked.Increment(ref gate.RefCount);   // có thêm 1 bên dùng khóa này

            gate.Sem.Wait();                            // vào vùng tới hạn
            try
            {
                work();
            }
            finally
            {
                LogController.LogInfo($"[{key}] living gate…");
                gate.Sem.Release();                     // nhả cho waiter tiếp theo (nếu có)

                // giảm ref; nếu không còn ai (==0) thì mới gỡ và Dispose semaphore
                if (Interlocked.Decrement(ref gate.RefCount) == 0)
                {
                    Gate removed;
                    if (KeyGates.TryRemove(key, out removed) && ReferenceEquals(removed, gate))
                    {
                        removed.Sem.Dispose();
                    }
                }
            }
        }

        private static void FireAndForgetKeyed(string key, Action action)
        {
            _ = Task.Run(async () =>
            {
                string token = null;
                try
                {
                    // 1) lấy khoá phân tán theo key (nếu node khác đã giữ thì bỏ qua)
                    if (!RedisDistributedLock.TryAcquire($"pp:{key}", out token))
                    {
                        LogController.LogInfo($"Skip {key} because distributed lock is held.");
                        return;
                    }
                    LogController.LogInfo($"[{key}] waiting gate…");
                    // 2) giới hạn song song trong tiến trình như cũ
                    await WorkerGate.WaitAsync().ConfigureAwait(false);
                    try
                    {
                        // 3) khoá in-process để tránh 2 task cùng key trong cùng node
                        WithKeyGate(key, action);
                    }
                    finally
                    {
                        WorkerGate.Release();
                    }
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                }
                finally
                {
                    // 4) nhả khoá phân tán
                    if (!string.IsNullOrEmpty(token))
                        RedisDistributedLock.Release($"pp:{key}", token);
                }
            });
        }

        private static void Process(object source, ElapsedEventArgs e)
        {
            TimerProcessData.Stop();
            LogController.LogInfo("TimerProcessData.Stop()");
            try
            {
                //process cms
                List<ProcessData> cmsDatas = CacheBase.Receive<ProcessData>()
                    .Where(i => i.TimesRetry > 0 && i.ProcessType == F1UpdateTypeEnum.CMS && i.ExecuteAt <= DateTime.Now)
                    .ToList();
                LogController.LogInfo($"cmsDatas : {FunctionBase.Serialize(cmsDatas)}");

                if (cmsDatas.Count > 0)
                {
                    foreach (ProcessData cmsData in cmsDatas)
                    {
                        // Fire-and-forget under throttle
                        FireAndForgetKeyed(cmsData.ApplicationNumber, () =>
                        {
                            try
                            {
                                bool result = CreateAccountCMS(cmsData, out bool removeCache);
                                LogController.LogInfo($"CreateAccountCMS result : {result}");
                                if (result || removeCache || FunctionBase.IsNullOrWhiteSpace(cmsData.AccountNumber) == false)
                                {
                                    SendDOPCallback(cmsData.ApplicationNumber, cmsData.PhoneNumber, "", cmsData.AccountNumber, 0, FunctionBase.GetCurrentDateTime(), "", "", "", cmsData.SchemeCode.ToString(), cmsData.ApprovedLimit);
                                    CacheBase.Remove<ProcessData>(cmsData.ApplicationNumber);
                                }
                                else
                                {
                                    cmsData.ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual);
                                    cmsData.TimesRetry = cmsData.TimesRetry > 0 ? cmsData.TimesRetry - 1 : 0;
                                    CacheBase.Update(cmsData.ApplicationNumber, cmsData);
                                    LogController.LogInfo($"Update cmsData data : {FunctionBase.Serialize(cmsData)}");
                                }
                            }
                            catch (Exception ex)
                            {
                                LogController.LogError(new Exception($"CreateAccountCMS failed for key={cmsData?.ApplicationNumber}", ex));
                            }
                        });
                    }
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                TimerProcessData.Start();
                LogController.LogInfo("TimerProcessData.Start()");
            }
        }

        private static bool CreateAccountCMS(ProcessData cmsData, out bool removeCache)
        {
            removeCache = false;
            try
            {
                // TODO: check function ODS : select sys_dwh_prd.api_data_intergration_pkg.check_exists_app_on_cms_fasmo_func(:ApplicationNumber) from dual; ,  0: tao account CMS, 1: khong tao account CMS
                if (ODSContext.CheckExistCMSByApplicationNumber(cmsData.ApplicationNumber) == false)
                {
                    LogController.LogTrace(cmsData.RequestId, $"Account with {cmsData.ApplicationNumber} existed on CMS");
                    removeCache = true;

                    return false;
                }

                LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplicationByAppl(cmsData.ApplicationNumber);
                ApplicationData application = BuildApplicationCMS(loanApplication, cmsData);

                bool result = CMSBusiness.RegisterCard(application, out string message, out string accountNumber);

                if (result == false)
                {
                    message = $"Send to CMS failure. {message}";
                    LogController.LogTrace(cmsData.RequestId, message);
                    return false;
                }
                //Update Redis
                cmsData.AccountNumber = accountNumber;

                result = CMSBusiness.SyncDataBoToFE(cmsData.RequestId, application.CardId, out message);

                if (result == false)
                {
                    message = $"Sync Data from Bo To FE failure. {message}";
                    LogController.LogTrace(cmsData.RequestId, message);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(cmsData.RequestId, ex);
                return false;
            }
        }

        private static bool SetDataToCMS(ProcessData processData)
        {
            F1SchemeLimitData f1SchemeLimitData = ODSContext.GetSchemeLimit(processData.ApplicationNumber);
            LogController.LogTrace(processData.RequestId,
                $"Get F1SchemeLimitData {FunctionBase.Serialize(f1SchemeLimitData)}");

            if (f1SchemeLimitData != null)
            {
                processData.CIFNumber = f1SchemeLimitData.Cif_Number;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Process create account cms and econtract
        /// </summary>
        /// <param name="guidId"></param>
        /// <param name="appl"></param>
        /// <param name="schemeCode"></param>
        /// <param name="requestId"></param>
        /// <param name="updateType"></param>
        /// <param name="limit"></param>
        /// <param name="scheme"></param>
        private static void ProcessAutoApproved(ProcessData processCMSData)
        {
            try
            {
                bool result = CreateAccountCMS(processCMSData, out bool removeCache);
                LogController.LogInfo($"CreateAccountCMS result : {result}");
                if (result || removeCache || FunctionBase.IsNullOrWhiteSpace(processCMSData.AccountNumber) == false)
                {
                    SendDOPCallback(processCMSData.ApplicationNumber, processCMSData.PhoneNumber, "", processCMSData.AccountNumber, 0, FunctionBase.GetCurrentDateTime(), "", "", "", processCMSData.SchemeCode.ToString(), processCMSData.ApprovedLimit);
                    CacheBase.Remove<ProcessData>(processCMSData.ApplicationNumber);
                }
                else if (FunctionBase.IsNullOrWhiteSpace(processCMSData.AccountNumber))
                {
                    processCMSData.ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual);
                    processCMSData.TimesRetry = TimeRetry;
                    CacheBase.Update(processCMSData.ApplicationNumber, processCMSData);
                    LogController.LogInfo($"Update cmsData data : {FunctionBase.Serialize(processCMSData)}");
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(processCMSData.RequestId, ex);
            }
        }

        // retry khi call API fail, không chạy khi lần đầu add vào (api AAUpdateFunction),  -> thêm key hoặc set timesRetry về 0.
        public static bool CMSCreate(string requestId, string appl, int source, int prevSource, bool isDopCallbackAccount = false)
        {
            try
            {
                //process cms
                ProcessData cmsData = CacheBase.Receive<ProcessData>()
                    .FirstOrDefault(i => i.ApplicationNumber == appl);

                // return not found
                if (cmsData == null)
                {
                    LogController.LogTrace(requestId, $"Not found ProcessData {appl} in cache");
                    return false;
                }

                //set TimeRetry = TimeRetry Config while call api
                cmsData.TimesRetry = TimeRetry;
                cmsData.Source = source;
                cmsData.PreviousSource = prevSource;

                // Split Thread
                Thread thread = SpawnThread(
                    SemaphoreProcessData,
                    () =>
                    {
                        bool result = CreateAccountCMS(cmsData, out bool removeCache);

                        //if create cms fail then add record into InProcessCMSDictionary to retry
                        if (result || removeCache || FunctionBase.IsNullOrWhiteSpace(cmsData.AccountNumber) == false)
                        {
                            if (isDopCallbackAccount)
                            {
                                SendDOPCallback(cmsData.ApplicationNumber, cmsData.PhoneNumber, "", cmsData.AccountNumber, 0, FunctionBase.GetCurrentDateTime(), "", "", "", cmsData.SchemeCode.ToString(), cmsData.ApprovedLimit);
                            }
                            CacheBase.Remove<ProcessData>(cmsData.ApplicationNumber);
                            return;
                        }

                        cmsData.ProcessType = F1UpdateTypeEnum.CMS;
                        cmsData.ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual);
                        cmsData.TimesRetry = cmsData.TimesRetry > 0 ? cmsData.TimesRetry - 1 : 0;
                        CacheBase.Update(cmsData.ApplicationNumber, cmsData);
                    });
                thread.Start();

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestId, ex);
                return false;
            }
        }

        private static readonly List<string> OnlineDocuments = new List<string>
        {
            "D003",
            "D004",
            "D005",
            "D012"
        };

        public static ApplicationData GetApplication(string applicationGUID)
        {
            if (string.IsNullOrWhiteSpace(applicationGUID) ||
                applicationGUID.Length != 32)
            {
                return null;
            }

            return ApplicationContext.GetApplication(applicationGUID);
        }

        public static bool CreateApplication(
            ApplicationRequestData request,
            out string message)
        {
            bool result = ValidateApplication(request, out message);
            if (result == false)
            {
                return false;
            }

            if (IsExist(
                request.PersonalInfo.IdentityNumber,
                request.PersonalInfo.PhoneNumber,
                out ApplicationData application))
            {
                request.ApplicationGUID = application.ApplicationGUID;
                request.ApplicationNumber = application.ApplicationNumber;
                return true;
            }

            SetDefaultFields(request);
            StandardizeApplication(request);
            _ = DownloadDocuments(request);

            // Save Application
            request.ApplicationGUID = FunctionBase.GetGUID();
            SaveApplication(request);

            // Submit to CAS
            result = new F1SoapService(request.RequestID).CreateApplication(
                request,
                out string applicationNumber,
                out string customerNumber,
                out message);

            if (result)
            {
                // Update Application
                request.ApplicationNumber = applicationNumber;
                request.CustomerNumber = customerNumber;

                return SaveApplication(request);
            }

            return true;
        }

        public static bool UpdateApplication(ApplicationRequestData request, out string message)
        {
            bool result = ValidateExistApplication(request, out message);
            if (result == false)
            {
                return false;
            }

            ApplicationData application = GetApplication(request.ApplicationGUID);
            if (application == null)
            {
                message = "Application not found";
                return false;
            }

            if (application.ApplicationStage != F1StageEnum.SendBack)
            {
                message = $"Application status invalid ({application.ApplicationStage})";
                return false;
            }

            // Re-Submit to CAS, Create New
            if (string.IsNullOrWhiteSpace(application.ApplicationNumber))
            {
                //resubmit goi lai cas 1 lan nua . Can check lai
                return ReSubmit(request.RequestID, application);
            }

            // Update
            MergeFields(request, application);
            StandardizeApplication(request);
            _ = DownloadDocuments(request);

            result = new F1SoapService(request.RequestID).UpdateApplication(request, out message);
            if (result == false)
            {
                return false;
            }

            return SaveApplication(request);
        }

        public static bool ReSubmit(string requestID, ApplicationData application)
        {
            ApplicationRequestData request = new ApplicationRequestData();
            request.RequestID = requestID;
            request.ApplicationGUID = application.ApplicationGUID;

            request.PersonalInfo = new ApplicationPersonalData();
            request.PersonalInfo.FullName = application.FullName;
            request.PersonalInfo.Gender = application.Gender;
            request.PersonalInfo.BirthDay = application.BirthDay;
            request.PersonalInfo.PhoneNumber = application.PhoneNumber;
            request.PersonalInfo.Email = application.Email;
            request.PersonalInfo.IdentityNumber = application.IdentityNumber;
            request.PersonalInfo.OldIdentityNumber = application.OldIdentityNumber;
            request.PersonalInfo.IssueDate = application.IssueDate;
            request.PersonalInfo.IssuePlace = application.IssuePlace;

            request.CompanyInfo = new ApplicationCompanyData();
            request.CompanyInfo.CompanyName = application.CompanyName;
            request.CompanyInfo.PhoneNumber = application.CompanyPhoneNumber;
            request.CompanyInfo.JobTitle = application.JobTitle;
            request.CompanyInfo.NetSalary = application.NetSalary;
            request.CompanyInfo.YearInJob = application.YearInJob;
            request.CompanyInfo.MonthInJob = application.MonthInJob;
            request.CompanyInfo.YearInProfession = application.YearInProfession;
            request.CompanyInfo.MonthInProfession = application.MonthInProfession;

            request.CardInfo = new ApplicationCardData();
            request.CardInfo.EmbossingName = application.EmbossingName;
            request.CardInfo.CardType = application.CardType;
            request.CardInfo.CardDeliveryAddress = application.CardDeliveryAddress;
            request.CardInfo.PaymentDueDate = application.PaymentDueDate;

            request.AddressInfo = new List<ApplicationAddressData>();

            ApplicationAddressData homeAddress = new ApplicationAddressData();
            homeAddress.AddressType = F1AddressTypeEnum.PermanentAddress;
            homeAddress.Street = application.HomeStreet;
            homeAddress.WardCode = application.HomeWardCode;
            homeAddress.DistrictCode = application.HomeDistrictCode;
            homeAddress.CityCode = application.HomeCityCode;
            request.AddressInfo.Add(homeAddress);

            ApplicationAddressData alternativeAddress = new ApplicationAddressData();
            alternativeAddress.AddressType = F1AddressTypeEnum.ResidentialAddress;
            alternativeAddress.Street = application.AlternativeStreet;
            alternativeAddress.WardCode = application.AlternativeWardCode;
            alternativeAddress.DistrictCode = application.AlternativeDistrictCode;
            alternativeAddress.CityCode = application.AlternativeCityCode;
            request.AddressInfo.Add(alternativeAddress);

            ApplicationAddressData companyAddress = new ApplicationAddressData();
            companyAddress.AddressType = F1AddressTypeEnum.OfficeAddress;
            companyAddress.Street = application.CompanyStreet;
            companyAddress.WardCode = application.CompanyWardCode;
            companyAddress.DistrictCode = application.CompanyDistrictCode;
            companyAddress.CityCode = application.CompanyCityCode;
            request.AddressInfo.Add(companyAddress);

            request.ReferenceInfo = new List<ApplicationReferenceRequestData>();
            foreach (ApplicationReferenceData reference in application.References)
            {
                ApplicationReferenceRequestData person = new ApplicationReferenceRequestData();
                person.FullName = reference.FullName;
                person.Email = reference.Email;
                person.PhoneNumber = reference.PhoneNumber;
                person.Relationship = reference.Relationship;

                request.ReferenceInfo.Add(person);
            }

            request.DocumentInfo = new List<ApplicationDocumentRequestData>();
            foreach (ApplicationDocumentData document in application.Documents)
            {
                ApplicationDocumentRequestData item = new ApplicationDocumentRequestData();
                item.DocumentType = document.DocumentType;
                item.DocumentName = document.DocumentName;
                item.DocumentContent = document.DocumentContent;

                AmazonBusiness.Download(document.DocumentContent, out byte[] content);
                if (item.IsPortableDocumentFormat)
                {
                    item.File = content;
                }
                else
                {
                    ImageData image = new ImageData();
                    image.Link = document.DocumentContent;
                    image.Image = ImageBusiness.GetImageFromBinary(content);
                    image.SortOrder = item.SortOrder;

                    item.Image = image;
                }

                request.DocumentInfo.Add(item);
            }

            // Submit to CAS
            StandardizeApplication(request);
            bool result = new F1SoapService(request.RequestID).CreateApplication(
                request,
                out string applicationNumber,
                out string customerNumber,
                out _);

            if (result)
            {
                // Update Application
                request.ApplicationNumber = applicationNumber;
                request.CustomerNumber = customerNumber;
                return SaveApplication(request);
            }

            return false;
        }

        /// <summary>
        /// Process sync data or push notify to partner
        /// </summary>
        /// <param name="requestID"></param>
        /// <param name="onlineData"></param>
        /// <returns></returns>
        public static bool SyncApplication(string requestID, OnlineData onlineData, out DOPApplicationSyncData dopApplicationSyncData)
        {
            dopApplicationSyncData = null;
            bool result = false;
            string status = string.Empty;

            if (onlineData.ListApproved?.Count > 0)
            {
                foreach (ApplicationSyncData applicationSyncData in onlineData.ListApproved)
                {
                    switch (applicationSyncData.Source)
                    {
                        case SourceTypeEnum.TinApp:

                            ProcessData processCMSData = new ProcessData
                            {
                                ApplicationNumber = applicationSyncData.SubmittedApplicationNumber,
                                SchemeCode = 0,
                                GuiId = applicationSyncData.Id.ToString(),
                                ApprovedLimit = FunctionBase.ConvertToInteger(applicationSyncData.ApprovedLimit.ToString()),
                                RequestId = requestID,
                                PhoneNumber = applicationSyncData.PersonalInfo_PhoneNumber,
                                TimesRetry = 0,
                                ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual),
                                ProcessType = F1UpdateTypeEnum.CMS,
                                Source = applicationSyncData.Source,
                                PreviousSource = applicationSyncData.PreviousSource,
                                IsDigitalCard = false
                            };

                            SetDataToCMS(processCMSData);
                            CacheBase.Insert(processCMSData.ApplicationNumber, processCMSData);
                            // Fire-and-forget under throttle
                            FireAndForgetKeyed(applicationSyncData.SubmittedApplicationNumber, () =>
                            {
                                try
                                {
                                    ProcessAutoApproved(processCMSData);
                                }
                                catch (Exception ex)
                                {
                                    LogController.LogError(new Exception($"ProcessAutoApproved failed for key={applicationSyncData.SubmittedApplicationNumber}", ex));
                                }
                            });

                            break;


                    }
                }
            }

            if (onlineData.ListSenback?.Count > 0)
            {
                foreach (ApplicationSyncData applicationSyncData in onlineData.ListSenback)
                {
                    switch (applicationSyncData.Source)
                    {
                        case SourceTypeEnum.TinApp:
                            string flagMigrate = applicationSyncData.PreviousSource == SourceTypeEnum.CustomerMobile ? "1" : "0";
                            new ESBService(FunctionBase.GetGUID()).SendBackInfoToVnpay(
                                applicationSyncData.Id.ToString(),
                                applicationSyncData.PersonalInfo_PhoneNumber,
                                null,
                                "1",
                                null,
                                CASStatusEnum.SendBack,
                                flagMigrate);

                            ESBService.PushNotificationVnpay(applicationSyncData.Id.ToString(), applicationSyncData.PersonalInfo_PhoneNumber, string.Format(SendbackNotifyVnPay, applicationSyncData.Note), "NOTIFICATION");
                            SendEmailNotify(string.Format(SendbackNotifyCSEmailTitle, applicationSyncData.SubmittedApplicationNumber),
                                SendbackNotifyCSEmail,
                                string.Format(SendbackNotifyCS, applicationSyncData.SubmittedApplicationNumber, applicationSyncData.PersonalInfo_FullName, applicationSyncData.Note));

                            break;
                    }
                }
            }

            if (onlineData.ListRejectCancel?.Count > 0)
            {
                foreach (ApplicationSyncData applicationSyncData in onlineData.ListRejectCancel)
                {
                    switch (applicationSyncData.Source)
                    {
                        case SourceTypeEnum.TinApp:
                            if (applicationSyncData.Status == 5)
                            {
                                string decisionCode = applicationSyncData.DecisionCode;

                                // Use regular expression to remove all trailing digits from DecisionCode
                                decisionCode = Regex.Replace(decisionCode, @"\d+-?$", "");

                                if (decisionCode.Length > 1)
                                {
                                    // If decisionCode has more than one character, take the second character
                                    status = $"{CASStatusEnum.Rejected}-{decisionCode[1]}";
                                }
                                else if (decisionCode.Length == 1)
                                {
                                    // If decisionCode has only one character, take the first character
                                    status = $"{CASStatusEnum.Rejected}-{decisionCode}";
                                }
                            }
                            else if (applicationSyncData.Status == 8)
                            {
                                status = CASStatusEnum.Cancel;
                            }

                            string flagMigrate = applicationSyncData.PreviousSource == SourceTypeEnum.CustomerMobile ? "1" : "0";
                            new ESBService(FunctionBase.GetGUID()).SendBackInfoToVnpay(
                                applicationSyncData.Id.ToString(),
                                applicationSyncData.PersonalInfo_PhoneNumber,
                                null,
                                "1",
                                null,
                                status,
                                flagMigrate);

                            ESBService.PushNotificationVnpay(applicationSyncData.Id.ToString(), applicationSyncData.PersonalInfo_PhoneNumber, RejectNotifyVnPay, "NOTIFICATION");
                            break;
                    }
                }
            }

            if (onlineData.CustomerSyncData != null)
            {
                if (FunctionBase.IsNullOrWhiteSpace(onlineData.CustomerSyncData.PhoneNumber) == false)
                {
                    result = VietCreditAppContext.SaveAccount(requestID, onlineData.CustomerSyncData);
                }

                if (FunctionBase.IsNullOrWhiteSpace(onlineData.CustomerSyncData.LoanApplicationID) == false)
                {
                    result = PortalModuleContext.UpdateChipIDDataByScript(requestID, onlineData.CustomerSyncData);
                }
            }

            if (onlineData.ApplicationSyncData != null)
            {
                if (FunctionBase.IsNullOrWhiteSpace(onlineData.ApplicationSyncData.ApplicationNumber) == false)
                {
                    result = GetApplicationSyncData(requestID, onlineData.ApplicationSyncData.ApplicationNumber, out dopApplicationSyncData);
                }
            }

            return result;
        }

        private static bool GetApplicationSyncData(string requestID, string applicationNumber, out DOPApplicationSyncData data)
        {
            data = null;
            try
            {
                data = CardContext.GetApplicationSyncData(applicationNumber);

                if (data != null && FunctionBase.IsNullOrWhiteSpace(data.AccountNumber) == false)
                {
                    CMSBusiness.GetCMSCard(requestID, data.AccountNumber, out DOPApplicationSyncData syncData);
                    if (syncData != null)
                    {
                        data.TotalAmountDue = syncData.TotalAmountDue;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestID, ex);
                return false;
            }
        }

        private static bool ValidateApplication(ApplicationRequestData application, out string message, bool isUpdate = false)
        {
            #region Personal

            if (FunctionBase.IsInvalidIdentityNumber(application.PersonalInfo.IdentityNumber))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.IdentityNumber)}");
                return false;
            }

            if (string.IsNullOrWhiteSpace(application.PersonalInfo.OldIdentityNumber) == false &&
                FunctionBase.IsInvalidIdentityNumber(application.PersonalInfo.OldIdentityNumber))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.OldIdentityNumber)}");
                return false;
            }

            if (FunctionBase.IsInvalidPhoneNumber(application.PersonalInfo.PhoneNumber))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.PhoneNumber)}");
                return false;
            }

            if (FunctionBase.IsInvalidDate(application.PersonalInfo.BirthDay.ToString()))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.BirthDay)}");
                return false;
            }

            if (FunctionBase.IsInvalidDate(application.PersonalInfo.IssueDate.ToString()))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.IssueDate)}");
                return false;
            }

            if (string.IsNullOrWhiteSpace(application.PersonalInfo.IssuePlace))
            {
                message = string.Format(
                    ResourceEnum.InvalidField,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.IssuePlace)}");
                return false;
            }

            if (string.IsNullOrWhiteSpace(application.PersonalInfo.FullName))
            {
                message = string.Format(
                    ResourceEnum.InvalidField,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.FullName)}");
                return false;
            }

            // Remove unicode
            application.PersonalInfo.Email = FunctionBase.GetASCIIData(
                application.PersonalInfo.Email,
                PatternEnum.DataType.Email,
                false);

            if (FunctionBase.IsInvalidEmail(application.PersonalInfo.Email))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.PersonalInfo)}.{nameof(application.PersonalInfo.Email)}");
                return false;
            }

            #endregion Personal

            #region Company
            if (application?.CompanyInfo != null)
            {
                if (string.IsNullOrWhiteSpace(application?.CompanyInfo?.CompanyName))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.CompanyInfo)}.{nameof(application.CompanyInfo.CompanyName)}");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(application?.CompanyInfo?.PhoneNumber) == false &&
                    FunctionBase.IsInvalidPhoneNumber(application?.CompanyInfo?.PhoneNumber, true))
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.CompanyInfo)}.{nameof(application.CompanyInfo.PhoneNumber)}");
                    return false;
                }

                if (FunctionBase.IsInvalidNumber(application.CompanyInfo.NetSalary, 1 * 1000000, 100 * 1000000))
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.CompanyInfo)}.{nameof(application.CompanyInfo.NetSalary)}");
                    return false;
                }
            }

            #endregion Company

            #region Card

            if (FunctionBase.IsInvalidNumber(application.CardInfo.PaymentDueDate, 2, 28))
            {
                message = string.Format(
                    ResourceEnum.InvalidData,
                    $"{nameof(application.CardInfo)}.{nameof(application.CardInfo.PaymentDueDate)}");
                return false;
            }

            #endregion Card

            #region Addresses

            if (application.AddressInfo == null ||
                application.AddressInfo.Count == 0)
            {
                message = string.Format(ResourceEnum.InvalidField, $"{nameof(application.AddressInfo)}");
                return false;
            }

            List<string> missingAddress = application.AddressInfo.Select(a => a.AddressType).Except(
                new[]
                {
                    F1AddressTypeEnum.ResidentialAddress,
                    F1AddressTypeEnum.PermanentAddress,
                    F1AddressTypeEnum.OfficeAddress
                }).ToList();

            if (missingAddress.Any())
            {
                message = string.Empty;
                foreach (string address in missingAddress)
                {
                    message += string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.AddressInfo)}.{nameof(address)}");
                }

                return false;
            }

            foreach (ApplicationAddressData address in application.AddressInfo)
            {
                if (string.IsNullOrWhiteSpace(address.AddressType) ||
                FunctionBase.IsInArray(
                    address.AddressType,
                    F1AddressTypeEnum.ResidentialAddress,
                    F1AddressTypeEnum.PermanentAddress,
                    F1AddressTypeEnum.OfficeAddress) == false)
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.AddressInfo)}.{nameof(address.AddressType)}");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(address.Street) && address.AddressType != F1AddressTypeEnum.PermanentAddress)
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.AddressInfo)}.{nameof(address.Street)} ({address.AddressType})");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(address.CityCode))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.AddressInfo)}.{nameof(address.CityCode)} ({address.AddressType})");
                    return false;
                }

                if (address.IsNewAddress == false && string.IsNullOrWhiteSpace(address.DistrictCode))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.AddressInfo)}.{nameof(address.DistrictCode)} ({address.AddressType})");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(address.WardCode)
                    && address.AddressType == F1AddressTypeEnum.PermanentAddress)
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.AddressInfo)}.{nameof(address.WardCode)} ({address.AddressType})");
                    return false;
                }
            }

            #endregion Addresses

            #region References

            if (application.ReferenceInfo == null ||
                application.ReferenceInfo.Count == 0)
            {
                message = string.Format(ResourceEnum.InvalidField, $"{nameof(application.ReferenceInfo)}");
                return false;
            }

            foreach (ApplicationReferenceRequestData reference in application.ReferenceInfo)
            {
                if (string.IsNullOrWhiteSpace(reference.Relationship))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.ReferenceInfo)}.{nameof(reference.Relationship)}");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(reference.FullName))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.ReferenceInfo)}.{nameof(reference.FullName)} ({reference.Relationship})");
                    return false;
                }

                if (FunctionBase.IsInvalidPhoneNumber(reference.PhoneNumber))
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.ReferenceInfo)}.{nameof(reference.PhoneNumber)} ({reference.Relationship})");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(reference.Email) == false &&
                    FunctionBase.IsInvalidEmail(reference.Email))
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.ReferenceInfo)}.{nameof(reference.Email)} ({reference.Relationship})");
                    return false;
                }
            }

            #endregion References

            #region Documents

            if (application.DocumentInfo == null ||
                application.DocumentInfo.Count == 0)
            {
                message = string.Format(ResourceEnum.InvalidField, $"{nameof(application.DocumentInfo)}");
                return false;
            }

            foreach (ApplicationDocumentRequestData document in application.DocumentInfo)
            {
                if (string.IsNullOrWhiteSpace(document.DocumentType) ||
                    GeneralBusiness.IsInvalidDocumentType(document.DocumentType))
                {
                    message = string.Format(
                        ResourceEnum.InvalidField,
                        $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentType)}");
                    return false;
                }

                if (document.DocumentContents == null && (string.IsNullOrWhiteSpace(document.DocumentContent) ||
                document.DocumentContent.StartsWith("http", StringComparison.OrdinalIgnoreCase) == false))
                {
                    message = string.Format(
                        ResourceEnum.InvalidData,
                        $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentContent)} ({document.DocumentType})");
                    return false;
                }

                foreach (var item in document.DocumentContents)
                {
                    if (string.IsNullOrWhiteSpace(item) ||
                    item.StartsWith("http", StringComparison.OrdinalIgnoreCase) == false)
                    {
                        message = string.Format(
                            ResourceEnum.InvalidData,
                            $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentContents)} ({document.DocumentType})");
                        return false;
                    }
                }
            }

            #endregion Documents

            message = string.Empty;
            return true;
        }

        private static bool ValidateExistApplication(ApplicationRequestData application, out string message)
        {
            #region References

            if (application.ReferenceInfo != null &&
                application.ReferenceInfo.Count > 0)
            {
                foreach (ApplicationReferenceRequestData reference in application.ReferenceInfo)
                {
                    if (string.IsNullOrWhiteSpace(reference.Relationship))
                    {
                        message = string.Format(
                            ResourceEnum.InvalidField,
                            $"{nameof(application.ReferenceInfo)}.{nameof(reference.Relationship)}");
                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(reference.FullName))
                    {
                        message = string.Format(
                            ResourceEnum.InvalidField,
                            $"{nameof(application.ReferenceInfo)}.{nameof(reference.FullName)} ({reference.Relationship})");
                        return false;
                    }

                    if (FunctionBase.IsInvalidPhoneNumber(reference.PhoneNumber))
                    {
                        message = string.Format(
                            ResourceEnum.InvalidData,
                            $"{nameof(application.ReferenceInfo)}.{nameof(reference.PhoneNumber)} ({reference.Relationship})");
                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(reference.Email) == false &&
                        FunctionBase.IsInvalidEmail(reference.Email))
                    {
                        message = string.Format(
                            ResourceEnum.InvalidData,
                            $"{nameof(application.ReferenceInfo)}.{nameof(reference.Email)} ({reference.Relationship})");
                        return false;
                    }
                }
            }

            #endregion References

            #region Documents

            if (application.DocumentInfo != null &&
                application.DocumentInfo.Count >= 0)
            {
                foreach (ApplicationDocumentRequestData document in application.DocumentInfo)
                {
                    if (string.IsNullOrWhiteSpace(document.DocumentType) ||
                        GeneralBusiness.IsInvalidDocumentType(document.DocumentType))
                    {
                        message = string.Format(
                            ResourceEnum.InvalidField,
                            $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentType)}");
                        return false;
                    }

                    if (string.IsNullOrWhiteSpace(document.DocumentContent) ||
                        document.DocumentContent.StartsWith("http", StringComparison.OrdinalIgnoreCase) == false)
                    {
                        message = string.Format(
                            ResourceEnum.InvalidData,
                            $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentContent)} ({document.DocumentType})");
                        return false;
                    }

                    foreach (var item in document.DocumentContents)
                    {
                        if (string.IsNullOrWhiteSpace(item) ||
                        item.StartsWith("http", StringComparison.OrdinalIgnoreCase) == false)
                        {
                            message = string.Format(
                                ResourceEnum.InvalidData,
                                $"{nameof(application.DocumentInfo)}.{nameof(document.DocumentContent)} ({document.DocumentType})");
                            return false;
                        }
                    }
                }
            }

            #endregion Documents

            message = string.Empty;
            return true;
        }

        private static void SetDefaultFields(ApplicationRequestData request)
        {
            if (request.CardInfo.CardType == CardTypeEnum.OnlineStudent)
            {
                if (request.CompanyInfo != null &&
                    string.IsNullOrWhiteSpace(request.CompanyInfo.PhoneNumber))
                {
                    request.CompanyInfo.PhoneNumber = "02862858185";    // VietCredit Phone
                }
            }
        }

        private static void MergeFields(
            ApplicationRequestData request,
            ApplicationData application)
        {
            request.ApplicationNumber = application.ApplicationNumber;
            request.CustomerNumber = application.CustomerNumber;

            // PERSONAL
            if (request.PersonalInfo == null)
            {
                request.PersonalInfo = new ApplicationPersonalData();
                request.PersonalInfo.FullName = application.FullName;
                request.PersonalInfo.Gender = application.Gender;
                request.PersonalInfo.BirthDay = application.BirthDay;
                request.PersonalInfo.PhoneNumber = application.PhoneNumber;
                request.PersonalInfo.Email = application.Email;
                request.PersonalInfo.IdentityNumber = application.IdentityNumber;
                request.PersonalInfo.OldIdentityNumber = application.OldIdentityNumber;
                request.PersonalInfo.IssueDate = application.IssueDate;
                request.PersonalInfo.IssuePlace = application.IssuePlace;
            }

            // COMPANY
            if (request.CompanyInfo == null)
            {
                request.CompanyInfo = new ApplicationCompanyData();
                request.CompanyInfo.CompanyName = application.CompanyName;
                request.CompanyInfo.PhoneNumber = application.CompanyPhoneNumber;
                request.CompanyInfo.JobTitle = application.JobTitle;
                request.CompanyInfo.NetSalary = application.NetSalary;
                request.CompanyInfo.YearInJob = application.YearInJob;
                request.CompanyInfo.MonthInJob = application.MonthInJob;
                request.CompanyInfo.YearInProfession = application.YearInProfession;
                request.CompanyInfo.MonthInProfession = application.MonthInProfession;
            }

            // CARD
            if (request.CardInfo == null)
            {
                request.CardInfo = new ApplicationCardData();
                request.CardInfo.CardType = application.CardType;
                request.CardInfo.CardDeliveryAddress = application.CardDeliveryAddress;
                request.CardInfo.PaymentDueDate = application.PaymentDueDate;
            }

            // ADDRESS
            if (request.AddressInfo == null ||
                request.AddressInfo.Count == 0)
            {
                request.AddressInfo = new List<ApplicationAddressData>();

                ApplicationAddressData homeAddress = new ApplicationAddressData();
                homeAddress.AddressType = F1AddressTypeEnum.PermanentAddress;
                homeAddress.Street = application.HomeStreet;
                homeAddress.WardCode = application.HomeWardCode;
                homeAddress.DistrictCode = application.HomeDistrictCode;
                homeAddress.CityCode = application.HomeCityCode;
                request.AddressInfo.Add(homeAddress);

                ApplicationAddressData companyAddress = new ApplicationAddressData();
                companyAddress.AddressType = F1AddressTypeEnum.OfficeAddress;
                companyAddress.Street = application.CompanyStreet;
                companyAddress.WardCode = application.CompanyWardCode;
                companyAddress.DistrictCode = application.CompanyDistrictCode;
                companyAddress.CityCode = application.CompanyCityCode;

                request.AddressInfo.Add(companyAddress);
            }

            // DOCUMENTS
            if (request.DocumentInfo == null)
            {
                request.DocumentInfo = new List<ApplicationDocumentRequestData>();
            }

            foreach (string documentType in OnlineDocuments)
            {
                bool isExist = request.DocumentInfo.Any(i => i.DocumentType == documentType);
                if (isExist)
                {
                    continue;
                }

                ApplicationDocumentData document = application.Documents
                    .FirstOrDefault(i => i.DocumentType == documentType);
                if (document == null)
                {
                    continue;
                }

                ApplicationDocumentRequestData item = new ApplicationDocumentRequestData();
                item.DocumentType = document.DocumentType;
                item.DocumentName = document.DocumentName;
                item.DocumentContent = document.DocumentContent;

                AmazonBusiness.Download(document.DocumentContent, out byte[] content);
                if (item.IsPortableDocumentFormat)
                {
                    item.File = content;
                }
                else
                {
                    ImageData image = new ImageData();
                    image.Link = document.DocumentContent;
                    image.Image = ImageBusiness.GetImageFromBinary(content);
                    image.SortOrder = item.SortOrder;

                    item.Image = image;
                }

                request.DocumentInfo.Add(item);
            }

            if (string.IsNullOrWhiteSpace(request.Comment))
            {
                request.Comment = application.Comment;
            }
        }

        private static void StandardizeApplication(ApplicationRequestData application)
        {
            CardTypeData cardTypeInfo = GeneralBusiness.GetCardType(application.CardInfo.CardType);
            if (cardTypeInfo != null)
            {
                application.UserName = cardTypeInfo.UserName;
                application.BranchCode = cardTypeInfo.BranchCode;
                application.SourceChannel = cardTypeInfo.SourceChannel;
            }

            if (application.PersonalInfo != null)
            {
                application.PersonalInfo.FullName = application.PersonalInfo.FullName.Trim().ToUpper();
                application.PersonalInfo.IdentityNumber = application.PersonalInfo.IdentityNumber.Trim();
                application.PersonalInfo.PhoneNumber = application.PersonalInfo.PhoneNumber.Trim();
                application.PersonalInfo.Email = (application.PersonalInfo.Email + string.Empty).Trim();
                application.PersonalInfo.MaritalStatus = FunctionBase.IsNullOrWhiteSpace(application.PersonalInfo.MaritalStatus) ? "other" : application.PersonalInfo.MaritalStatus;
            }

            if (application.CardInfo != null)
            {
                application.CardInfo.CardType = application.CardInfo.CardType.Trim();
                //application.CardInfo.CardDeliveryAddress = application.CardInfo.CardDeliveryAddress.Trim();

                if (application.PersonalInfo != null)
                {
                    application.CardInfo.EmbossingName =
                        FunctionBase.GetEmbossingName(application.PersonalInfo.FullName);
                }
            }

            if (application.AddressInfo != null)
            {
                foreach (ApplicationAddressData addressData in application.AddressInfo)
                {
                    addressData.Street = addressData.Street.Trim().ToUpper();
                }
            }

            if (application.DocumentInfo != null)
            {
                foreach (ApplicationDocumentRequestData document in application.DocumentInfo)
                {
                    DocumentTypeData documentType = GeneralBusiness.GetDocumentType(document.DocumentType);
                    document.DocumentName = documentType.DocumentTypeName;
                }
            }

            application.Comment += string.Empty;
            if (string.IsNullOrWhiteSpace(application.Comment) == false)
            {
                application.Comment = FunctionBase.RemoveEmoticons(application.Comment);
            }
        }

        private static bool SaveApplication(ApplicationRequestData request)
        {
            ApplicationData application = BuildApplication(request);

            return application.ApplicationID == 0
                ? ApplicationContext.CreateApplication(application)
                : ApplicationContext.UpdateApplication(application);
        }

        private static bool SaveApplication(
            Guid id,
            string appl,
            string cusNum,
            string error,
            string decisionCode = "",
            int status = 0)
        {
            return LoanApplicationContext.UpdateApplication(id, appl, cusNum, error, decisionCode, status);
        }

        private static ApplicationData BuildApplication(ApplicationRequestData request)
        {
            ApplicationData application = GetApplication(request.ApplicationGUID);
            if (application == null)
            {
                application = new ApplicationData();
                application.ApplicationID = 0;
                application.ApplicationStage = F1StageEnum.SendBack;
                application.ApplicationGUID = request.ApplicationGUID;
                application.ApplicationNumber = request.ApplicationNumber;
                application.CustomerNumber = request.CustomerNumber;
                application.DateTimeCreate = FunctionBase.GetDateTimeModify();
            }
            else if (string.IsNullOrWhiteSpace(application.ApplicationNumber))
            {
                application.ApplicationNumber = request.ApplicationNumber;
                application.CustomerNumber = request.CustomerNumber;
            }

            application.Comment = request.Comment;
            application.IsRegisterInsurance = request.IsRegisterInsurance;
            application.DateTimeModify = FunctionBase.GetDateTimeModify();

            if (request.PersonalInfo != null)
            {
                application.FullName = request.PersonalInfo.FullName;
                application.Gender = request.PersonalInfo.Gender;
                application.BirthDay = request.PersonalInfo.BirthDay;
                application.PhoneNumber = request.PersonalInfo.PhoneNumber;
                application.Email = request.PersonalInfo.Email;
                application.IdentityNumber = request.PersonalInfo.IdentityNumber;
                application.OldIdentityNumber = request.PersonalInfo.OldIdentityNumber;
                application.IssueDate = request.PersonalInfo.IssueDate;
                application.IssuePlace = request.PersonalInfo.IssuePlace;
            }

            if (request.CompanyInfo != null)
            {
                application.CompanyName = request.CompanyInfo.CompanyName;
                application.CompanyPhoneNumber = request.CompanyInfo.PhoneNumber;
                application.JobTitle = request.CompanyInfo.JobTitle;
                application.NetSalary = request.CompanyInfo.NetSalary;
                application.YearInJob = request.CompanyInfo.YearInJob;
                application.MonthInJob = request.CompanyInfo.MonthInJob;
                application.YearInProfession = request.CompanyInfo.YearInProfession;
                application.MonthInProfession = request.CompanyInfo.MonthInProfession;
            }

            if (request.CardInfo != null)
            {
                application.EmbossingName = request.CardInfo.EmbossingName;
                application.CardType = request.CardInfo.CardType;
                application.CardDeliveryAddress = request.CardInfo.CardDeliveryAddress;
                application.PaymentDueDate = request.CardInfo.PaymentDueDate;
            }

            #region ADDRESS INFO

            ApplicationAddressData addressInfo = request.AddressInfo
                .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.PermanentAddress);
            if (addressInfo != null)
            {
                application.HomeStreet = addressInfo.Street;
                application.HomeWardCode = addressInfo.WardCode;
                application.HomeDistrictCode = addressInfo.DistrictCode;
                application.HomeCityCode = addressInfo.CityCode;
            }

            addressInfo = request.AddressInfo
                .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.ResidentialAddress);
            if (addressInfo != null)
            {
                application.AlternativeStreet = addressInfo.Street;
                application.AlternativeWardCode = addressInfo.WardCode;
                application.AlternativeDistrictCode = addressInfo.DistrictCode;
                application.AlternativeCityCode = addressInfo.CityCode;
            }

            addressInfo = request.AddressInfo
                .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.OfficeAddress);
            if (addressInfo != null)
            {
                application.CompanyStreet = addressInfo.Street;
                application.CompanyWardCode = addressInfo.WardCode;
                application.CompanyDistrictCode = addressInfo.DistrictCode;
                application.CompanyCityCode = addressInfo.CityCode;
            }

            #endregion ADDRESS INFO

            #region REFERENCE INFO

            if (request.ReferenceInfo != null &&
                request.ReferenceInfo.Count > 0)
            {
                List<ApplicationReferenceData> references =
                    FunctionBase.Clone<List<ApplicationReferenceData>>(request.ReferenceInfo);

                application.References = references;
            }
            else
            {
                application.References = new List<ApplicationReferenceData>();
            }

            #endregion REFERENCE INFO

            #region DOCUMENT INFO

            if (request.DocumentInfo != null &&
                request.DocumentInfo.Count > 0)
            {
                List<ApplicationDocumentData> documents =
                    FunctionBase.Clone<List<ApplicationDocumentData>>(request.DocumentInfo);

                // Remove old documents
                if (application.Documents != null)
                {
                    List<string> listUpdateDocuments = documents
                        .Select(item => item.DocumentType)
                        .Distinct()
                        .ToList();

                    List<ApplicationDocumentData> listRemoveDocuments = application.Documents
                        .Where(item => listUpdateDocuments.Contains(item.DocumentType))
                        .ToList();

                    foreach (ApplicationDocumentData document in listRemoveDocuments)
                    {
                        application.Documents.Remove(document);
                    }
                }
                else
                {
                    application.Documents = new List<ApplicationDocumentData>();
                }

                // Add new documents
                application.Documents.AddRange(documents);
            }
            else
            {
                application.Documents = new List<ApplicationDocumentData>();
            }

            #endregion DOCUMENT INFO

            return application;
        }

        public static bool IsDuplicate(
            string applicationGUID,
            string identityNumber,
            string phoneNumber,
            out string reason,
            out string message)
        {
            reason = string.Empty;
            message = string.Empty;

            LoanApplicationData loanApplication = new LoanApplicationData
            {
                IdentityCardNumber = identityNumber,
                PhoneNumber = phoneNumber,
                Id = FunctionBase.IsAllNullOrWhiteSpace(applicationGUID) ? Guid.Empty : Guid.Parse(applicationGUID)
            };
            // vCAS
            bool result = LoanApplicationContext.IsDuplicate(loanApplication, out message);
            if (result)
            {
                reason = "Hồ sơ chưa hoàn tất trên vCAS";
                return true;
            }

            return false;
        }

        private static async Task DownloadDocuments(ApplicationRequestData req)
        {
            IEnumerable<Task> tasks = req.DocumentInfo.Select(ProcessDocAsync);
            await Task.WhenAll(tasks);
        }

        private static async Task ProcessDocAsync(ApplicationDocumentRequestData doc)
        {
            await DownloadGate.WaitAsync();
            try
            {
                DownloadDocument(doc);
            }
            finally { DownloadGate.Release(); }
        }

        private static void DownloadDocument(ApplicationDocumentRequestData document)
        {
            try
            {
                if (document.IsDownloadFile)
                {
                    return;
                }

                string fileName = $"{FunctionBase.GetGUID()}_{DateTime.Now.ToString(PatternEnum.Date)}";
                string fileExtension = document.IsPortableDocumentFormat
                    ? FileExtensionEnum.PDF
                    : FileExtensionEnum.JPG;

                string documentName = $"{fileName}.{fileExtension}";
                byte[] content = FunctionBase.Download(document.DocumentContent);
                AmazonBusiness.Upload(documentName, content, out string documentUrl);
                document.DocumentContent = documentUrl;

                if (document.IsPortableDocumentFormat)
                {
                    document.File = content;
                }
                else
                {
                    ImageData image = new ImageData();
                    image.Link = documentUrl;
                    image.Image = ImageBusiness.GetImageFromBinary(content);
                    image.SortOrder = document.SortOrder;

                    document.Image = image;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        private static async Task CreateByteDocuments(ApplicationRequestData req)
        {
            IEnumerable<Task> tasks = req.DocumentInfo.Select(ProcessByteDocAsync);
            await Task.WhenAll(tasks);
        }

        private static async Task ProcessByteDocAsync(ApplicationDocumentRequestData doc)
        {
            await DownloadGate.WaitAsync();
            try
            {
                CreateByteDocument(doc);
            }

            finally { DownloadGate.Release(); }
        }

        private static void CreateByteDocument(ApplicationDocumentRequestData document)
        {
            try
            {
                if (document.IsHasByteFile)
                {
                    return;
                }

                foreach (string link in document.DocumentContents)
                {
                    byte[] content;

                    if (link.Contains("?"))
                    {
                        content = FunctionBase.Download(link);
                    }
                    else
                    {
                        AmazonBusiness.Download(link, out content);
                    }

                    ImageData image = new ImageData();
                    image.Link = link;
                    image.Image = ImageBusiness.GetImageFromBinary(content);
                    image.SortOrder = document.SortOrder;

                    document.Images.Add(image);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        private static bool DownloadDocument(string fileName, string fileURL, out string documentURL)
        {
            string documentName = fileName;
            byte[] content = FunctionBase.Download(fileURL);
            return AmazonBusiness.Upload(documentName, content, out documentURL);
        }

        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            return new Thread(() =>
            {
                try { threadStart(); }
                finally { semaphore.Release(); }
            });
        }

        //TODO: Add Master data
        public static MasterData GetMasterData()
        {
            string json = string.Empty;
            MasterData masterData = new MasterData();

            // Cities
            json = FunctionBase.Serialize(GeneralBusiness.GetCities());
            masterData.Cities = FunctionBase.Deserialize<List<CityOptionData>>(json);

            // Universities
            masterData.Universities = GeneralBusiness.GetUniversities();

            // Issue Places
            List<OptionData> issuePlaces = GeneralBusiness.GetCities()
                .Select(item => new OptionData
                {
                    Display = item.LocalName,
                    Value = item.CityCode
                })
                .ToList();

            OptionData place = new OptionData();
            place.Display = IssuePlaceEnum.DefaultPlaceName;
            place.Value = IssuePlaceEnum.DefaultPlaceValue;
            issuePlaces.Insert(0, place);
            masterData.IssuePlaces = issuePlaces;

            // Districts
            json = FunctionBase.Serialize(GeneralBusiness.GetDistricts());
            masterData.Districts = FunctionBase.Deserialize<List<DistrictOptionData>>(json);

            // Wards
            json = FunctionBase.Serialize(GeneralBusiness.GetWards());
            masterData.Wards = FunctionBase.Deserialize<List<WardOptionData>>(json);

            masterData.Designations = GeneralBusiness.GetDesignations()
                .Select(item => new OptionData(item.DesignationName, item.DesignationCode))
                .ToList();

            // Relationships
            masterData.Relationships = GetRelationships();

            // Card Types
            masterData.CardTypes = GeneralBusiness.GetCardTypes()
                .Where(item => item.IsOnlineChannel)
                .Select(item => new OptionData(item.CardTypeName, item.CardTypeCode))
                .ToList();

            // Delivery Addresses
            List<OptionData> deliveryInfo = new List<OptionData>();
            deliveryInfo.Add(
                new OptionData("Địa chỉ nơi ở hiện tại", F1AddressTypeValueEnum.ResidentialAddress));
            deliveryInfo.Add(
                new OptionData("Địa chỉ nơi công tác/trường học", F1AddressTypeValueEnum.OfficeAddress));
            masterData.DeliveryAddress = deliveryInfo;

            // Documents
            masterData.DocumentTypes = GeneralBusiness.GetDocumentTypes()
                .Where(item => OnlineDocuments.Contains(item.DocumentTypeCode))
                .ToList();

            // Genders
            List<OptionData> genders = new List<OptionData>();
            genders.Add(new OptionData("Nam", "MALE"));
            genders.Add(new OptionData("Nữ", "FEMALE"));
            masterData.Genders = genders;

            List<OptionData> paymentDays = new List<OptionData>();
            for (int i = 2; i < 29; i++)
            {
                string value = i.ToString();
                string text = $"Ngày {value.PadLeft(2, '0')} hàng tháng";
                paymentDays.Add(new OptionData(text, value));
            }
            masterData.PaymentDays = paymentDays;

            // Loại hình công ty
            masterData.CompanyType = GeneralBusiness.GetCompanyType()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Loại hình hợp đồng
            masterData.LabourContractType = GeneralBusiness.GetLabourContractType()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Trình độ học vấn
            masterData.Education = GeneralBusiness.GetEducation()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Loại nhà ở hiện tại
            masterData.HouseType = GeneralBusiness.GetHouseType()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Hình thức nhận lương
            masterData.IncomeType = GeneralBusiness.GetIncomeType()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Loại hình thu nhập
            masterData.SourceIncome = GeneralBusiness.GetSourceIncome()
                .Select(item => new OptionData(item.Display, item.Value))
                .ToList();
            // Trình trạng hôn nhân
            masterData.MaritalStatus = GeneralBusiness.GetMaritalStatus()
                .Select(item => new OptionData(item.DisplayName, item.MaritalStatusCode))
                .ToList();

            masterData.Napas247Members = GeneralBusiness.GetNapas247Members();

            masterData.PaymentConfig = GeneralBusiness.GetPartnerPayments()
                .OrderBy(p => p.FeeAmount)
                .Select(item => new
                {
                    item.PartnerCode,
                    item.PartnerName,
                    item.TerminalCodeApp,
                    item.TerminalCodeWeb,
                    item.LogoUrl,
                    item.PromotionText,
                    item.MinAmount,
                    item.FeeAmount,
                    item.LimitTransactions
                }).ToList();

            // mục đích vay
            masterData.PurposeOfLoan = GeneralBusiness.GetPurposeOfLoan()
                .Select(item => new OptionData(item.PurposeValue, item.PurposeKey)).ToList();
            //EmployeeLevels
            masterData.EmployeeLevel = GeneralBusiness.GetEmployeeLevels().Select(item => new OptionData(item.Display, item.Value)).ToList();

            json = FunctionBase.Serialize(GeneralBusiness.GetNewCities());
            masterData.NewCity = FunctionBase.Deserialize<List<NewCityOptionData>>(json);

            json = FunctionBase.Serialize(GeneralBusiness.GetNewWard());
            masterData.NewWard = FunctionBase.Deserialize<List<NewWardOptionData>>(json);
            return masterData;
        }

        private static object GetRelationships()
        {
            List<Dictionary<string, object>> relationships = new List<Dictionary<string, object>>();

            // Students
            List<string> listStudentRelationships = new List<string>
            {
                "Father",
                "Mother"
            };

            List<OptionData> items = GeneralBusiness.GetRelationships()
                .Where(item => listStudentRelationships.Contains(item.RelationshipCode))
                .Select(item => new OptionData(item.DisplayName, item.RelationshipCode))
                .ToList();

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("Code", CardTypeEnum.OnlineStudent);
            dictionary.Add("Value", items);
            relationships.Add(dictionary);

            items = GeneralBusiness.GetRelationships()
                .Select(item => new OptionData(item.DisplayName, item.RelationshipCode))
                .ToList();

            dictionary = new Dictionary<string, object>();
            dictionary.Add("Code", CardTypeEnum.OnlineNormal);
            dictionary.Add("Value", items);
            relationships.Add(dictionary);

            return relationships;
        }

        public static List<F1DocumentData> GetDocuments(string applicationNumber)
        {
            List<F1DocumentData> documents = F1Context.GetDocuments(applicationNumber);
            foreach (F1DocumentData document in documents)
            {
                document.DocumentCode = FunctionBase
                    .RemoveUnicode(document.DocumentName)
                    .ToUpper();
            }

            return documents;
        }

        public static bool SaveLead(
            string leadUniqueID,
            string applicationGUID,
            JsonObject leadInfo)
        {
            long applicationID = 0;
            ApplicationData application = GetApplication(applicationGUID);
            if (application != null)
            {
                applicationID = application.ApplicationID;
            }

            LeadData lead = new LeadData();
            lead.LeadUniqueID = leadUniqueID;
            lead.ApplicationID = applicationID;
            lead.JsonData = FunctionBase.Serialize(leadInfo);
            lead.DateTimeModify = FunctionBase.GetDateTimeModify();

            if (leadInfo != null)
            {
                // Download CIC Reports
                if (leadInfo.ContainsKey("cic_info"))
                {
                    JsonArrayObjects reports = leadInfo.ArrayObjects("cic_info");
                    foreach (JsonObject report in reports)
                    {
                        string reportType = report["type"];
                        string reportUrl = report["report_url"];
                        if (FunctionBase.IsNullOrWhiteSpace(reportType, reportUrl))
                        {
                            continue;
                        }

                        bool result = DownloadReport(reportType, reportUrl, out string documentUrl);

                        if (result == false)
                        {
                            continue;
                        }

                        if (reportType == "r14")
                        {
                            lead.ReportR14 = documentUrl;
                        }
                        else
                        {
                            lead.ReportR11a = documentUrl;
                        }
                    }
                }

                // Current Stage, Status, URL and Phone Number
                if (leadInfo.ContainsKey("application_info"))
                {
                    JsonObject appInfos = leadInfo.Object("application_info");
                    if (appInfos != null)
                    {
                        if (appInfos.ContainsKey("browser"))
                        {
                            JsonObject browser = appInfos.ArrayObjects("browser")[0];
                            if (browser != null && browser.ContainsKey("url"))
                            {
                                lead.CampaignUrl = browser["url"] + string.Empty;
                            }
                        }

                        if (appInfos.ContainsKey("state"))
                        {
                            lead.CurrentStage = appInfos["state"] ?? "";
                        }

                        if (appInfos.ContainsKey("status"))
                        {
                            lead.CurrentStatus = appInfos["status"] ?? "";
                        }

                        if (appInfos.ContainsKey("lead_phone_number"))
                        {
                            string phoneNumber = appInfos["lead_phone_number"] ?? "";
                            if (phoneNumber.Length > 0)
                            {
                                lead.PhoneNumber = (phoneNumber.StartsWith("84") && phoneNumber.Trim().Length == 11)
                                    ? "0" + phoneNumber.Substring(phoneNumber.Length - 9)
                                    : phoneNumber;
                            }
                        }
                    }
                }

                // Identity Number, Full Name
                if (leadInfo.ContainsKey("ekyc_info"))
                {
                    JsonObject ekycInfo = leadInfo.Object("ekyc_info");
                    if (ekycInfo != null && ekycInfo.ContainsKey("ocr_info"))
                    {
                        JsonObject ocrInfo = ekycInfo.Object("ocr_info");
                        if (ocrInfo != null)
                        {
                            if (ocrInfo.ContainsKey("id_number"))
                            {
                                lead.IdentityNumber = ocrInfo["id_number"] ?? "";
                            }

                            if (ocrInfo.ContainsKey("name"))
                            {
                                lead.FullName = ocrInfo["name"] ?? "";
                            }
                        }
                    }
                }

                // Reason
                if (leadInfo.ContainsKey("rejected_reason"))
                {
                    lead.Note = leadInfo["rejected_reason"] ?? "";
                }

                // Score
                if (leadInfo.ContainsKey("score_info"))
                {
                    JsonObject scoreInfo = leadInfo.Object("score_info");
                    if (scoreInfo != null && scoreInfo.ContainsKey("fraud_score_info"))
                    {
                        JsonObject fraudScore = scoreInfo.Object("fraud_score_info");
                        if (fraudScore != null && fraudScore.ContainsKey("fraud_score"))
                        {
                            lead.FraudScore = fraudScore["fraud_score"] ?? "";
                        }
                    }

                    if (scoreInfo != null && scoreInfo.ContainsKey("credit_score_info"))
                    {
                        JsonObject creditScore = scoreInfo.Object("credit_score_info");
                        if (creditScore != null && creditScore.ContainsKey("credit_score"))
                        {
                            lead.CreditScore = creditScore["credit_score"] ?? "";
                        }
                    }
                }
            }

            return ApplicationContext.SaveLead(lead);
        }

        private static bool DownloadReport(string reportType, string fileUrl, out string documentUrl)
        {
            string fileName = $"{reportType}_{FunctionBase.GetGUID()}.html";
            return DownloadDocument(fileName, fileUrl, out documentUrl);
        }

        public static bool IsInvalidField(
            LeadFileRecordData info,
            out string message,
            params string[] listFields)
        {
            message = string.Empty;
            Type type = info.GetType();
            PropertyInfo[] properties = type.GetProperties();

            foreach (string name in listFields)
            {
                PropertyInfo property = properties.FirstOrDefault(item => item.Name == name);
                if (property == null)
                {
                    continue;
                }

                string value = property.GetValue(info) + string.Empty;
                if (string.IsNullOrWhiteSpace(value))
                {
                    message = $"{name} invalid";
                    return true;
                }
            }

            return false;
        }

        public static bool FindCityCode(LeadFileRecordData info)
        {
            string value = FunctionBase.GetASCIIData(info.CityName, PatternEnum.DataType.AlphanumericSpace, false)
                .ToLower()
                .Replace("  ", " ")
                .Replace("tp", string.Empty)
                .Trim();

            if (value == "hcm")
            {
                info.CityCode = "79";
                info.CityName = "Thành phố Hồ Chí Minh";
                return true;
            }

            if (value == "hn")
            {
                info.CityCode = "01";
                info.CityName = "Thành phố Hà Nội";
                return true;
            }

            foreach (CityData city in GeneralBusiness.GetCitiesByCountry("VN"))
            {
                if (FunctionBase.ContainValue(value, city.LocalName))
                {
                    info.CityCode = city.CityCode;
                    info.CityName = city.LocalName;
                    return true;
                }
            }

            return false;
        }

        public static bool FindDistrictCode(LeadFileRecordData info)
        {
            string value = FunctionBase.GetASCIIData(info.DistrictName, PatternEnum.DataType.AlphanumericSpace, false)
                .ToLower()
                .Replace("  ", " ")
                .Replace("quan", string.Empty)
                .Trim();

            if (value.Length == 1 &&
                int.TryParse(value, out int result) &&
                result > 0)
            {
                value = "0" + value;
            }

            foreach (DistrictData district in GeneralBusiness.GetDistrictsByCity(info.CityCode))
            {
                if (FunctionBase.ContainValue(value, district.LocalName))
                {
                    info.DistrictCode = district.DistrictCode;
                    info.DistrictName = district.LocalName;
                    return true;
                }
            }

            return false;
        }

        public static bool FindWardCode(LeadFileRecordData info)
        {
            string value = FunctionBase.GetASCIIData(info.WardName, PatternEnum.DataType.AlphanumericSpace, false)
                .ToLower()
                .Replace("  ", " ")
                .Replace("phuong", string.Empty)
                .Trim();

            if (value.Length == 1 &&
                int.TryParse(value, out int result) &&
                result > 0)
            {
                value = "0" + value;
            }

            foreach (WardData ward in GeneralBusiness.GetWardsByDistrict(info.DistrictCode))
            {
                if (FunctionBase.ContainValue(value, ward.LocalName))
                {
                    info.WardCode = ward.WardCode;
                    info.WardName = ward.LocalName;
                    return true;
                }
            }

            return false;
        }

        public static bool IsExpireIdentity(DateTime issueDate)
        {
            return issueDate.AddYears(15) <= DateTime.Now;
        }

        public static bool CreateApplication(
            LeadImportData lead,
            out string message)
        {
            ApplicationRequestData application = BuildLead(lead);
            bool result = new F1SoapService(lead.RequestID).CreateApplication(
                application,
                out string applicationNumber,
                out string customerNumber,
                out message,
                false);

            if (result == false)
            {
                return false;
            }

            lead.ApplicationNumber = applicationNumber;
            lead.CustomerNumber = customerNumber;
            return SaveApplication(application);
        }

        public static ApplicationRequestData BuildLead(LeadImportData lead)
        {
            ApplicationRequestData application = new ApplicationRequestData();
            application.ApplicationGUID = lead.RequestID;
            application.RequestID = lead.RequestID;

            application.UserName = KBankValueEnum.UserName;
            application.BranchCode = KBankValueEnum.BranchCode;
            application.SourceChannel = KBankValueEnum.SourceChannel;

            application.PersonalInfo = new ApplicationPersonalData();
            application.PersonalInfo.FullName = lead.FullName.ToUpper();
            application.PersonalInfo.Gender = lead.Gender;
            application.PersonalInfo.BirthDay = lead.BirthDay;
            application.PersonalInfo.PhoneNumber = lead.PhoneNumber;
            application.PersonalInfo.Email = string.Empty;
            application.PersonalInfo.IdentityNumber = lead.IdentityNumber;
            application.PersonalInfo.OldIdentityNumber = lead.OldIdentityNumber;
            application.PersonalInfo.IssueDate = lead.IssueDate;
            application.PersonalInfo.IssuePlace = lead.IssuePlace;

            application.CompanyInfo = new ApplicationCompanyData();
            application.CompanyInfo.CompanyName = lead.CompanyName;
            application.CompanyInfo.PhoneNumber = lead.CompanyPhoneNumber;
            application.CompanyInfo.JobTitle = lead.JobTitle + string.Empty;
            application.CompanyInfo.NetSalary = lead.NetSalary;
            application.CompanyInfo.YearInJob = lead.YearInJob;
            application.CompanyInfo.MonthInJob = lead.MonthInJob;
            application.CompanyInfo.YearInProfession = lead.YearInProfession;
            application.CompanyInfo.MonthInProfession = lead.MonthInProfession;
            application.CompanyInfo.CompanyType = lead.CompanyType;

            application.CardInfo = new ApplicationCardData();
            application.CardInfo.EmbossingName = FunctionBase.GetEmbossingName(lead.FullName);
            application.CardInfo.CardType = lead.CardType;
            application.CardInfo.CardDeliveryAddress = "POS 1";
            application.CardInfo.PaymentDueDate = lead.PaymentDueDate;
            application.CardInfo.RequestLimit = lead.RequestLimit;

            ApplicationAddressData homeAddress = new ApplicationAddressData();
            homeAddress.AddressType = F1AddressTypeEnum.ResidentialAddress;
            homeAddress.Street = lead.Street;
            homeAddress.CityCode = lead.CityCode;
            homeAddress.DistrictCode = lead.DistrictCode;
            homeAddress.WardCode = lead.WardCode;

            ApplicationAddressData officeAddress = new ApplicationAddressData();
            officeAddress.AddressType = F1AddressTypeEnum.OfficeAddress;
            officeAddress.Street = lead.CompanyStreet;
            officeAddress.CityCode = lead.CompanyCityCode;
            officeAddress.DistrictCode = lead.CompanyDistrictCode;
            officeAddress.WardCode = lead.CompanyWardCode;

            application.AddressInfo = new List<ApplicationAddressData>();
            application.AddressInfo.Add(homeAddress);
            application.AddressInfo.Add(officeAddress);

            return application;
        }

        public static ApplicationData BuildApplication(LeadImportData lead)
        {
            if (lead.SchemeCode <= 0 ||
                lead.ApproveLimit <= 0)
            {
                return null;
            }

            long cifNumber = GetCIFNumber(lead.CustomerNumber);
            if (cifNumber == 0)
            {
                return null;
            }

            CardTypeData cardType = GeneralBusiness.GetCardType(lead.CardType);
            string prefixDeliveryAddress = cardType.PrefixDeliveryAddress;
            if (cardType.CardTypeCode == CardTypeEnum.KBank)
            {
                prefixDeliveryAddress = KBankBusiness.GetPrefixDeliveryAddress(prefixDeliveryAddress, lead.CityCode);
            }

            ApplicationData application = new ApplicationData();
            application.ApplicationNumber = lead.ApplicationNumber;
            application.CustomerNumber = lead.CustomerNumber;
            application.ApproveLimit = lead.ApproveLimit;
            application.SchemeCode = lead.SchemeCode;
            application.PrefixDeliveryAddress = prefixDeliveryAddress;
            application.CIFNumber = cifNumber;

            application.FullName = lead.FullName;
            application.Gender = lead.Gender;
            application.BirthDay = lead.BirthDay;
            application.PhoneNumber = lead.PhoneNumber;
            application.Email = lead.Email;
            application.IdentityNumber = lead.IdentityNumber;
            application.OldIdentityNumber = lead.OldIdentityNumber;
            application.IssueDate = lead.IssueDate;
            application.IssuePlace = lead.IssuePlace;

            application.CompanyName = lead.CompanyName;
            application.CompanyPhoneNumber = lead.CompanyPhoneNumber;
            application.JobTitle = lead.JobTitle;
            application.NetSalary = lead.NetSalary;
            application.YearInJob = lead.YearInJob;
            application.MonthInJob = lead.MonthInJob;
            application.YearInProfession = lead.YearInProfession;
            application.MonthInProfession = lead.MonthInProfession;

            application.EmbossingName = FunctionBase.GetEmbossingName(lead.FullName);
            application.CardType = lead.CardType;
            application.CardDeliveryAddress = lead.CardDeliveryAddress;
            application.PaymentDueDate = lead.PaymentDueDate;

            application.HomeStreet = lead.Street;
            application.HomeCityCode = lead.CityCode;
            application.HomeDistrictCode = lead.DistrictCode;
            application.HomeWardCode = lead.WardCode;

            application.CompanyStreet = lead.CompanyStreet;
            application.CompanyCityCode = lead.CompanyCityCode;
            application.CompanyDistrictCode = lead.CompanyDistrictCode;
            application.CompanyWardCode = lead.CompanyWardCode;

            return application;
        }

        private static long GetCIFNumber(string customerNumber)
        {
            return F1Context.GetCIFNumber(customerNumber);
        }

        public static bool IsExist(
            string identityNumber,
            string phoneNumber,
            out ApplicationData application)
        {
            int days = 30;
            return ApplicationContext.IsExist(identityNumber, phoneNumber, days, out application);
        }

        public static bool ApproveStudentBatch(int importId)
        {
            List<StudentBatchData> studentBatchDatas;

            if (LoanApplicationContext.GetStudentBatchesByImportId(importId, out studentBatchDatas) == false)
            {
                return false;
            }

            foreach (StudentBatchData item in studentBatchDatas)
            {
                // Fire-and-forget under throttle
                FireAndForgetKeyed(item.IdentifyCard, () =>
                {
                    try
                    {
                        ProcessStudentBatch(item);
                    }
                    catch (Exception ex)
                    {
                        LogController.LogError(new Exception($"ProcessStudentBatch failed for key={item?.IdentifyCard}", ex));
                    }
                });
            }

            return true;
        }

        private static void ProcessStudentBatch(StudentBatchData item)
        {
            // 2. Get info of student from CW
            try
            {
                CreditGatewayData cwInfo =
                    LoanApplicationContext.GetInfoFromCreditGateway(item.PhoneNumber, item.IdentifyCard);

                if (cwInfo != null)
                {
                    TimeSpan timeSpan = cwInfo.PCBResult
                        ? DateTime.Now - cwInfo.PCBDateTimeCreateFirst
                        : new TimeSpan((DateTime.Now - DateTime.Now.AddDays(-8)).Ticks);

                    // > 7
                    if (timeSpan.TotalDays > 7)
                    {
                        ExecutePCB(item);
                    }
                    else
                    {
                        PCBResponseData pcbDataResponse = new PCBResponseData
                        {
                            WorstStatus3 = cwInfo.PCBWorstStatus3,
                            WorstStatus6 = cwInfo.PCBWorstStatus6,
                            WorstStatus12 = cwInfo.PCBWorstStatus12,
                            WorstStatus24 = cwInfo.PCBWorstStatus24
                        };
                        LoanApplicationContext.UpdatePCBResult(item.StudentBatchId, cwInfo.PCBResult ? 1 : 0,
                            pcbDataResponse);
                    }
                }
                else
                {
                    ExecutePCB(item);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("Execute pcb api error :" + ex);
            }
            finally
            {
                Thread.Sleep(100);
            }
        }

        private static void ExecutePCB(StudentBatchData item)
        {
            try
            {
                bool qrCICAndPCB = new PCBService(FunctionBase.GetGUID()).QueryCICAndPCBStudentBatch(item, out PCBResponseData responseCICAndPCB);
                if (qrCICAndPCB
                    && responseCICAndPCB != null
                    && responseCICAndPCB.Status == PCBStatusEnum.Successed
                    && responseCICAndPCB.ApproveStatus == PCBStatusEnum.Approved)
                {
                    LoanApplicationContext.UpdatePCBResult(item.StudentBatchId, 1, responseCICAndPCB);
                }
                else
                {
                    LoanApplicationContext.UpdatePCBResult(item.StudentBatchId, 0, responseCICAndPCB);
                }

                // Insert data to credit gateway
                LoanApplicationContext.InsertPCBResultToCreditGateway(item, responseCICAndPCB);
            }
            catch (Exception exception)
            {
                LogController.LogError("Execute pcb api error :" + exception);
            }
        }

        public static bool CreateLoanApplication(
            ApplicationRequestData request,
            out string message)
        {
            bool result = ValidateApplication(request, out message);
            if (result == false)
            {
                return false;
            }

            DateTime now = DateTime.Now;
            request.LoanApplicationId = Guid.NewGuid();

            if (FunctionBase.IsInArray(request.CardInfo.CardType, CardTypeEnum.TiktokCard))
            {
                // Fire-and-forget under throttle
                FireAndForgetKeyed(request.LoanApplicationId.ToString("D"), () =>
                {
                    try
                    {
                        bool isDone = LoanApplicationProcess(request, out string mess);
                        if (isDone || FunctionBase.IsNullOrWhiteSpace(request.ApplicationNumber) == false)
                        {
                            //Do callback
                            SendDOPCallback(request.ApplicationNumber,
                                "", "", "", 2, FunctionBase.GetCurrentDateTime(),
                                "", "", "", "", 0, request.LoanApplicationId.ToString("D"),true);
                        }
                        else
                        {
                            SendDOPCallback(request.ApplicationNumber,
                                "", "", "", 2, FunctionBase.GetCurrentDateTime(),
                                "", "", "", "", 0, request.LoanApplicationId.ToString("D"), false, mess);
                        }

                    }
                    catch (Exception ex)
                    {
                        LogController.LogError(new Exception($"LoanApplicationProcess failed for key={request.LoanApplicationId.ToString("D")}", ex));
                    }
                });

                return true;
            }

            return LoanApplicationProcess(request, out message);
        }

        private static bool LoanApplicationProcess(ApplicationRequestData request, out string message)
        {
            bool result = SaveLoanApplication(request, out message);

            if (result == false)
            {
                return false;
            }

            try
            {
                StandardizeApplication(request);
                CreateByteDocuments(request);

                // Submit to CAS
                result = new F1RestService(request.RequestID).CreateApplication(
                    request,
                    out string applicationNumber,
                    out string customerNumber,
                    out message);

                // Update Application
                SaveApplication(request.LoanApplicationId, applicationNumber, customerNumber, message);
                request.ApplicationNumber = applicationNumber;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return result && FunctionBase.IsAllNullOrWhiteSpace(request.ApplicationNumber) == false;
        }

        public static bool UpdateLoanApplication(
            ApplicationRequestData request,
            out string message)
        {
            LoanApplicationData application = GetLoanApplication(request.LoanApplicationId);
            if (application == null)
            {
                message = $"Không tìm thấy thông tin hồ sơ với id: {request.ApplicationGUID}";
                return false;
            }

            if (application.SubmittedApplicationNumber != request.ApplicationNumber)
            {
                message = $"Thông tin hồ sơ không khớp";
                return false;
            }

            if (application.Status != VCASStateEnum.SendBack)
            {
                message = $"Trạng thái hồ sơ không hợp lệ";
                return false;
            }

            bool result = ValidateApplication(request, out message, true);
            if (result == false)
            {
                return false;
            }

            // Save Application
            SaveLoanApplication(request, out message, application);
            if (FunctionBase.IsNullOrWhiteSpace(message) == false)
            {
                return false;
            }

            if (InProcessDictionary.TryAdd(request.PersonalInfo.IdentityNumber, request.ApplicationGUID) == false)
            {
                message = "Hồ sơ của bạn đang được xử lý...";
                return false;
            }

            try
            {
                CreateByteDocuments(request);

                // Submit to CAS
                result = new F1RestService(request.RequestID).UpdateApplication(
                    application,
                    "",
                    false,
                    out string applicationNumber,
                    out string customerNumber,
                    out message);

                if (result)
                {
                    request.ApplicationNumber = applicationNumber;
                    request.CustomerNumber = customerNumber;

                    SaveApplication(request.LoanApplicationId, applicationNumber, customerNumber, message, status: VCASStateEnum.Inprogress);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            finally
            {
                InProcessDictionary.TryRemove(request.PersonalInfo.IdentityNumber, out _);
            }

            return FunctionBase.IsAllNullOrWhiteSpace(request.ApplicationNumber) == false;
        }

        // Một enum đơn giản để định nghĩa các kết quả xử lý
        private enum ProcessingStatus
        { Success, QueuedForRetry, ErrorQueuedForRetry }

        public static bool F1AutoApprovedUpdateApplication(ApplicationUpdateRequestData request, out string message)
        {
            // 1. === KIỂM TRA ĐẦU VÀO ===
            LoanApplicationData application = LoanApplicationContext.GetLoanApplicationByAppl(request.ApplicationNumber);
            if (application == null)
            {
                message = "Application not found";
                return false;
            }
            if (FunctionBase.IsInArray(application.Status, VCASStateEnum.Inprogress, VCASStateEnum.SendBack) == false)
            {
                message = $"Application status invalid ({application.Status})";
                return false;
            }

            // 2. === KHỐI XỬ LÝ CHÍNH VỚI TRY-CATCH-FINALLY ===

            // Biến để lưu kết quả cuối cùng cho callback
            ProcessingStatus processingStatus = ProcessingStatus.Success;
            string customerNumber = string.Empty;
            string serviceMessage = string.Empty;
            bool result = false;

            try
            {
                // --- XỬ LÝ THEO LOẠI THAO TÁC ---
                if (FunctionBase.IsInArray(request.F1UpdateType, F1UpdateTypeEnum.Approve))
                {
                    result = new F1RestService(request.RequestID).UpdateApplication(

                        application,
                        request.AutoApproveForm,
                        true,
                        out string applicationNumber,
                        out string newCustomerNumber,
                        out message);

                    if (!result)
                    {
                        processingStatus = ProcessingStatus.QueuedForRetry; // Đánh dấu trạng thái
                        QueueJobForRetry(request, serviceMessage);
                    }
                    else
                    {
                        // Tác vụ khi thành công
                        customerNumber = newCustomerNumber;
                        SaveApplication(application.Id, "", "", message + request.OtherReason, status: 3);
                        //call api tao cms
                        ProcessData processCMSData = new ProcessData
                        {
                            ApplicationNumber = request.ApplicationNumber,
                            SchemeCode = request.SchemeCode,
                            GuiId = application.Id.ToString(),
                            ApprovedLimit = request.ApprovedLimit,
                            RequestId = request.RequestID,
                            PhoneNumber = request.PhoneNumber,
                            //set timeRetry = 0 for first time and wait for call api
                            TimesRetry = 0,
                            ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual),
                            ProcessType = F1UpdateTypeEnum.CMS,
                            Source = application.Source.Value,
                            PreviousSource = application.PreviousSource,
                            IsDigitalCard = request.IsDigitalCard
                        };

                        SetDataToCMS(processCMSData);
                        CacheBase.Insert(processCMSData.ApplicationNumber, processCMSData);

                        FireAndForgetKeyed(request.ApplicationNumber, () =>
                        {
                            try
                            {
                                ProcessAutoApproved(processCMSData);
                            }
                            catch (Exception ex)
                            {
                                LogController.LogError(new Exception($"ProcessAutoApproved failed for key={request.ApplicationNumber}", ex));
                            }
                        });
                    }
                }
                else if (FunctionBase.IsInArray(request.F1UpdateType, F1UpdateTypeEnum.Reject, F1UpdateTypeEnum.Cancel, F1UpdateTypeEnum.Abort))
                {
                    result = new F1RestService(request.RequestID).CancelRejectApplication(request, out string applicationNumber, out customerNumber, out serviceMessage);
                    if (!result)
                    {
                        processingStatus = ProcessingStatus.QueuedForRetry; // Đánh dấu trạng thái
                        QueueJobForRetry(request, serviceMessage);
                    }
                    else
                    {
                        // Tác vụ khi thành công
                        result = SaveApplication(
                        application.Id,
                        "",
                        "",
                        request.OtherReason,
                        request.ReasonName,
                        request.F1UpdateType == F1UpdateTypeEnum.Reject ? VCASStateEnum.Rejected : VCASStateEnum.Cancel)
    ;
                    }
                }

                // Dọn dẹp job cũ nếu lần này đã thành công
                if (result)
                {
                    string keyToDelete = request.ApplicationNumber;
                    CacheBase.Remove<F1RetryJob>(keyToDelete);
                }

                message = serviceMessage;
                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError($"F1AutoApprovedUpdateApplication failed with an exception. -> {request.ApplicationNumber}- {ex}");
                processingStatus = ProcessingStatus.ErrorQueuedForRetry; // Đánh dấu trạng thái lỗi
                QueueJobForRetry(request, ex.Message);
                message = "A technical error occurred. The request has been queued for a retry.";
                return false;
            }
            finally
            {
                string dopStatusString = string.Empty;
                // 2. Dùng lệnh switch để ánh xạ enum sang chuỗi tương ứng
                switch (request.F1UpdateType)
                {
                    case F1UpdateTypeEnum.Approve:
                        dopStatusString = AutoApproveStatusEnum.Approved;
                        break;
                    case F1UpdateTypeEnum.Reject:
                        dopStatusString = AutoApproveStatusEnum.Rejected;
                        break;
                    case F1UpdateTypeEnum.Cancel:
                        dopStatusString = AutoApproveStatusEnum.Cancelled;
                        break;
                    case F1UpdateTypeEnum.Abort:
                        dopStatusString = AutoApproveStatusEnum.Aborted;
                        break;

                    default:
                        // Có thể gán một giá trị mặc định hoặc ghi log nếu cần
                        dopStatusString = "UNKNOWN_STATUS";
                        break;
                }

                F1SchemeLimitData f1SchemeLimitData = ODSContext.GetSchemeLimit(request.ApplicationNumber);
                // 3. Gọi callback lần đầu 
                SendDOPCallback(
                    request.ApplicationNumber,
                    request.PhoneNumber,
                    f1SchemeLimitData?.Cif_Number.ToString(),
                    "",
                    1,
                    FunctionBase.GetCurrentDateTime(),
                    request.LogApproval,
                    dopStatusString,
                    request.ReasonName,
                    request.SchemeCode.ToString(),
                    request.ApprovedLimit);
            }
        }

        private static void QueueJobForRetry(ApplicationUpdateRequestData request, string reasonForFailure)
        {
            LogController.LogTrace(request.RequestID, $"Queuing job for application {request.ApplicationNumber}...");

            // Dòng 2: Tạo ra một "tờ giấy nhớ" (là object F1RetryJob).
            var retryJob = new F1RetryJob
            {
                JobKey = request.ApplicationNumber,
                RequestData = request,
                TimesRetry = 0,
                // "Hẹn giờ: Thử lại sau 60 giây nữa."
                ExecuteAt = DateTime.Now.AddSeconds(60),
                LastErrorMessage = reasonForFailure
            };

            // `CacheBase.Insert` sẽ lưu object `retryJob` vào Redis với một cái key duy nhất.
            bool isSuccess = CacheBase.Insert(request.ApplicationNumber, retryJob);
            if (!isSuccess)
            {
                LogController.LogError($"CacheBase.Insert for key {retryJob.JobKey} returned false.");
            }
        }

        private static bool SaveLoanApplication(ApplicationRequestData request, out string message, LoanApplicationData application = null)
        {
            message = string.Empty;
            try
            {
                application = BuildLoanApplication(request, application);

                if (request.ApplicationGUID != Guid.Empty.ToString())
                {
                    return false;
                }

                return LoanApplicationContext.InsertApplication(application);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                message = ex.Message + "-" + ex.InnerException?.Message;
                return false;
            }
        }

        private static List<ApplicationDocumentBackup> BackupDocument(List<LoanApplicationGroupDocumentData> applicationGroupDocuments)
        {
            List<ApplicationDocumentBackup> applicationDocumentBackups = new List<ApplicationDocumentBackup>();

            try
            {
                applicationGroupDocuments.ForEach(groupDoc =>
                {
                    ApplicationDocumentBackup applicationDocumentBackup = new ApplicationDocumentBackup();
                    applicationDocumentBackup.LoanApplicationId = groupDoc.LoanApplicationId;
                    applicationDocumentBackup.Name = groupDoc.Name;
                    applicationDocumentBackup.DisplayName = groupDoc.DisplayName;

                    groupDoc.Documents[0].DocumentPaths.ForEach(path =>
                    {
                        ApplicationDocumentPathBackup applicationDocumentPathBackup = new ApplicationDocumentPathBackup();
                        applicationDocumentPathBackup.Path = path.Path;
                        applicationDocumentBackup.Paths.Add(applicationDocumentPathBackup);
                    });

                    applicationDocumentBackups.Add(applicationDocumentBackup);
                });
            }
            catch (Exception ex)
            {
                LogController.LogError(ex + "-" + ex.InnerException?.Message);
            }

            return applicationDocumentBackups;
        }

        public static LoanApplicationData GetLoanApplication(Guid id)
        {
            return LoanApplicationContext.GetLoanApplication(id, true);
        }

        private static LoanApplicationData BuildLoanApplication(ApplicationRequestData request, LoanApplicationData application = null)
        {
            application = new LoanApplicationData();
            application.Id = request.LoanApplicationId;
            application.Status = VCASStateEnum.Pending;
            application.CreatedAt = DateTime.Now;
            application.TotalTicket = 0;
            application.CustomerStatus = 0;
            application.Level = 0;
            application.IsMoveToKYC = true;
            application.IsOtherCompanyPhone = false;
            application.EmbossedCard = false;
            application.CustomerType = request.CustomerType;
            application.Source = request.Source;
            application.PreviousSource = request.Source;
            application.IsSupportNFC = request.IsSupportNFC;
            application.IsCCCDChip = request.IsCCCDChip;
            application.CountVerifySelfie = 0;
            application.LatestStep = 0;
            application.Comment = request.Comment;
            application.ModifiedAt = DateTime.Now;
            application.IsRPALink = request.IsRPALink;
            application.IsDocumentAuto = request.IsDocumentAuto;
            application.DeviceID = request.DeviceID;

            if (request.PersonalInfo != null)
            {
                application.FullName = request.PersonalInfo.FullName;
                application.Gender = request.PersonalInfo.Gender;
                application.BirthdayDay = request.PersonalInfo.DateOfBirth.Day;
                application.BirthdayMonth = request.PersonalInfo.DateOfBirth.Month;
                application.BirthdayYear = request.PersonalInfo.DateOfBirth.Year;
                application.PhoneNumber = request.PersonalInfo.PhoneNumber;
                application.IdentityCardNumber = request.PersonalInfo.IdentityNumber;
                application.OldIdentityCardNumber = request.PersonalInfo.OldIdentityNumber;
                application.IdentityCardIssuedDateDay = request.PersonalInfo.DateIssue.Day;
                application.IdentityCardIssuedDateMonth = request.PersonalInfo.DateIssue.Month;
                application.IdentityCardIssuedDateYear = request.PersonalInfo.DateIssue.Year;
                application.IdentityCardIssuedAt = request.PersonalInfo.IssuePlace;
                application.Email = request.PersonalInfo.Email;
                application.Education = request.PersonalInfo.Education;
                application.NumberOfDependents = request.PersonalInfo.NumberOfDependents;
                application.MaritalStatus = request.PersonalInfo.MaritalStatus;
                application.ResidentHouseType = request.PersonalInfo.ResidentHouseType;
                application.ResidentTimeMonth = request.PersonalInfo.ResidentTimeMonth;
                application.ResidentTimeYear = request.PersonalInfo.ResidentTimeYear;
                application.CoupleIncome = request.PersonalInfo.CoupleIncome;
            }

            if (request.CompanyInfo != null)
            {
                application.JobInfoCompanyName = request.CompanyInfo.CompanyName;
                application.JobInfoCompanyType = request.CompanyInfo.CompanyType;
                application.JobInfoCompanyPhoneNumber = request.CompanyInfo.PhoneNumber;
                application.JobInfoEmploymentLevel = request.CompanyInfo.JobTitle;
                application.JobInfoLabourContractType = request.CompanyInfo.LabourContractType;
                application.JobInfoAverageNetSalary = (double)request.CompanyInfo.NetSalary;
                application.JobInfoLengthOfWorkingTimeYear = request.CompanyInfo.YearInJob;
                application.JobInfoLengthOfWorkingTimeMonth = request.CompanyInfo.MonthInJob;
                application.JobInfoNumberOfExperienceYear = request.CompanyInfo.YearInProfession;
                application.JobInfoNumberOfExperienceMonth = request.CompanyInfo.MonthInProfession;
                application.SchoolTaxCode = request.CompanyInfo.TaxCode;
                application.JobInfoIncomeType = request.CompanyInfo.IncomeType;
                application.JobInfoSalaryType = request.CompanyInfo.SalaryType;
                application.JobInfoSalaryDay = request.CompanyInfo.SalaryDay;
                application.JobInfoDepartment = request.CompanyInfo.Department;
                application.JobInfoIndustry = request.CompanyInfo.Industry;
                application.JobInfoBonus = (double)request.CompanyInfo.OtherIncome;
            }

            if (request.CardInfo != null)
            {
                //application.JobInfoSalaryType = request.CardInfo.CardType == CardTypeEnum.OmniLiteCard ? F1ValueEnum.OccupationType : "";
                if (request.CardInfo.CardType == CardTypeEnum.OmniLiteCard)
                {
                    application.JobInfoSalaryType = F1ValueEnum.OccupationType;
                }
                else
                {
                    application.JobInfoSalaryType = request.CompanyInfo.SalaryType + string.Empty;
                }

                application.CardType = request.CardInfo.CardType;
                application.DeliveryToCustomerAddress = request.CardInfo.CardDeliveryAddress;
                application.CardDeliveryAddressType = request.CardInfo.CardDeliveryAddressType;
                application.PaymentDueDate = request.CardInfo.PaymentDueDate;
                application.RequestCreditLimit = (double)request.CardInfo.RequestLimit;
            }

            #region ADDRESS INFO

            ApplicationAddressData addressInfo = request.AddressInfo
    .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.PermanentAddress);
            if (addressInfo != null)
            {
                application.RegisteredAddressStreet = addressInfo.Street;
                application.RegisteredAddressWard = addressInfo.WardCode;
                application.RegisteredAddressDistrict = addressInfo.District != null ? addressInfo.District.Link?.CASCode : null;
                application.RegisteredAddressCity = addressInfo.City is Cities province ? province.CASCode :
                                                   addressInfo.City is CityData city ? city.Link?.CASCode : null;
            }

            addressInfo = request.AddressInfo
                .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.ResidentialAddress);
            if (addressInfo != null)
            {
                application.ResidentialAddressStreet = addressInfo.Street;
                application.ResidentialAddressWard = addressInfo.WardCode;
                application.ResidentialAddressDistrict = addressInfo.District != null ? addressInfo.District.Link?.CASCode : null;
                application.ResidentialAddressCity = addressInfo.City is Cities province ? province.CASCode :
                                                    addressInfo.City is CityData city ? city.Link?.CASCode : null;
            }

            addressInfo = request.AddressInfo
                .FirstOrDefault(item => item.AddressType == F1AddressTypeEnum.OfficeAddress);
            if (addressInfo != null)
            {
                application.JobInfoWorkingAddressStreet = addressInfo.Street;
                application.JobInfoWorkingAddressWard = addressInfo.WardCode;
                application.JobInfoWorkingAddressDistrict = addressInfo.District != null ? addressInfo.District.Link?.CASCode : null;
                application.JobInfoWorkingAddressCity = addressInfo.City is Cities province ? province.CASCode :
                                                      addressInfo.City is CityData city ? city.Link?.CASCode : null;
            }

            #endregion ADDRESS INFO

            #region REFERENCE INFO

            if (request.ReferenceInfo != null &&
                request.ReferenceInfo.Count > 0)
            {
                List<LoanApplicationReferenceData> references = new List<LoanApplicationReferenceData>();

                for (int i = 0; i < request.ReferenceInfo.Count(); i++)
                {
                    references.Add(new LoanApplicationReferenceData
                    {
                        EmailAddress = request.ReferenceInfo[i].Email,
                        Name = request.ReferenceInfo[i].FullName,
                        Relationship = request.ReferenceInfo[i].Relationship,
                        PhoneNumber = request.ReferenceInfo[i].PhoneNumber,
                    });
                }

                application.References = references;
            }

            #endregion REFERENCE INFO

            #region DOCUMENT INFO

            if (request.DocumentInfo != null && request.DocumentInfo.Any(d => d.DocumentType == DocumentTypeEnum.CustomerAndSale) == false)
            {
                request.DocumentInfo.Add(new ApplicationDocumentRequestData
                {
                    DocumentType = DocumentTypeEnum.CustomerAndSale,
                    DocumentName = DocumentTypeEnum.GetDescription(DocumentTypeEnum.CustomerAndSale),
                    DocumentContents = new List<string>
                    {
                        LinkDefault
                    }
                });
            }

            if (request.DocumentInfo != null &&
                request.DocumentInfo.Count > 0)
            {
                List<LoanApplicationGroupDocumentData> groupDocuments = new List<LoanApplicationGroupDocumentData>();

                for (int i = 0; i < request.DocumentInfo.Count(); i++)
                {
                    DocumentTypeData documentType = GeneralBusiness.GetDocumentType(request.DocumentInfo[i].DocumentType);
                    groupDocuments.Add(new LoanApplicationGroupDocumentData
                    {
                        LoanApplicationId = application.Id,
                        MergeAllDocumentBeforeSend = false,
                        DisplayName = documentType.Remark,
                        Name = documentType.DocumentTypeName
                    });

                    LoanApplicationDocumentData document = new LoanApplicationDocumentData
                    {
                        DisplayName = documentType.Remark,
                        Name = documentType.DocumentTypeName
                    };
                    groupDocuments[i].Documents = new List<LoanApplicationDocumentData> { document };

                    List<LoanApplicationDocumentPathData> path = new List<LoanApplicationDocumentPathData>();
                    foreach (string item in request.DocumentInfo[i].DocumentContents)
                    {
                        string pathUrl = item.Contains("?") ? ExtractBaseUrl(item) : item;
                        string reviewPath = item.Contains("?") ? "" : ResizeLink(item);
                        string publicPath = item.Contains("?") ? item : "";
                        path.Add(new LoanApplicationDocumentPathData
                        {
                            Path = pathUrl,
                            ReviewPath = reviewPath,
                            PublicPath = publicPath,
                            CreatedAt = DateTime.Now
                        }); ;
                    }

                    document.DocumentPaths = path;
                }

                application.GroupDocuments = groupDocuments;
            }

            #endregion DOCUMENT INFO

            application.Term = request.Term;
            return application;
        }

        private static string ExtractBaseUrl(string s3Url)
        {
            // Lấy phần trước dấu ?
            int queryIndex = s3Url.IndexOf('?');
            if (queryIndex > 0)
            {
                return s3Url.Substring(0, queryIndex);
            }
            return s3Url;
        }

        private static string ResizeLink(string path)
        {
            string resizeLink = string.Empty;

            try
            {
                AmazonBusiness.Download(path, out byte[] content);
                using (Stream responseStream = new MemoryStream(content))
                {
                    byte[] image = ImageBusiness.ScaleImage(responseStream, 200, 200);
                    string filename = $"{FunctionBase.GetGUID()}_review.{FileExtensionEnum.JPG}";
                    AmazonBusiness.Upload(filename, image, out resizeLink);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return resizeLink;
        }

        public static ApplicationData BuildApplicationCMS(LoanApplicationData lead, ProcessData cmData)
        {
            if (cmData.SchemeCode <= 0 || cmData.ApprovedLimit <= 0 ||
                cmData.CIFNumber <= 0)
            {
                return null;
            }

            ApplicationData application = new ApplicationData();
            application.ApplicationNumber = lead.SubmittedApplicationNumber;
            application.ApproveLimit = cmData.ApprovedLimit;
            application.SchemeCode = cmData.SchemeCode;
            application.CIFNumber = cmData.CIFNumber;
            application.IsDigitalCard = cmData.IsDigitalCard;

            application.FullName = lead.FullName;
            application.Gender = lead.Gender;
            application.Email = lead.Email;
            application.CardType = lead.CardType;

            #region Thêm một số trường để gọi cms

            string finalReferenceName = string.Empty;
            string finalReferencePhoneNumber = string.Empty;
            string directDebitDate = string.Empty;
            CasData casResponse = CardContext.QueryCasData(lead.SubmittedApplicationNumber);
            if (application.CardType == CardTypeEnum.TiktokCard)
            {
                casResponse.ShiftLength = "24";
                directDebitDate = FunctionBase.GetCurrentDate();
            }
            else if (lead.LastSubmittedTime.HasValue)
            {
                int shiftLength = int.Parse(casResponse.ShiftLength);
                DateTime approveDate = DateTime.Parse(lead.LastSubmittedTime.ToString()).AddMonths(1);
                if (shiftLength == 1)
                {
                    directDebitDate = approveDate.ToString("yyyyMM01");
                }
                else
                {
                    int debitDay = shiftLength - 1;
                    if (0 < debitDay && debitDay < 10)
                        directDebitDate = approveDate.ToString($"yyyyMM0{debitDay}");
                    else
                        directDebitDate = approveDate.ToString($"yyyyMM{debitDay}");
                }
            }

            if (lead.References != null)
            {
                if (lead.References.Any())
                {
                    var references = lead.References.OrderByDescending(s => s.Id).ToList();
                    finalReferenceName = references[0].Name;
                    finalReferencePhoneNumber = references[0].PhoneNumber;
                }
            }

            application.IsNew = lead.EmbossedCard == false;
            application.AccountNumber = lead.AccountNumber;
            application.CardNumber = lead.CardNumber;
            application.CustomerNumber = casResponse.CustomerNumber.ToString();
            application.CstReferenceName = finalReferenceName;
            application.CstReferencePhoneNum = finalReferencePhoneNumber;
            application.CstIdIssuePlace = casResponse.CstIdIssuePlace;
            application.AddressType = casResponse.AddressTypeSvap;
            application.AddressRegion = casResponse.CardDeliveryAddressRegion;
            application.AddressCity = casResponse.CardDeliveryAddressCity;
            application.AddressStreet = casResponse.CardDeliveryAddressStreet;
            application.CardDeliveryAddressPostalCode = casResponse.CardDeliveryAddressPostalCode;
            application.CardDeliveryAddressRegionCode = casResponse.CardDeliveryAddressRegionCode;
            application.DeliveryAddress = casResponse.DeliveryAddressMobileNo;
            application.CycleStartDate = casResponse.CycleStartDate;
            application.ShiftLength = int.Parse(casResponse.ShiftLength);
            application.PaymentDate = casResponse.PaymentDate;
            application.CardHolderName = FunctionBase.GetEmbossingName(application.FullName);
            application.PaymentParameter = casResponse.PaymentParameterValue;
            application.DirectDebitDate = directDebitDate;
            application.SurName = casResponse.SurName;
            application.FirstName = casResponse.FirstName;
            application.BirthDatetime = casResponse.Birthday;
            application.Gender = casResponse.Gender;
            application.IdNumber = casResponse.IdNumber;
            application.IssueDatetime = casResponse.IdIssueDate;
            application.MobileNoCnttprmc = casResponse.MobileNoCnttprmc;
            application.Email = casResponse.Email;
            application.MobileNoCnttntfc = casResponse.MobileNoCnttntfc;
            application.RegionAdtphome = casResponse.RegionAdtphome;
            application.CityAdtphome = casResponse.CityAdtphome;
            application.StreetAdtphome = casResponse.StreetAdtphome;
            application.PostalCodeAdtphome = casResponse.PostalCodeAdtphome;
            application.RegionCodeAdtphome = casResponse.RegionCodeAdtphome;
            application.RegionAdtplgla = casResponse.RegionAdtplgla;
            application.CityAdtplgla = casResponse.CityAdtplgla;
            application.StreetAdtplgla = casResponse.StreetAdtplgla;
            application.PostalCodeAdtplgla = casResponse.PostalCodeAdtplgla;
            application.RegionCodeAdtplgla = casResponse.RegionCodeAdtplgla;
            application.RegionAdtpbsna = casResponse.RegionAdtpbsna;
            application.CityAdtpbsna = casResponse.CityAdtpbsna;
            application.StreetAdtpbsna = casResponse.StreetAdtpbsna;
            application.PostalCodeAdtpbsna = casResponse.PostalCodeAdtpbsna;
            application.RegionCodeAdtpbsna = casResponse.RegionCodeAdtpbsna;

            #endregion Thêm một số trường để gọi cms

            return application;
        }

        private static void SendEmailNotify(string title, string email, string content)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("To", email);
            data.Add("Title", title);
            data.Add("Content", content);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.EmailNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            CoreBusiness.Execute(requestInfo);
        }

        public static void AutoApprovedProcess(string requestId, string applicationNumber, string brandCode, string subLink)
        {
            new BPMService(requestId).CallAutoApproved(applicationNumber, brandCode, subLink);
        }

        public static bool InsertCacheEcontractCMS(ProcessData processData)
        {
            //process cms
            ProcessData cmsData = CacheBase.Receive<ProcessData>()
                .FirstOrDefault(i => i.ApplicationNumber == processData.ApplicationNumber);

            if (cmsData != null)
            {
                cmsData.TimesRetry = cmsData.TimesRetry > 0 ? cmsData.TimesRetry - 1 : TimeRetry;
                cmsData.ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual);
                cmsData.ProcessType = processData.ProcessType;
                CacheBase.Update(cmsData.ApplicationNumber, cmsData);

                return true;
            }

            processData.PreviousSource = processData.Source;
            processData.TimesRetry = TimeRetry;
            processData.ExecuteAt = DateTime.Now.AddSeconds(SecondRetryManual);

            CacheBase.Insert(processData.ApplicationNumber, processData);
            return true;
        }

        public static bool CheckEmailToCreateLoanApplication(string requestId, string pEmail, out bool responseData, out string responseMessage)
        {
            responseMessage = string.Empty;
            responseData = false;

            if (FunctionBase.IsInvalidEmail(pEmail))
            {
                responseMessage = ResponseEnum.GetDescription("invalid input");
                return false;
            }

            try
            {
                responseData = LoanApplicationContext.CheckEmailToCreateLoanApplication(pEmail);
                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                responseMessage = ResponseEnum.GetDescription(ResponseEnum.Error);
                return false;
            }
        }

        public static bool ExpectedLoanInformation(string requestID, string pApplNumber, out string responseMessage, ref ExpectedLoanInformationResponseData responseData)
        {
            responseMessage = string.Empty;

            try
            {
                LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplicationByAppl(pApplNumber, true);
                if (loanApplication == null)
                {
                    responseMessage = ResponseEnum.GetDescription(ResponseEnum.Error);
                    LogController.LogTrace(requestID, "LoanApplicationContext.GetLoanApplicationStatus return null");
                    return false;
                }

                if (loanApplication.Status != VCASStateEnum.Approved)
                {
                    responseMessage = "không đủ điều kiện lấy thông tin khoản vay dự kiến";
                    LogController.LogTrace(requestID, $"không đủ điều kiện lấy thông tin khoản vay dự kiến loanApplication: {FunctionBase.Serialize(loanApplication)}");
                    return false;
                }

                responseData.CardInfo = new ExpectedLoanInformationCardInfo
                {
                    AccountNumber = loanApplication.AccountNumber,
                    CardId = loanApplication.CardId,
                    CardType = loanApplication.CardType,
                    InterestRate = loanApplication.InterestRate.HasValue ? loanApplication.InterestRate.Value : 0,
                    CardLimit = loanApplication.RequestCreditLimit.HasValue ? loanApplication.RequestCreditLimit.Value : 0,
                };
                responseData.PersonalInfo = new ExpectedLoanInformationPersonalInfo
                {
                    FullName = loanApplication.FullName,
                    TermInfo = loanApplication.Term.HasValue ? loanApplication.Term.Value : 0,
                    PaymentDueDate = loanApplication.PaymentDueDate.HasValue ? loanApplication.PaymentDueDate.Value : 0,
                };
                responseData.ExpectedPaymentPlan = CalculatePaymentPlan(new PaymentPlanApplicationData
                {
                    Term = responseData.PersonalInfo.TermInfo,
                    InterestRate = responseData.CardInfo.InterestRate / 100,
                    Principal = responseData.CardInfo.CardLimit,
                    InvoiceDay = responseData.PersonalInfo.PaymentDueDate,
                });

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                responseMessage = ResponseEnum.GetDescription(ResponseEnum.Error);
                return false;
            }
        }

        /// <summary>
        /// tính toán thông tin khoản vay dự kiến
        /// </summary>
        /// <param name="paymentPlanApplication"></param>
        /// <returns></returns>
        private static PaymentPlanResponseData CalculatePaymentPlan(PaymentPlanApplicationData paymentPlanApplication)
        {
            PaymentPlanResponseData paymentPlanData = new PaymentPlanResponseData();

            int term = paymentPlanApplication.Term;
            double interestRate = paymentPlanApplication.InterestRate;
            double instalmentAmount = paymentPlanApplication.InstalmentAmount;

            double principal = paymentPlanApplication.Principal;
            DateTime startDate = paymentPlanApplication.DisbursemnetDate;
            int invoiceDay = paymentPlanApplication.InvoiceDay;

            paymentPlanData.TotalBefore = principal;

            if (term <= 0 || interestRate <= 0 || principal <= 0 || invoiceDay <= 0)
            {
                LogController.LogError($"data from loanapp is not valid: {FunctionBase.Serialize(paymentPlanApplication)}");
                return null;
            }

            DateTime endDate;
            if (startDate.Day < invoiceDay)
            {
                endDate = new DateTime(startDate.Year, startDate.Month, invoiceDay);
            }
            else
            {
                DateTime nextMonth = startDate.AddMonths(1);
                endDate = new DateTime(nextMonth.Year, nextMonth.Month, invoiceDay);
            }

            for (int i = 0; i < term; i++)
            {
                TimeSpan difference = endDate.Date - startDate.Date;
                int dayRange = difference.Days;

                double interestAmount = ((principal * interestRate) / 365) * dayRange;
                double EMI = instalmentAmount + interestAmount;
                paymentPlanData.Payments.Add(new PaymentAtMonthData
                {
                    Term = i + 1,
                    Emi = Math.Ceiling(EMI),
                });

                startDate = endDate;
                endDate = endDate.AddMonths(1);
                principal -= instalmentAmount;
            }

            paymentPlanData.TotalAfter = Math.Ceiling(paymentPlanData.Payments.Sum(s => s.Emi));

            return paymentPlanData;
        }

        /// <summary>
        /// lấy thông tin payment plan chính xác
        /// </summary>
        /// <param name="pAccountNumber"></param>
        /// <returns></returns>
        private static List<CMSInstalmentLoanDetailData> CallCMSInstalmentLoanDetail(string pAccountNumber)
        {
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { PluginFieldEnum.AccountNumber,  pAccountNumber},
            };

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.CMSInstalmentLoanDetail;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData response = CoreBusiness.Execute(requestInfo);
            return FunctionBase.Deserialize<List<CMSInstalmentLoanDetailData>>(response.Data);
        }

        public static bool AccurateLoanInformation(string requestID, string pAccountNumber, out string responseMessage, ref ExpectedLoanInformationResponseData responseData)
        {
            responseMessage = string.Empty;

            try
            {
                List<CMSInstalmentLoanDetailData> instalmentLoanDetails = CallCMSInstalmentLoanDetail(pAccountNumber);
                if (instalmentLoanDetails == null || !instalmentLoanDetails.Any())
                {
                    LogController.LogTrace(requestID, "CallCMSInstalmentLoanDetail return null");
                    return false;
                }

                CMSInstalmentLoanDetailData firstItem = instalmentLoanDetails.First();

                responseData.CardInfo = new ExpectedLoanInformationCardInfo
                {
                    AccountNumber = firstItem.AccountNumber,
                    CardId = firstItem.CardId,
                    CardType = firstItem.CardType,
                    InterestRate = firstItem.InterestRate,
                    CardLimit = firstItem.CardLimit,
                };
                responseData.PersonalInfo = new ExpectedLoanInformationPersonalInfo
                {
                    FullName = firstItem.FullName,
                    TermInfo = firstItem.InstallmentPeriodTotal,
                    PaymentDueDate = firstItem.InstallmentDate.Day,
                };
                responseData.ExpectedPaymentPlan = new PaymentPlanResponseData
                {
                    Payments = instalmentLoanDetails.Select(s => new PaymentAtMonthData
                    {
                        Term = s.InstallmentPeriod,
                        Emi = s.InstallmentAmount + s.InterestAmount,
                    }).ToList(),
                    TotalAfter = Math.Ceiling(instalmentLoanDetails.Select(s => new PaymentAtMonthData
                    {
                        Term = s.InstallmentPeriod,
                        Emi = s.InstallmentAmount + s.InterestAmount,
                        IsPaid = s.PaymentAmount > 0,
                    }).Sum(s => s.Emi)),
                    TotalBefore = firstItem.OperationAmount
                };

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                responseMessage = ResponseEnum.GetDescription(ResponseEnum.Error);
                return false;
            }
        }

        public static bool LoanDisbursement(string requestId, LoanDisbursementRequestData requestData, out string responseMessage, out LoanDisbursementResponseData responseData)
        {
            responseMessage = string.Empty;
            responseData = null;

            try
            {
                CustomerData eContractCustomer = EContractContext.GetEContractData(string.Empty, requestData.CIFNumber);
                if (eContractCustomer == null)
                {
                    throw new LoanDisbursementStepException(requestId, "GetEContractCustomerByCIFNumber return null");
                }
                LogController.LogTrace(requestId, eContractCustomer, ContentEnum.JSON, "GetEContractData response");

                LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplicationByAppl(eContractCustomer.ApplicationNumber, isShortInfor: true);
                if (loanApplication == null)
                {
                    throw new LoanDisbursementStepException(requestId, "GetLoanApplicationByAppl return null");
                }
                LogController.LogTrace(requestId, eContractCustomer, ContentEnum.JSON, "GetLoanApplicationByAppl response");

                /* INQUIRY */
                PaymentInquiryRequestData paymentInquiryRequestData = new PaymentInquiryRequestData
                {
                };
                PaymentInquiryResponseData paymentInquiryResponseData = CallDisbursementApi<PaymentInquiryRequestData, PaymentInquiryResponseData>(requestId, FunctionAPIEnum.PaymentInquiry, paymentInquiryRequestData);
                if (paymentInquiryResponseData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.PaymentInquiry} return null");
                }

                /* HOLD HẠN MỨC */
                CMSDisbursementTransferRequestData cMSDisbursementTransferRequestData = new CMSDisbursementTransferRequestData
                {
                };
                CMSDisbursementTransferResponseData cMSDisbursementTransferResponseData = CallDisbursementApi<CMSDisbursementTransferRequestData, CMSDisbursementTransferResponseData>(requestId, FunctionAPIEnum.CMSDisbursementTransfer, cMSDisbursementTransferRequestData);
                if (cMSDisbursementTransferResponseData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.CMSDisbursementTransfer} return null");
                }

                /* ESCROW */
                PaymentInquiryEscrowRequestData paymentInquiryEscrowRequestData = new PaymentInquiryEscrowRequestData
                {
                };
                PaymentInquiryEscrowResponseData paymentInquiryEscrowResponseData = CallDisbursementApi<PaymentInquiryEscrowRequestData, PaymentInquiryEscrowResponseData>(requestId, FunctionAPIEnum.PaymentInquiryEscrow, paymentInquiryEscrowRequestData);
                if (paymentInquiryEscrowResponseData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.PaymentInquiryEscrow} return null");
                }

                /* FUNDTRANSFER */
                PaymentFundTransferRequestData paymentFundTransferRequestData = new PaymentFundTransferRequestData
                {
                };
                PaymentFundTransferResponseData paymentFundTransferResponseData = CallDisbursementApi<PaymentFundTransferRequestData, PaymentFundTransferResponseData>(requestId, FunctionAPIEnum.PaymentFundTransfer, paymentFundTransferRequestData);
                if (paymentFundTransferRequestData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.PaymentFundTransfer} return null");
                }

                /* TRANSACTION STATUS QUERY */
                PaymentStatusQueryRequestData paymentStatusQueryRequestData = new PaymentStatusQueryRequestData
                {
                };
                PaymentStatusQueryResponseData paymentStatusQueryResponseData = CallDisbursementApi<PaymentStatusQueryRequestData, PaymentStatusQueryResponseData>(requestId, FunctionAPIEnum.PaymentStatusQuery, paymentStatusQueryRequestData);
                if (paymentStatusQueryResponseData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.PaymentStatusQuery} return null");
                }

                /* COMPLETION */
                CMSDisbursementCompletionRequestData cMSDisbursementCompletionRequestData = new CMSDisbursementCompletionRequestData
                {
                };
                CMSDisbursementCompletionResponseData cMSDisbursementCompletionResponseData = CallDisbursementApi<CMSDisbursementCompletionRequestData, CMSDisbursementCompletionResponseData>(requestId, FunctionAPIEnum.CMSDisbursementCompletion, cMSDisbursementCompletionRequestData);
                if (cMSDisbursementCompletionResponseData == null)
                {
                    throw new LoanDisbursementStepException(requestId, $"Call {FunctionAPIEnum.CMSDisbursementCompletion} return null");
                }

                return true;
            }
            catch (NeedReversalException ex)
            {
                CMSReversalDisbursementResponseData cMSReversalDisbursementResponseData = CallDisbursementApi<CMSReversalDisbursementRequestData, CMSReversalDisbursementResponseData>(requestId, FunctionAPIEnum.CMSReversalDisbursement, ex.ReversalInfo);

                if (cMSReversalDisbursementResponseData == null)
                {
                    LogController.LogTrace(requestId, $"Call {FunctionAPIEnum.CMSReversalDisbursement} return null");
                }
            }
            catch (LoanDisbursementStepException ex)
            {
                ex.Handle();
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            return false;
        }

        private static Y CallDisbursementApi<T, Y>(string requestId, string apiName, T requestData) where T : class where Y : class
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestId;
            requestInfo.Function = apiName;
            requestInfo.Data = FunctionBase.Serialize(requestData);

            ResponseData response = CoreBusiness.Execute(requestInfo);

            if (response.ResponseCode == ResponseEnum.Success)
            {
                return FunctionBase.Deserialize<Y>(response.Data);
            }
            return null;
        }

        public static bool GetPublicLinks(GetPublicLinksRequest request)
        {
            if (request?.DocumentInfo == null || !request.DocumentInfo.Any())
            {
                return false;
            }

            try
            {
                request.DocumentInfo.ForEach(req =>
                {
                    for (int i = 0; i < req.DocumentContents.Count(); i++)
                    {
                        string result = string.Empty;
                        AmazonBusiness.GetPreSignedUrl(req.DocumentContents[i], out result);

                        req.DocumentContents[i] = result;
                    }
                });

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }
            return false;
        }

        public static CustomerResponseData LoanApplicationDup(string identity)
        {
            CustomerResponseData responseData = new CustomerResponseData();
            try
            {
                List<ApplicationDuplicateData> duplicateData = ODSContext.GetDuplicateData(identity, string.Empty);

                responseData.IsExist = duplicateData.Any(d =>
                    FunctionBase.IsInArray(d.StageName, F1StageEnum.Approve, F1StageEnum.Complete)
                    && d.AccountStatus != AccountStatusEnum.Close);
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return responseData;
            }

            return responseData;
        }

        private static void SendDOPCallback(string applicationNumber, string phoneNumber, string cifNumber,
            string accountNumber, int syncFlag, string updateTime, string logApproval,
            string approvalStatus, string note, string schemeCode, int approveLimit, string appGuid = "", bool isSuccess = true, string failReason ="")
        {
            DOPCardCallbackRequest callbackRequest = new DOPCardCallbackRequest
            {
                ApplicationNumber = applicationNumber,
                Phone = phoneNumber,
                CifNumber = cifNumber,
                AccountNumber = accountNumber,
                ApprovalStatus = approvalStatus,
                SyncFlag = syncFlag,
                UpdateTime = updateTime,
                LogApproval = logApproval,
                Note = note,
                SchemeApproved = schemeCode,
                LimitApproved = approveLimit,
                ApplicationGuid = appGuid,
                IsSuccess = isSuccess,
                FailReason = failReason,
            };

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.DOPCardCallback;
            requestInfo.Data = FunctionBase.Serialize(callbackRequest);
            CoreBusiness.Execute(requestInfo);
        }
    }

    public class NeedReversalException : Exception
    {
        public CMSReversalDisbursementRequestData ReversalInfo { get; }

        public NeedReversalException(string message, CMSReversalDisbursementRequestData ReversalInfo) : base(message)
        {
            this.ReversalInfo = ReversalInfo;
        }
    }

    public class LoanDisbursementStepException : Exception
    {
        public string RequestId { get; }

        public LoanDisbursementStepException(string RequestId, string message) : base(message)
        {
            this.RequestId = RequestId;
        }

        public void Handle()
        {
            LogController.LogTrace(this.RequestId, this.Message);
        }
    }
}