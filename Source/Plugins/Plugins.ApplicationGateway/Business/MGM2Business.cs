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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Timers;
using Timer = System.Timers.Timer;

namespace Plugins.ApplicationGateway.Business
{
    public static class MGM2Business
    {
        private static readonly int ScheduleProcessInterval;
        internal static Timer ScheduleProcessTimer;
        private static readonly int ScheduleAutoAssignInterval;
        internal static Timer ScheduleAutoAssign;
        static MGM2Business()
        {
            ScheduleProcessInterval =
                FunctionBase.GetCoalesceValue(PluginSetting.Get<int>(PluginSettingEnum.MGMProcessInterval), 10);
            ScheduleAutoAssignInterval =
                FunctionBase.GetCoalesceValue(PluginSetting.Get<int>(PluginSettingEnum.MGMAutoAssignInterval), 60);
        }

        public static void Initialize()
        {
            // Schedule settings
            bool isEnable = PluginSetting.Get<bool>(PluginSettingEnum.MGMIsEnableSchedule);
            if (isEnable == false)
            {
                return;
            }

            ScheduleProcessTimer = new Timer(UnitEnum.Minute * ScheduleProcessInterval);
            ScheduleProcessTimer.Elapsed += ProcessOnSchedule;
            ScheduleProcessTimer.AutoReset = true;
            ScheduleProcessTimer.Start();

            ScheduleAutoAssign = new Timer(UnitEnum.Minute * ScheduleAutoAssignInterval);
            ScheduleAutoAssign.Elapsed += ProcessOnScheduleAutoAssign;
            ScheduleAutoAssign.AutoReset = true;
            ScheduleAutoAssign.Start();
        }

        #region Round Robin AssignToSale
        private static void ProcessOnSchedule(object source, ElapsedEventArgs e)
        {
            ScheduleProcessTimer.Stop();

            try
            {
                LogController.LogInfo("MGM 2.0 Process Schedule: Start Schedule.");
                int totalRecords = 0;

                Next:
                {
                    List<MGMF1ProcessData> members = GetMGMProcesses(50);
                    // Check last time assign
                    DateTime now = DateTime.Now.AddHours(-1);
                    List<MGMF1ProcessData> listMember = new List<MGMF1ProcessData>();
                    foreach (MGMF1ProcessData member in members)
                    {
                        if (string.IsNullOrEmpty(member.CLCAccount) == false)
                        {
                            DateTime assignDate = FunctionBase.ToDateTime(member.DateTimeModify.ToString(), PatternEnum.DateTime);
                            if (assignDate > now)
                            {
                                continue;
                            }                         
                        }
                        listMember.Add(member);
                    }
                    members = listMember;
                    if (members.Count == 0)
                    {
                        goto End;
                    }

                    CheckDedupBlacklist(members);
                    // Assign sale have less handle uncompleted loan app to F1
                    totalRecords += AssignToSales(members);
                    goto Next;
                }
                End:
                {
                    LogController.LogInfo($"MGM 2.0 Process Schedule: Process {totalRecords} records. End Schedule.");
                }
            }
            catch (Exception exception)
            {
                LogController.LogInfo("MGM 2.0 Process Schedule: End with Exception.");
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleProcessTimer.Start();
            }
        }

        private static void ProcessOnScheduleAutoAssign(object source, ElapsedEventArgs e)
        {
            ScheduleAutoAssign.Stop();

            try
            {
                LogController.LogInfo("MGM 2.0 Process Schedule Auto Assign: Start Schedule.");
                int totalRecords = 0;
                ScheduleData schedule = ScheduleContext.GetScheduleByName(ScheduleEnum.APP_AutoAssign);
                if (schedule == null)
                {
                    LogController.LogInfo($"Can not read setting for Schedule:{ScheduleEnum.APP_AutoAssign}");
                    return;
                }

                int currentHour = DateTime.Now.Hour;
                if (currentHour < schedule.TimeStart ||
                    currentHour > schedule.TimeEnd)
                {
                    return;
                }

                if (schedule.IsDisable)
                {
                    LogController.LogInfo($"{ScheduleEnum.APP_AutoAssign} is disabled.");
                    return;
                }

            Next:
                {
                    List<LoanApplicationData> loanApplicationPrepares = LoanApplicationContext.GetListApplicationPre(50);
                    List<LoanApplicationData> loanApplications = new List<LoanApplicationData>();                 
                    // Check validate
                    foreach (LoanApplicationData applicationData in loanApplicationPrepares)
                    {
                        if (LoanApplicationContext.IsDuplicate(applicationData.SubmittedApplicationNumber, applicationData.IdentityCardNumber, applicationData.PhoneNumber, out string reason, out string message, out _) == false)
                        {
                            if (applicationData.DateTimeAssign != null && applicationData.AssignStatus == ScheduleEnum.Tracking)
                            {
                                if (applicationData.DateTimeAssign > DateTime.Now.AddHours(-1) || applicationData.ModifiedAt < DateTime.Now.AddDays(-3))
                                {
                                    continue;
                                }
                            }
                            loanApplications.Add(applicationData);
                        }
                    }
                    if (loanApplications.Count == 0)
                    {
                        goto End;
                    }
                    // Assign sale have less handle uncompleted loan app
                    
                    totalRecords += AutoAssignToSales(loanApplications);
                    goto Next;
                }
            End:
                {
                    LogController.LogInfo($"MGM 2.0 Process Schedule Auto Assign: Process {totalRecords} records. End Schedule.");
                }
            }
            catch (Exception exception)
            {
                LogController.LogInfo("MGM 2.0 Process Schedule Auto Assign: End with Exception.");
                LogController.LogError(exception);
            }
            finally
            {
                ScheduleAutoAssign.Start();
            }
        }

        private static void CheckDedupBlacklist(List<MGMF1ProcessData> members)
        {
            foreach (MGMF1ProcessData member in members)
            {
                if (ApplicationBusiness.IsDuplicate(null, member.IdentityNumber, member.PhoneNumber, out string reason, out string message))
                {
                    member.Step = MGMStepEnum.Rejected;

                    MGMF1Data mgmF1Data = new MGMF1Data();
                    mgmF1Data.MGMF1ID = member.MGMF1ID;
                    mgmF1Data.MGMF0ID = member.MGMF0ID;
                    mgmF1Data.IdentityNumber = member.IdentityNumber;
                    mgmF1Data.FullName = member.FullName;
                    mgmF1Data.Organization = member.Organization;
                    mgmF1Data.Address = member.Address;
                    mgmF1Data.Step = member.Step;
                    mgmF1Data.MGMCode = member.MGMCode;
                    mgmF1Data.PhoneNumber = member.PhoneNumber;
                    mgmF1Data.Reason = reason;
                    mgmF1Data.DateTimeModify = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                    MGMContext.UpdateMGMF1(mgmF1Data);
                }

            }
        }

        private static int AssignToSales(List<MGMF1ProcessData> members)
        {
            int count = 0;
            foreach (MGMF1ProcessData member in members)
            {
                if (member.Step != MGMStepEnum.Created)
                {
                    continue;
                }             
                
                MGMF1Data mgmF1Data = new MGMF1Data();
                LoanApplicationData applicationData = LoanApplicationContext.GetLoanApplicationByPhoneNumber(member.MGMCode);
                if (applicationData != null && IsActiveAccount(applicationData.ConsultantSale))
                {
                    mgmF1Data.CLCAccount = applicationData.ConsultantSale;
                    mgmF1Data.MGMF1ID = member.MGMF1ID;
                    mgmF1Data.MGMF0ID = member.MGMF0ID;
                    mgmF1Data.IdentityNumber = member.IdentityNumber;
                    mgmF1Data.FullName = member.FullName;
                    mgmF1Data.Organization = member.Organization;
                    mgmF1Data.Address = member.Address;
                    mgmF1Data.Step = MGMStepEnum.Assigned;
                    mgmF1Data.MGMCode = member.MGMCode;
                    mgmF1Data.PhoneNumber = member.PhoneNumber;
                    mgmF1Data.DateTimeModify = long.Parse(DateTime.Now.ToString(PatternEnum.DateTime));
                    MGMContext.UpdateMGMF1(mgmF1Data);
                    continue;
                }

                List<MGMRoundRobinData> rrRates = MGMContext.GetMGMRoundRobins().ToList();
                SaleRegionCityData region = GeneralContext.GetSaleRegionCities().Where(p => p.City.LocalName == member.Organization).FirstOrDefault();
                MGMRoundRobinData rrRate = new MGMRoundRobinData();
                if (region != null)
                {
                    List<MGMRoundRobinData> rrRatesByRegion = MGMContext.GetMGMRoundRobins().Where(p => p.RegionCode == region.RegionCode).ToList();
                    if (rrRatesByRegion.Count != 0)
                    {
                        rrRates = rrRatesByRegion;
                    }
                }
                //check remove clc not confirm noti
                List<MGMRoundRobinData> listRate = new List<MGMRoundRobinData>();
                foreach (MGMRoundRobinData rate in rrRates)
                {
                    if (string.Equals(member.CLCAccount, rate.Email))
                    {
                        continue;
                    }
                    listRate.Add(rate);
                }
                rrRates = listRate;
                #region Re-calculate rate
                int j = 0;
                decimal sum = rrRates.Sum(p => p.RoundRobinRate);
                foreach (MGMRoundRobinData rate in rrRates)
                {
                    j++;
                    if (j == rrRates.Count)
                    {
                        rate.RealRoundRobinRate = 100 - rrRates.Sum(p => p.RealRoundRobinRate);
                    }
                    else
                    {
                        rate.RealRoundRobinRate = Math.Round(rate.RoundRobinRate / sum * 100, 0);
                    }
                }
                #endregion

                if (rrRates.Sum(p => p.Count) > 0)
                {
                    rrRates.ForEach(p => p.OrderRoundRobinRate = p.RealRoundRobinRate + Math.Round(p.RealRoundRobinRate / (p.Count + 1), 0));
                    rrRates = rrRates.OrderByDescending(p => p.OrderRoundRobinRate).ToList();
                    j = 0;
                    int min = 100;
                    foreach (MGMRoundRobinData rate in rrRates)
                    {
                        j++;
                        decimal r1 = (decimal)(rate.Count + 1) / rrRates.Sum(p => p.Count) * 100;
                        decimal r2 = rate.RealRoundRobinRate + rate.RealRoundRobinRate / (rate.Count + 1);
                        if (r1 < r2)
                        {
                            rrRate = rate;
                            break;
                        }

                        if (min > (int)Math.Abs(r1 - r2))
                        {
                            min = (int)Math.Abs(r1 - r2);
                            rrRate = rate;
                        }
                    }
                }

                if (FunctionBase.IsAllNullOrWhiteSpace(rrRate.Email) == false)
                {
                    DateTime dateTimeAssign = DateTime.Now;
                    mgmF1Data.MGMF1ID = member.MGMF1ID;
                    mgmF1Data.MGMF0ID = member.MGMF0ID;
                    mgmF1Data.IdentityNumber = member.IdentityNumber;
                    mgmF1Data.FullName = member.FullName;
                    mgmF1Data.Organization = member.Organization;
                    mgmF1Data.Address = member.Address;
                    mgmF1Data.Step = MGMStepEnum.Created;
                    mgmF1Data.MGMCode = member.MGMCode;
                    mgmF1Data.CLCAccount = rrRate.Email;
                    mgmF1Data.PhoneNumber = member.PhoneNumber;
                    mgmF1Data.DateTimeModify = long.Parse(dateTimeAssign.ToString(PatternEnum.DateTime));
                    string id = "MGM_" + mgmF1Data.MGMF1ID;
                    if (MGMContext.UpdateMGMF1(mgmF1Data))
                    {
                        if (new VCASService().SendNotification(mgmF1Data.CLCAccount, mgmF1Data.PhoneNumber, mgmF1Data.FullName, id, dateTimeAssign.ToString(PatternEnum.DateTime)))
                        {
                            LogController.LogInfo($"Cann't push notification to {mgmF1Data.CLCAccount} - id: {id}");
                        }    
                        else
                        {
                            LogController.LogInfo($"Sent notification to {mgmF1Data.CLCAccount} - id: {id}");
                            count += 1;
                            rrRate.Count++;
                            MGMContext.UpdateMGMRoundRobin(rrRate);
                        }                     
                    }
                }
            }

            return count;
        }

        private static int AutoAssignToSales(List<LoanApplicationData> loanApplications)
        {
            List<MGMRoundRobinData> rrRates = MGMContext.GetMGMRoundRobins().ToList();
            List<SaleRegionCityData> regions = GeneralContext.GetSaleRegionCities().ToList();
            int count = 0;
            foreach (LoanApplicationData application in loanApplications)
            {
                SaleRegionCityData region = new SaleRegionCityData();
                string currentAddress = FunctionBase.RemoveUnicode(application.CurrentAddress.ToUpper());
                foreach (SaleRegionCityData item in regions)
                {
                    if (currentAddress.Contains(item.City.CityName))
                    {
                        region = item;
                        break;
                    }
                }
                if (region != null)
                {
                    List<MGMRoundRobinData> rrRatesByRegion = MGMContext.GetMGMRoundRobins().Where(p => p.RegionCode == region.RegionCode).ToList();
                    if (rrRatesByRegion.Count != 0)
                    {
                        rrRates = rrRatesByRegion;
                    }
                }
                //check remove clc not confirm noti
                List<MGMRoundRobinData> listRate = new List<MGMRoundRobinData>();
                foreach (MGMRoundRobinData rate in rrRates)
                {
                    if (string.Equals(application.AssignSale, rate.Email))
                    {
                        continue;
                    }
                    listRate.Add(rate);
                }
                rrRates = listRate;
                #region Re-calculate rate
                int j = 0;
                decimal sum = rrRates.Sum(p => p.RoundRobinRate);
                foreach (MGMRoundRobinData rate in rrRates)
                {
                    j++;
                    if (j == rrRates.Count)
                    {
                        rate.RealRoundRobinRate = 100 - rrRates.Sum(p => p.RealRoundRobinRate);
                    }
                    else
                    {
                        rate.RealRoundRobinRate = Math.Round(rate.RoundRobinRate / sum * 100, 0);
                    }
                }
                #endregion
                MGMRoundRobinData rrRate = new MGMRoundRobinData();
                if (rrRates.Sum(p => p.Count) > 0)
                {
                    rrRates.ForEach(p => p.OrderRoundRobinRate = p.RealRoundRobinRate + Math.Round(p.RealRoundRobinRate / (p.Count + 1), 0));
                    rrRates = rrRates.OrderByDescending(p => p.OrderRoundRobinRate).ToList();
                    j = 0;
                    int min = 100;
                    foreach (MGMRoundRobinData rate in rrRates)
                    {
                        j++;
                        decimal r1 = (decimal)(rate.Count + 1) / rrRates.Sum(p => p.Count) * 100;
                        decimal r2 = rate.RealRoundRobinRate + rate.RealRoundRobinRate / (rate.Count + 1);
                        if (r1 < r2)
                        {
                            rrRate = rate;
                            break;
                        }

                        if (min > (int)Math.Abs(r1 - r2))
                        {
                            min = (int)Math.Abs(r1 - r2);
                            rrRate = rate;
                        }
                    }
                }

                if (FunctionBase.IsAllNullOrWhiteSpace(rrRate.Email) == false)
                {
                    DateTime dateTimeAssign = DateTime.Now;
                    string id = "AUTO_" + application.Id;
                    if (new VCASService().SendNotificationAutoAssign(rrRate.Email, application.PhoneNumber,
                        application.FullName, id, dateTimeAssign.ToString(PatternEnum.DateTime)))
                    {
                        LogController.LogInfo($"Cann't push notification auto assign to {rrRate.Email} - id: {id}");
                    }
                    else
                    {
                        bool isAssign = LoanApplicationContext.UpdateAutoAssign(application.Id, ScheduleEnum.Tracking,
                            rrRate.Email, dateTimeAssign);
                        if (isAssign)
                        {
                            LogController.LogInfo($"Sent notification auto assign to {rrRate.Email} - id: {id}");
                            count += 1;
                            rrRate.Count++;
                            MGMContext.UpdateMGMRoundRobin(rrRate);
                        }
                    }
                }
            }
            return count;
        }

        private static string GetSaleToAssign(LoanApplicationData application)
        {
            List<MGMRoundRobinData> rrRates = MGMContext.GetMGMRoundRobins().ToList();
            List<SaleRegionCityData> regions = GeneralContext.GetSaleRegionCities().ToList();
            SaleRegionCityData region = new SaleRegionCityData();
            string currentAddress = string.Empty;
            if (string.IsNullOrEmpty(application.CurrentAddress) == false)
            {
                currentAddress = FunctionBase.RemoveUnicode(application.CurrentAddress.ToUpper());
                foreach (SaleRegionCityData item in regions)
                {
                    if (currentAddress.Contains(item.City.CityName))
                    {
                        region = item;
                        break;
                    }
                }
            }          
            if (region != null)
            {
                List<MGMRoundRobinData> rrRatesByRegion = MGMContext.GetMGMRoundRobins().Where(p => p.RegionCode == region.RegionCode).ToList();
                if (rrRatesByRegion.Count != 0)
                {
                    rrRates = rrRatesByRegion;
                }
            }
            #region Re-calculate rate
            int j = 0;
            decimal sum = rrRates.Sum(p => p.RoundRobinRate);
            foreach (MGMRoundRobinData rate in rrRates)
            {
                j++;
                if (j == rrRates.Count)
                {
                    rate.RealRoundRobinRate = 100 - rrRates.Sum(p => p.RealRoundRobinRate);
                }
                else
                {
                    rate.RealRoundRobinRate = Math.Round(rate.RoundRobinRate / sum * 100, 0);
                }
            }
            #endregion
            MGMRoundRobinData rrRate = null;
            if (rrRates.Sum(p => p.Count) == 0)
            {
                rrRate = rrRates.Aggregate((l, r) => l.RealRoundRobinRate > r.RealRoundRobinRate ? l : r);
            }
            else
            {
                rrRates.ForEach(p => p.OrderRoundRobinRate = p.RealRoundRobinRate + Math.Round(p.RealRoundRobinRate / (p.Count + 1), 0));
                rrRates = rrRates.OrderByDescending(p => p.OrderRoundRobinRate).ToList();
                j = 0;
                int min = 100;
                foreach (MGMRoundRobinData rate in rrRates)
                {
                    j++;
                    decimal r1 = (decimal)(rate.Count + 1) / rrRates.Sum(p => p.Count) * 100;
                    decimal r2 = rate.RealRoundRobinRate + rate.RealRoundRobinRate / (rate.Count + 1);
                    if (r1 < r2)
                    {
                        rrRate = rate;
                        break;
                    }

                    if (min > (int)Math.Abs(r1 - r2))
                    {
                        min = (int)Math.Abs(r1 - r2);
                        rrRate = rate;
                    }
                }
            }
            if (rrRate == null)
            {
                rrRate = rrRates[0];
            }      
            return rrRate.Email;
        }

        private static List<MGMF1ProcessData> GetMGMProcesses(int total)
        {
            List<MGMF1ProcessData> members =
                MGMContext.GetMGMProcesses(MGMStepEnum.Created, total);

            return members;
        }
        #endregion

        #region MGM2.0

        /// <summary>
        ///     Customer share content to become MGM F0
        /// </summary>
        /// <param name="requestID"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="content"></param>
        /// <param name="responseCode"></param>
        /// <param name="responseMessage"></param>
        /// <returns></returns>
        public static bool ShareMGMContent(
            string requestID,
            string phoneNumber,
            out object content,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = null;
            responseMessage = null;
            content = null;      

            MGMF0Data mgmF0 = MGMContext.GetMGMF0ByPhone(phoneNumber);
            if (mgmF0 == null)
            {
                responseCode = ResponseEnum.NotFound;
                responseMessage = "Không có dữ liệu người chia sẻ";
                return false;
            }
            string f1Name = "";
            string f1FullName = "";
            MGMF0Data mgmF0IncludeF1 = MGMContext.GetMGMF0MembersByPhone(phoneNumber, false);
            if(mgmF0IncludeF1.MGMMembers is List<MGMF1Data> listF1 && listF1?.Any() == true)
            {
                MGMF1Data lastF1 = listF1.OrderByDescending(o => o.DateTimeCreate).FirstOrDefault();
                f1FullName = lastF1.FullName;
                f1Name = GetNameFromFullName(f1FullName);
            }
            else
            {
                responseCode = ResponseEnum.NotFound;
                responseMessage = "Không có dữ liệu người được chia sẻ";
                return false;
            }

            string f0Name = FunctionBase.IsNullOrWhiteSpace(mgmF0.FullName) ? "" : GetNameFromFullName(mgmF0.FullName);

            string shareContent = string.Format(
                PluginSetting.Get(PluginSettingEnum.MGMShareContent),
                f1Name,
                mgmF0.FullName,
                mgmF0.PhoneNumber,
                f0Name);

            content = new Dictionary<string, string>
            {
                { PluginFieldEnum.ShareContent, shareContent },
                { PluginFieldEnum.FullName, f1Name }
            };

            mgmF0.ShareContent = shareContent;
            mgmF0.DateTimeModify = FunctionBase.GetDateTimeModify();

            return  MGMContext.UpdateMGMF0(mgmF0);
        }

        /// <summary>
        ///     Get MGM F1 members of MGM F0
        /// </summary>
        /// <param name="requestID"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="isRegisteredCard"></param>
        /// <param name="content"></param>
        /// <param name="responseCode"></param>
        /// <param name="responseMessage"></param>
        /// <returns></returns>
        public static bool GetMGMF0Members(string requestID,
            string phoneNumber,
            bool isRegisteredCard,
            out MGMF0Data content,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = null;
            responseMessage = null;
            content = MGMContext.GetMGMF0MembersByPhone(phoneNumber, isRegisteredCard);
            if (content == null)
            {
                responseCode = ResponseEnum.NotFound;
                responseMessage = "Không có dữ liệu người chia sẻ";
                return false;
            }

            return true;
        }

        /// <summary>
        ///     Get top of MGM F0
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="content"></param>
        /// <param name="responseCode"></param>
        /// <param name="responseMessage"></param>
        /// <param name="topLimit"></param>
        /// <returns></returns>
        public static bool GetTopMGMF0(
            string requestId,
            string phoneNumber,
            out object content,
            out string responseCode,
            out string responseMessage,
            int topLimit = 3)
        {
            responseCode = null;
            responseMessage = null;
            content = null;
            List<MGMF0Data> mgmf0Datas = MGMContext.GetTopMGMF0(topLimit);
            MGMF0Data mgmf0Data = MGMContext.GetMGMF0BonusByPhone(phoneNumber);

            if (mgmf0Data == null)
            {
                mgmf0Data = new MGMF0Data();
                GetCustomerInfo(requestId, phoneNumber, out CustomerAccountData customerAccount);
                if (customerAccount == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    responseMessage = "Không có dữ liệu người chia sẻ";
                    return false;
                }

                mgmf0Data.CIFNumber = customerAccount.CIFNumber;
                mgmf0Data.FullName = customerAccount.FullName;
                mgmf0Data.PhoneNumber = phoneNumber;
                mgmf0Data.DateTimeCreate = FunctionBase.GetDateTimeModify();
                mgmf0Data.DateTimeModify = FunctionBase.GetDateTimeModify();
                MGMContext.InsertMGMF0(mgmf0Data);
            }

            if (mgmf0Datas == null)
            {
                mgmf0Datas = new List<MGMF0Data>();
            }
            List<MGMF1Data> listMGMF1 = MGMContext.GetListMGMF1(phoneNumber);
            MGMData mgmDataTotal = new MGMData();
            if (listMGMF1!=null && listMGMF1.Count > 0)
            {             
                foreach (MGMF1Data item in listMGMF1)
                {
                    string applicationNumber = LoanApplicationContext.GetLoanApplicationNumber(item.PhoneNumber);               
                    if (string.IsNullOrEmpty(applicationNumber) == false)
                    {
                        MGMData mgmData = ODSContext.QueryMGMData(applicationNumber);
                        if (mgmData != null)
                        {
                            mgmDataTotal.AppIn += mgmData.AppIn;
                            mgmDataTotal.Approved += mgmData.Approved;
                            mgmDataTotal.PSDN += mgmData.PSDN;
                        }
                    }
                }
            }       
            content = new {MGMF0 = mgmf0Data, TopMGM = mgmf0Datas, MGMData = mgmDataTotal };
            return true;
        }

        public static bool GetCustomerInfo(
            string requestID,
            string phoneNumber,
            out CustomerAccountData customerAccount)
        {
            customerAccount = null;

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.PhoneNumber, phoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerQuery;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                customerAccount = FunctionBase.Deserialize<CustomerAccountData>(responseInfo.Data);
            }

            return result;
        }

        public static bool MemberIntroduce(
            string requestId,
            MGMF0IntroducedUserData requestContent,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = null;
            responseMessage = null;

            if(ValidateIntroduceUser(requestContent,out responseMessage) == false)
            {
                responseCode = ResponseEnum.BadRequest;
                return false;
            }

            MGMF0Data mgmf0Data = MGMContext.GetMGMF0ByPhone(requestContent.MGMCode);
            if (mgmf0Data == null)
            {
                mgmf0Data = new MGMF0Data();
                GetCustomerInfo(requestId, requestContent.MGMCode, out CustomerAccountData customerAccount);
                if (customerAccount == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    responseMessage = "Không có dữ liệu người chia sẻ";
                    return false;
                }

                mgmf0Data.CIFNumber = customerAccount.CIFNumber;
                mgmf0Data.FullName = customerAccount.FullName;
                mgmf0Data.PhoneNumber = requestContent.MGMCode;
                mgmf0Data.DateTimeCreate = FunctionBase.GetDateTimeModify();
                mgmf0Data.DateTimeModify = FunctionBase.GetDateTimeModify();
                MGMContext.InsertMGMF0(mgmf0Data);
            }

            long dateTime = FunctionBase.GetDateTimeModify();
            MGMF1Data user = new MGMF1Data
            {
                MGMF0ID = mgmf0Data.MGMF0ID,
                MGMCode = requestContent.MGMCode,
                FullName = requestContent.FullName,
                Address = requestContent.Address ?? "",
                Organization = requestContent.Organization,
                PhoneNumber = requestContent.PhoneNumber,
                IdentityNumber = "",
                ApprovedLimit = 0,
                Step = MGMStepEnum.Created,
                CLCAccount = "",
                DateTimeCreate = dateTime,
                DateTimeModify = dateTime
            };

            bool isSuccess = MGMContext.InsertMGMF1(user);

            if (isSuccess == false)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "Tín hiệu đường truyền không ổn định vui lòng thử lại.";
                return false;
            }

            responseMessage = "Đã ghi nhận thành công thông tin người được giới thiệu";
            return true;
        }
        #endregion

        public static bool GetMGMF0Sale(
            string phoneNumber,
            out string mgmF0Sale,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = null;
            responseMessage = null;
            mgmF0Sale = string.Empty;
            MGMF1Data mgmF1Data = MGMContext.GetMGMF1(phoneNumber);
            if (mgmF1Data != null && string.IsNullOrEmpty(mgmF1Data.CLCAccount)==false)
            {
                mgmF0Sale = mgmF1Data.CLCAccount;
            }
            
            if (string.IsNullOrEmpty(mgmF0Sale))
            {
                responseCode = ResponseEnum.NotFound;
                responseMessage = "Không tìm thấy sale";
                return false;
            }
            return true;
        }

        public static bool IsActiveAccount (string account)
        {
            bool result = false;
            UserAccountData userAccount = LoanApplicationContext.GetAccountByUserName(account);
            if (userAccount != null && userAccount.AccountStatus == 0)
            {
                result = true;
            }
            return result;
        }

        #region validate
        static bool ValidateIntroduceUser(MGMF0IntroducedUserData data , out string message)
        {
            message = "";

            if (FunctionBase.IsNullOrWhiteSpace(data.MGMCode))
            {
                message = "Mã giới thiệu không được để trống.";
                return false;
            }
            if (FunctionBase.IsNullOrWhiteSpace(data.FullName))
            {
                message = "Tên người được giới thiệu không được để trống.";
                return false;
            }
            if (FunctionBase.IsInvalidPhoneNumber(data.PhoneNumber))
            {
                message = "Số điện thoại người được giới thiệu không hợp lệ.";
                return false;
            }
            if (FunctionBase.IsNullOrWhiteSpace(data.Organization))
            {
                message = "Tỉnh/Thành phố không được để trống.";
                return false;
            }

            MGMF1Data existF1 = MGMContext.GetMGMF1(data.PhoneNumber);
            if (existF1 != null)
            {
                message = $"Khách hàng đã được giới thiệu.";
                return false;
            }

            return true;
        }
        #endregion

        static string GetNameFromFullName(string fullName)
        {
            string[] separateFullName = fullName.Split(' ');
            string[] reverseFullName = separateFullName.Reverse().ToArray();
            string name = reverseFullName[0];
            string uppperName = char.ToUpper(name[0]) + name.Substring(1);
            return uppperName;
        }
    }
}