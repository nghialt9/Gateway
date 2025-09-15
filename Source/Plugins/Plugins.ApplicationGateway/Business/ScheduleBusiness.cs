using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Timers;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using Timer = System.Timers.Timer;

namespace Plugins.ApplicationGateway.Business
{
    public static class ScheduleBusiness
    {
        private static readonly string EmailTemplate = PluginSetting.Get(PluginSettingEnum.EmailTemplate);
        private static readonly string AdminEmails = PluginSetting.Get(PluginSettingEnum.EmailAdminAddress);

        private static readonly string EmailNotifyTemplate = PluginSetting.Get(PluginSettingEnum.EmailNotifyTemplate);
        private static readonly string NotifyEmails = PluginSetting.Get(PluginSettingEnum.EmailNotifyAddress);

        private static readonly string FolderWatcher = PluginSetting.Get(PluginSettingEnum.FolderWatcher);
        private static readonly string FolderStorage = PluginSetting.Get(PluginSettingEnum.FolderStorage);
        private static readonly string FolderExport = PluginSetting.Get(PluginSettingEnum.FolderExport);
        private static readonly int WaitTimeout = UnitEnum.Second * 1;

        internal static readonly Timer ScheduleTimerPrepare;
        internal static readonly Timer ScheduleTimerSubmit;
        internal static readonly Timer ScheduleTimerNotify;

        private static readonly string AdminHCMEmails = PluginSetting.Get(PluginSettingEnum.EmailAdminHCM);
        private static readonly string AdminHNEmails = PluginSetting.Get(PluginSettingEnum.EmailAdminHN);
        private static readonly byte[] KBankReportTemplate;

        
        private static readonly string KBankImportFolder;
        private static readonly string KBankExportFolder;
        private static readonly string KBankImportFileName;
        private static readonly string KBankExportFileName;
        private static readonly int KBankImportHour;
        private static readonly int KBankExportHour;

        private static readonly Semaphore ScheduleSemaphore = new Semaphore(1, 10, FunctionBase.GetGUID());

        static ScheduleBusiness()
        {
            // Init Templates
            try
            {
                string applicationPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
                string templateFile = $"{applicationPath}Resources/Plugins.ApplicationGateway/" +
                                          PluginSetting.Get(PluginSettingEnum.TemplateReportKBank);
                KBankReportTemplate = FunctionBase.ReadAllBytes(templateFile);

                KBankImportFolder = PluginSetting.Get(PluginSettingEnum.KBankSFTPImportFolder);
                KBankExportFolder = PluginSetting.Get(PluginSettingEnum.KBankSFTPExportFolder);
                KBankImportFileName = PluginSetting.Get(PluginSettingEnum.KBankImportFileName);
                KBankExportFileName = PluginSetting.Get(PluginSettingEnum.KBankExportFileName);
                KBankImportHour = PluginSetting.Get<int>(PluginSettingEnum.KBankImportHour);
                KBankExportHour = PluginSetting.Get<int>(PluginSettingEnum.KBankExportHour);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }


            // Schedule settings
            bool isEnableSchedule = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableSchedule);
            if (isEnableSchedule == false)
            {
                return;
            }

            ScheduleTimerPrepare = new Timer(UnitEnum.Minute * 10);
            ScheduleTimerPrepare.Elapsed += ProcessOnPrepare;
            ScheduleTimerPrepare.AutoReset = true;
            ScheduleTimerPrepare.Start();

            ScheduleTimerSubmit = new Timer(UnitEnum.Minute * 10);
            ScheduleTimerSubmit.Elapsed += ProcessOnSubmit;
            ScheduleTimerSubmit.AutoReset = true;
            ScheduleTimerSubmit.Start();

            ScheduleTimerNotify = new Timer(UnitEnum.Minute * 20);
            ScheduleTimerNotify.Elapsed += ProcessOnNotify;
            ScheduleTimerNotify.AutoReset = true;
            ScheduleTimerNotify.Start();

            // Run Watcher
            StartWatcher();

            // Import existing file
            if (Directory.Exists(FolderWatcher))
            {
                foreach (string filePath in Directory.GetFiles(FolderWatcher))
                {
                    ProcessImportFile(filePath);
                }
            }
        }

        public static void Initialize()
        {
        }


        [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
        public static void StartWatcher()
        {
            try
            {
                FileSystemWatcher watcher = new FileSystemWatcher();
                watcher.Path = FolderWatcher;
                

                watcher.NotifyFilter = NotifyFilters.LastAccess
                                       | NotifyFilters.LastWrite
                                       | NotifyFilters.FileName
                                       | NotifyFilters.DirectoryName;

                watcher.Filter = "*.xlsx";

                watcher.Created += ProcessOnCreated;
                watcher.EnableRaisingEvents = true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
        }

        public static void ProcessOnCreated(object source, FileSystemEventArgs e)
        {
            Thread.Sleep(WaitTimeout);
            LogController.LogInfo($"Begin import file: {e.Name}");

            try
            {
                string currentDateTime = FunctionBase.GetCurrentDateTime();
                string fileName = $"{Path.GetFileNameWithoutExtension(e.Name)}_{currentDateTime}{Path.GetExtension(e.Name)}";
                string filePath = FolderStorage + fileName;

                // Copy file to import folder
                File.Copy(e.FullPath, filePath);

                // Remove file from watcher folder
                File.Delete(e.FullPath);

                // Read file
                ImportFile(filePath);
            }
            catch (Exception exception)
            {
                LogController.LogInfo($"End import file {e.Name} with error.");
                LogController.LogError(exception);
            }
        }

        private static void ProcessImportFile(string sourceFile)
        {
            if (string.IsNullOrWhiteSpace(sourceFile))
            {
                return;
            }

            string currentDateTime = FunctionBase.GetCurrentDateTime();
            string fileName = $"{Path.GetFileNameWithoutExtension(sourceFile)}_{currentDateTime}{Path.GetExtension(sourceFile)}";
            string filePath = FolderStorage + fileName;

            // Copy file to import folder
            File.Copy(sourceFile, filePath);

            // Remove file from watcher folder
            File.Delete(sourceFile);

            // Read file
            ImportFile(filePath);
        }


        public static void ImportFile(string filePath)
        {
            List<LeadFileRecordData> result;

            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (MemoryStream stream = new MemoryStream())
            {
                fileStream.CopyTo(stream);
                string content = KBankBusiness.Import(stream);

                result = FunctionBase.Deserialize<List<LeadFileRecordData>>(content);
                foreach (LeadFileRecordData info in result)
                {
                    if (KBankBusiness.ValidateData(info, out string stateCode, out string message) == false)
                    {
                        info.ResponseDescription = message;
                        info.ResponseCode = ResponseEnum.BadRequest;
                        info.ResponseDateTime = FunctionBase.GetDateTimeModify();
                        info.StateCode = stateCode;
                    }
                    else
                    {
                        info.RequestID = FunctionBase.GetGUID("D");
                        info.StateCode = LeadStateEnum.Prepare;
                    }
                }
            }

            Save(Path.GetFileName(filePath), result);
        }

        private static void Save(string fileName, List<LeadFileRecordData> listRecords)
        {
            LeadFileData file = new LeadFileData();
            file.Records = listRecords;
            file.DateTimeCreate = FunctionBase.GetDateTimeModify();
            file.FileName = fileName;
            file.Source = "KBank";

            LeadContext.Insert(file);
        }

        private static List<LeadFileRecordData> SelectTop(string stageCode, int total)
        {
            return LeadContext.SelectTop(stageCode, total);
        }

        private static bool UpdateState(LeadFileRecordData lead, string stateCode)
        {
            return LeadContext.UpdateState(lead, stateCode);
        }

        private static List<LeadFileRecordData> GetAllRecords()
        {
            return LeadContext.GetAllRecords();
        }

        private static List<LeadFileRecordData> GetTotalRecords()
        {
            return LeadContext.GetTotalRecords(DateTime.Now);
        }

        private static bool UpdateExportState(List<LeadFileRecordData> leads)
        {
            return LeadContext.UpdateExportState(leads);
        }


        private static void ProcessOnPrepare(object source, ElapsedEventArgs e)
        {
            ScheduleTimerPrepare.Stop();

            try
            {
                LogController.LogInfo("Schedule Prepare: Start Schedule.");

                // Process files
                int totalRecords = 0;
                Next:
                List<LeadFileRecordData> listRequests = SelectTop(LeadStateEnum.Prepare, 10);
                if (listRequests.Count == 0)
                {
                    goto End;
                }

                foreach (LeadFileRecordData lead in listRequests)
                {
                    // Set Stage is Inprogress
                    UpdateState(lead, LeadStateEnum.Inprogress);

                    // Split Thread
                    Thread thread = SpawnThread(
                        ScheduleSemaphore,
                        () =>
                        {
                            ProcessPrepare(lead);
                        });
                    thread.Start();
                }

                totalRecords += listRequests.Count;
                goto Next;

                End:
                LogController.LogInfo($"Schedule Prepare: Process {totalRecords} records.");
                LogController.LogInfo("Schedule Prepare: End Schedule.");
            }
            catch (Exception exception)
            {
                LogController.LogInfo("Schedule Prepare: End with Exception.");
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleTimerPrepare.Start();
            }
        }

        private static void ProcessOnSubmit(object source, ElapsedEventArgs e)
        {
            ScheduleTimerSubmit.Stop();

            try
            {
                LogController.LogInfo("Schedule Submit: Start Schedule.");

                // Process files
                int totalRecords = 0;
                Next:
                List<LeadFileRecordData> listRequests = SelectTop(LeadStateEnum.Submit, 10);
                if (listRequests.Count == 0)
                {
                    goto End;
                }

                long lastProcessDate = listRequests.Max(item => item.ResponseDateTime);
                DateTime lastDateTime = FunctionBase.GetDate(lastProcessDate.ToString());
                if ((DateTime.Now - lastDateTime).TotalMinutes <= 30)
                {
                    goto End;
                }

                foreach (LeadFileRecordData lead in listRequests)
                {
                    // Set Stage is Inprogress
                    UpdateState(lead, LeadStateEnum.Inprogress);

                    // Split Thread
                    Thread thread = SpawnThread(
                        ScheduleSemaphore,
                        () =>
                        {
                            ProcessSubmit(lead);
                        });
                    thread.Start();
                }

                totalRecords += listRequests.Count;
                goto Next;

                End:
                LogController.LogInfo($"Schedule Submit: Process {totalRecords} records.");
                LogController.LogInfo("Schedule Submit: End Schedule.");
            }
            catch (Exception exception)
            {
                LogController.LogInfo("Schedule Submit: End with Exception.");
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleTimerSubmit.Start();
            }
        }

        private static void ProcessOnNotify(object source, ElapsedEventArgs e)
        {
            ScheduleTimerNotify.Stop();

            try
            {
                List<LeadFileRecordData> leads = null;
                LogController.LogInfo("Schedule Notify: Start Schedule.");

                int hour = DateTime.Now.Hour;
                if (hour == KBankImportHour)
                {
                    LogController.LogInfo("Schedule Notify: Download file from SFTP.");
                    DownloadFile();
                }

                if (FunctionBase.IsInArray(hour, KBankExportHour) == false)
                {
                    goto End;
                }


                leads = GetAllRecords();
                if (leads.Count == 0)
                {
                    goto End;
                }

                string currentYearMonth = DateTime.Now.ToString("yyyy/MM");
                string currentDate = DateTime.Now.ToString(PatternEnum.Date);
                string folderPath = $"{FolderExport}/{currentYearMonth}/";
                string fileName = string.Format(KBankExportFileName, currentDate);

                // EXPORT FILES
                ExportFile(folderPath, fileName, leads, KBankReportTemplate);

                // FILE HCM
                List<LeadFileRecordData> applicationHCM = leads
                    .Where(item =>
                        item.CityCode == "79" &&
                        item.StateCode == LeadStateEnum.Done)
                    .ToList();

                if (applicationHCM.Count > 0)
                {
                    fileName = $"KBANK_HCM_{currentDate}.xlsx";
                    SendEmail(AdminHCMEmails, fileName, applicationHCM);
                }

                // FILE HN
                List<LeadFileRecordData> applicationHN = leads
                    .Where(item =>
                        item.CityCode == "01" &&
                        item.StateCode == LeadStateEnum.Done)
                    .ToList();

                if (applicationHN.Count > 0)
                {
                    fileName = $"KBANK_HN_{currentDate}.xlsx";
                    SendEmail(AdminHNEmails, fileName, applicationHN);
                }

                // Set flag export to True
                UpdateExportState(leads);

                End:
                int count = leads?.Count ?? 0;
                LogController.LogInfo($"Schedule Notify: End Schedule. Total {count}");
            }
            catch (Exception exception)
            {
                LogController.LogInfo("Schedule Notify: End with Exception.");
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleTimerNotify.Start();
            }
        }


        private static Thread SpawnThread(Semaphore semaphore, ThreadStart threadStart)
        {
            semaphore.WaitOne();
            return new Thread(threadStart);
        }

        private static void ProcessPrepare(LeadFileRecordData lead)
        {
            try
            {
                bool result = PrepareData(lead, out string message);
                lead.ResponseCode = result ? "" : ResponseEnum.BadRequest;
                lead.ResponseDateTime = FunctionBase.GetDateTimeModify();
                lead.ResponseDescription = message;

                string stageCode = result ? LeadStateEnum.Submit : LeadStateEnum.Failure;

                // Set Stage is Done
                UpdateState(lead, stageCode);
            }
            finally
            {
                ScheduleSemaphore.Release();
            }
        }

        private static bool PrepareData(LeadFileRecordData lead, out string message)
        {
            string data = FunctionBase.Serialize(lead);
            LeadImportData application = FunctionBase.Deserialize<LeadImportData>(data);
            LogController.LogTrace(application.RequestID, $"Start Prepare for {lead.IdentityNumber}");
            try
            {
                bool result;
                message = string.Empty;

                /*
                 * SEND TO CAS
                 */
                if (lead.IsHasApplication == false)
                {
                    result = ApplicationBusiness.CreateApplication(application, out message);
                    if (result == false)
                    {
                        message = $"Send to CAS failure. {message}";
                        LogController.LogTrace(application.RequestID, message);
                        return false;
                    }

                    lead.ApplicationNumber = application.ApplicationNumber;
                    lead.CustomerNumber = application.CustomerNumber;
                    lead.IsHasApplication = true;
                    UpdateState(lead, LeadStateEnum.Inprogress);
                }


                /*
                 * CHECK PCB
                 */
                if (lead.IsHasPCBResult == false)
                {
                    //result = PCBBusiness.SendMessage(application, out string pcbResult);
                    result = PCBBusiness.SendMessage(application);
                    if (result == false)
                    {
                        message = "Send to PCB failure.";
                        LogController.LogTrace(application.RequestID, message);
                        return false;
                    }

                    //lead.PCBResult = pcbResult;
                    lead.PCBResult = string.Empty;
                    lead.IsHasPCBResult = true;
                }

                return true;
            }
            finally
            {
                ResponseData response = new ResponseData();
                response.RequestID = application.RequestID;
                response.ResponseCode = ResponseEnum.Success;
                response.Description = $"End Prepare for {lead.IdentityNumber}";

                LogController.LogTrace(response);
            }
        }

        private static void ProcessSubmit(LeadFileRecordData lead)
        {
            try
            {
                bool result = SubmitData(lead, out string message);
                lead.ResponseCode = result ? ResponseEnum.Success : ResponseEnum.BadRequest;
                lead.ResponseDateTime = FunctionBase.GetDateTimeModify();
                lead.ResponseDescription = message;

                string stageCode = result ? LeadStateEnum.Done : LeadStateEnum.Failure;

                // Set Stage is Done
                UpdateState(lead, stageCode);
            }
            finally
            {
                ScheduleSemaphore.Release();
            }
        }

        private static bool SubmitData(LeadFileRecordData lead, out string message)
        {
            string pcbResult = lead.PCBResult;
            string data = FunctionBase.Serialize(lead);
            LeadImportData request = FunctionBase.Deserialize<LeadImportData>(data);
            LogController.LogTrace(request.RequestID, $"Start Submit for {lead.IdentityNumber}");

            try
            {
                bool result;
                message = string.Empty;

                /*
                 * CHECK SCORING
                 */
                if (lead.IsHasScore == false)
                {
                    result = ScoreBusiness.Scoring(request, pcbResult, out message);
                    lead.SchemeCode = request.SchemeCode;
                    lead.ApproveLimit = request.ApproveLimit;
                    lead.ScoreValue = request.ScoreValue;
                    lead.ScoreCategory = request.ScoreCategory;

                    if (result == false)
                    {
                        LogController.LogTrace(request.RequestID, message);
                        return false;
                    }

                    lead.IsHasScore = true;
                    UpdateState(lead, LeadStateEnum.Inprogress);
                }

                
                /*
                 * SEND TO CMS
                 */
                if (lead.IsHasCard == false)
                {
                    ApplicationData application = ApplicationBusiness.BuildApplication(request);
                    if (application == null)
                    {
                        message = "Build application to CMS failure.";
                        LogController.LogTrace(request.RequestID, message);
                        return false;
                    }

                    #region Thêm một số trường để gọi cms

                    LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplicationByAppl(application.ApplicationNumber);

                    string finalReferenceName = string.Empty;
                    string finalReferencePhoneNumber = string.Empty;
                    string directDebitDate = string.Empty;
                    CasData casResponse = CardContext.QueryCasData(loanApplication.SubmittedApplicationNumber);
                    if (loanApplication.LastSubmittedTime.HasValue)
                    {
                        int shiftLength = int.Parse(casResponse.ShiftLength);
                        DateTime approveDate = DateTime.Parse(loanApplication.LastSubmittedTime.ToString()).AddMonths(1);
                        if (shiftLength == 1)
                        {
                            directDebitDate = approveDate.ToString("yyyyMM01");
                        }
                        else
                        {
                            int debitDay = shiftLength - 1;
                            if (0 < debitDay && debitDay <= 10)
                                directDebitDate = approveDate.ToString($"yyyyMM0{debitDay}");
                            else
                                directDebitDate = approveDate.ToString($"yyyyMM{debitDay}");
                        }
                    }
                    if (loanApplication.References != null)
                    {
                        if (loanApplication.References.Any())
                        {
                            var references = loanApplication.References.OrderByDescending(s => s.Id).ToList();
                            finalReferenceName = references[0].Name;
                            finalReferencePhoneNumber = references[0].PhoneNumber;
                        }
                    }
                    application.CustomerNumber = casResponse.CustomerNumber.ToString();
                    application.ApprovedLimit = loanApplication.ApprovedLimit.HasValue ? loanApplication.ApprovedLimit.Value.ToString() : String.Empty;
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

                    #endregion

                    result = CMSBusiness.RegisterCard(application, out message, out _);
                    if (result == false)
                    {
                        message = $"Send to CMS failure. {message}";
                        LogController.LogTrace(request.RequestID, message);
                        return false;
                    }

                    request.CardEndNumber = application.CardEndNumber;
                    request.AccountNumber = application.AccountNumber;
                    lead.CardEndNumber = application.CardEndNumber;
                    lead.AccountNumber = application.AccountNumber;
                    lead.IsHasCard = true;
                    UpdateState(lead, LeadStateEnum.Inprogress);
                }


                /*
                 * SAVE APPLICATION (vCAS)  
                 */
                result = KBankBusiness.SaveApplication(request);
                if (result == false)
                {
                    message = "Save application failure.";
                    LogController.LogTrace(request.RequestID, message);
                    return false;
                }

                return true;
            }
            finally
            {
                ResponseData response = new ResponseData();
                response.RequestID = request.RequestID;
                response.ResponseCode = ResponseEnum.Success;
                response.Description = $"End Submit for {lead.IdentityNumber}";

                LogController.LogTrace(response);
            }
        }

        private static void SendEmail(
            string emailTo,
            string fileName , 
            List<LeadFileRecordData> leads)
        {
            if (leads.Count == 0)
            {
                return;
            }

            List<KBankExportData> result = FunctionBase.TryConvert<List<KBankExportData>>(leads);
            DataTable dataTable = FunctionBase.ToDataTable(result);
            byte[] fileContent = FunctionBase.ExportToExcel(dataTable);

            Dictionary<string, object> attachment = new Dictionary<string, object>();
            attachment.Add("FileName", fileName);
            attachment.Add("FileType", FileTypeEnum.Excel);
            attachment.Add("FileContent", fileContent);

            List<object> attachments = new List<object>();
            attachments.Add(attachment);

            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary.Add("@CurrentDate", DateTime.Now.ToString(PatternEnum.DateTimeDisplay));
            dictionary.Add("@TotalCustomer", leads.Count.ToString());

            string content = dictionary.Aggregate(EmailTemplate, (current, pair) 
                => current.Replace(pair.Key, pair.Value));

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("To", emailTo);
            data.Add("Cc", AdminEmails);
            data.Add("Title", "Hồ sơ KBANK");
            data.Add("Content", content);
            data.Add("Attachments", attachments);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.EmailNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            CoreBusiness.Execute(requestInfo);
        }

        private static void SendEmailNotify(
            int totalCustomer, 
            int totalFailure)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary.Add("@CurrentDate", DateTime.Now.ToString(PatternEnum.DateTimeDisplay));
            dictionary.Add("@TotalCustomer", totalCustomer.ToString());
            dictionary.Add("@TotalFailure", totalFailure.ToString());

            string content = dictionary.Aggregate(EmailNotifyTemplate, (current, pair)
                => current.Replace(pair.Key, pair.Value));

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("To", NotifyEmails);
            data.Add("Title", "Hồ sơ KBANK - Cảnh Báo");
            data.Add("Content", content);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.EmailNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            CoreBusiness.Execute(requestInfo);
        }

        private static bool ExportFile(string folderPath, string fileName, List<LeadFileRecordData> leads)
        {
            List<KBankExportData> result = FunctionBase.TryConvert<List<KBankExportData>>(leads);
            DataTable dataTable = FunctionBase.ToDataTable(result);
            byte[] bytes = FunctionBase.ExportToExcel(dataTable);
            return FunctionBase.SaveFile(folderPath, fileName, bytes);
        }

        private static bool ExportFile(
            string folderPath,
            string fileName,
            List<LeadFileRecordData> leads,
            byte[] template)
        {
            List<string> applications = leads
                .Select(i => i.ApplicationNumber)
                .ToList();
            List<PCBReportData> scores = ScoreBusiness.GetScoreReport(applications);

            int totalFailure = 0;
            List<KBankReportData> reports = new List<KBankReportData>();
            foreach (LeadFileRecordData lead in leads)
            {
                PCBReportData score = scores.FirstOrDefault(i => i.ApplicationNumber == lead.ApplicationNumber);
                KBankReportData item = new KBankReportData();
                reports.Add(item);

                item.FullName = lead.FullName;
                item.IdentityNumber = lead.IdentityNumber;
                item.SourcePlatform = lead.SourcePlatform;

                if (score != null)
                {
                    item.CreditSource = "PCB";
                    item.CreditResult = score.ScoreCategory?.ToLower() == "binh thuong"
                        ? "PASS"
                        : "NOT PASS";
                    item.CreditStatusIn06 = score.Status6Month ?? 0;
                    item.CreditStatusIn12 = score.Status12Month ?? 0;
                }

                if (lead.StateCode == LeadStateEnum.Done)
                {
                    DateTime approveDate = FunctionBase.GetDate(lead.ResponseDateTime.ToString());
                    string issueDate = approveDate.ToString(PatternEnum.DateDisplay);

                    item.ContactDate = issueDate;
                    item.CardIssueDate = issueDate;
                    item.CreditLine = lead.ApproveLimit;
                }
                else
                {
                    totalFailure++;
                    item.ApplicationResult = "N";
                    item.Reason = lead.ResponseDescription;
                }
            }

            try
            {
                int totalCustomer = leads.Count;
                SendEmailNotify(totalCustomer, totalFailure);
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }


            DataTable dataTable = FunctionBase.ToDataTable(reports);
            byte[] bytes = FunctionBase.ExportToExcel(dataTable, template, false, "A3");
            bool result = FunctionBase.SaveFile(folderPath, fileName, bytes);

            if (result)
            {
                string filePath = folderPath + fileName;
                return UploadFile(filePath, fileName);
            }

            return false;
        }

        private static bool UploadFile(string filePath, string fileName)
        {
            KBankService service = new KBankService();
            return service.UploadFile(filePath, fileName, KBankExportFolder);
        }

        private static bool DownloadFile()
        {
            string fileName = string.Format(KBankImportFileName, DateTime.Now.ToString(PatternEnum.Date));

            KBankService service = new KBankService();
            return service.DownloadFile(KBankImportFolder, fileName, FolderWatcher, true);
        }
    }
}