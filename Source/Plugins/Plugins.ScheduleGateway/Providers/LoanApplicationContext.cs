using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.ScheduleGateway.Business;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ScheduleGateway.Providers
{
    public class LoanApplicationContext : DataContext
    {
        private static readonly bool IsEnableAdjust;
        private static readonly string Environment = ApplicationSetting.Get<string>(ServiceGateway.Model.Enum.SettingEnum.Environment);


        static LoanApplicationContext()
        {
            Database.SetInitializer<LoanApplicationContext>(null);
            IsEnableAdjust = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableAdjust);
        }

        private LoanApplicationContext() : base(ConnectionEnum.VCAS)
        {
            this.Database.CommandTimeout = 300;
        }

        public DbSet<LoanApplicationData> Applications { get; set; }

        public static bool SyncData(
            List<F1ApplicationData> listF1Applications,
            out HashSet<string> listNotifyApplications,
            out List<LoanApplicationData> listApprovedLoan,
            out HashSet<string> listNotifyApproves,
            out HashSet<string> listNotifyRejects,
            out OnlineData onlineData
            )
        {
            listNotifyApplications = new HashSet<string>();
            listNotifyApproves = new HashSet<string>();
            listNotifyRejects = new HashSet<string>();
            listApprovedLoan = new List<LoanApplicationData>();
            onlineData = new OnlineData();

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                List<Guid> listAppGuid = listF1Applications
                    .Where(item => string.IsNullOrWhiteSpace(item.ApplicationGUID) == false)
                    .Select(item => Guid.Parse(item.ApplicationGUID))
                    .ToList();

                // Query list applications in vCAS
                List<LoanApplicationData> listApplications = context.Applications
                    .Where(item => listAppGuid.Contains(item.Id))
                    .Take(listF1Applications.Count)
                    .ToList();

                //Init TINCARD Only For SIT Environment
                List<string> identityTincardDatas = new List<string>
                    {
                        "089099015703","054198001449","086198006458","051200004909","084198003425","042099012052","054099006573","062200006443",
                        "067196002932","049196003880","079098023689","075189004381","096199006810","080098003513","062198000026","075201005121",
                        "054197000814","052182013245","075098001371","079193008024","092200002236","077099002659","060099003420","051200004909",
                        "040097013208","054099006573","084200010778"
                    };
                

                if (listApplications.Count == 0)
                {
                    return false;
                }

                foreach (LoanApplicationData application in listApplications)
                {
                    F1ApplicationData applicationF1 = listF1Applications
                        .FirstOrDefault(item => item.ApplicationGUID.ToLower() == application.Id.ToString().ToLower());

                    if (applicationF1 == null)
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(application.SubmittedApplicationNumber) == false &&
                        applicationF1.ApplicationNumber != application.SubmittedApplicationNumber)
                    {
                        continue;
                    }

                    F1DecisionData decision = null;
                    int status = StateEnum.GetStatus(applicationF1.StageName, applicationF1.SubStageName);
                    switch (applicationF1.StageName)
                    {
                        case F1StageEnum.Complete:
                        case F1StageEnum.Approve:
                            application.ApprovedLimit = applicationF1.ApproveLimit;
                            if (SourceEnum.Vapp == application.Source)
                            {
                                listApprovedLoan.Add(application);
                            }

                            if (IsEnableAdjust)
                            {
                                AdvertisingData advertisingData = UserAccountContext.GetAdvertising(applicationF1.Username);
                                if (advertisingData != null)
                                {
                                    string response = new AdjustService().SendApplication(advertisingData.Username, advertisingData.AdjustADID, advertisingData.GoogleADID, advertisingData.AppleADID, advertisingData.AppleADIDBackup);
                                    if (response.Contains("OK"))
                                    {
                                        LogController.LogInfo(applicationF1.Username + "-" + advertisingData.AdjustADID + ": OK");
                                    }
                                    else
                                    {
                                        LogController.LogInfo(applicationF1.Username + "-" + advertisingData.AdjustADID + ": Error");
                                    }
                                }
                            }
                            break;

                        case F1StageEnum.Cancel:
                        case F1StageEnum.Reject:
                            decision = ApplicationBusiness.GetDecisionData(
                                applicationF1.ApplicationNumber,
                                applicationF1.StageName);
                            break;

                        case F1StageEnum.SendBack:
                            if (application.Status == StateEnum.WaitCensorship)
                            {
                                continue;
                            }

                            application.Note = ApplicationBusiness.GetComment(applicationF1.ApplicationNumber);

                            if (string.IsNullOrWhiteSpace(application.CustomerId) == false &&
                                int.TryParse(application.CustomerId, out _))
                            {
                                application.IsCustomerFinish = false;
                                application.CustomerStep = 6;
                            }
                            break;
                    }


                    // Reject|Cancel
                    if (decision == null)
                    {
                        application.DecisionCode = string.Empty;
                    }
                    else
                    {
                        application.DecisionCode = decision.DecisionCode;
                        application.Note = applicationF1.StageName == F1StageEnum.Reject
                            ? "Từ chối do chưa thỏa điều kiện"
                            : decision.Description;
                    }

                    application.PreviousStatus = application.Status;
                    application.Status = status;
                    application.LastSyncDateTime = FunctionBase.GetDateTimeModify();
                    application.LastUpdateStageTime = applicationF1.StageUpdateLocalTime;

                    // Fix issue timeout
                    application.SubmittedApplicationNumber = applicationF1.ApplicationNumber;
                    application.CustomerNumber = applicationF1.CustomerNumber;
                    application.CreditRequestInfo_InterestRate = applicationF1.InterestRate;

                    // Collect list notifications
                    if (application.Status != application.PreviousStatus
                        && FunctionBase.IsInArray(application.Status,
                            StateEnum.SendBack,
                            StateEnum.Approved,
                            StateEnum.Rejected,
                            StateEnum.Cancel))
                    {
                        if (application.Source == SourceEnum.Vapp)
                        {
                            listNotifyApplications.Add(application.SubmittedApplicationNumber);

                            if (FunctionBase.IsInArray(application.Status, StateEnum.Rejected, StateEnum.Cancel))
                            {
                                listNotifyRejects.Add(application.PersonalInfo_PhoneNumber);
                            }

                            if (FunctionBase.IsInArray(application.Status, StateEnum.Approved))
                            {
                                listApprovedLoan.Add(application);
                                listNotifyApproves.Add(application.PersonalInfo_PhoneNumber);
                            }
                        }
                        else
                        {
                            if (FunctionBase.IsInArray(application.Status, StateEnum.Approved))
                            {
                                if ((Environment == "SIT" && identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber))
                                                    || (Environment == "UAT" && !identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber)))
                                {
                                    onlineData.ListApproved.Add(application);
                                }
                            }
                                
                            if (FunctionBase.IsInArray(application.Status, StateEnum.Rejected, StateEnum.Cancel))
                            {
                                if ((Environment == "SIT" && identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber))
                                                    || (Environment == "UAT" && !identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber)))
                                {
                                    onlineData.ListRejectCancel.Add(application);
                                }
                            }

                            if (FunctionBase.IsInArray(application.Status, StateEnum.SendBack) && FunctionBase.IsNullOrWhiteSpace(application.Note) == false)
                            {
                                if ((Environment == "SIT" && identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber))
                                                    || (Environment == "UAT" && !identityTincardDatas.Contains(application.PersonalInfo_IdentityCardNumber)))
                                {
                                    onlineData.ListSenback.Add(application);
                                }
                            }
							
							if (FunctionBase.IsInArray(application.Status, StateEnum.SendBack) && FunctionBase.IsNullOrWhiteSpace(application.Note))
                            {
                                application.Status = application.PreviousStatus.Value;
                            }
                        }
                    }
                }

                context.SaveChanges();
            }

            listApprovedLoan.RemoveAll(r => string.IsNullOrEmpty(r.PersonalInfo_PhoneNumber));

            return true;
        }


        private const string ScriptCleanData = @"
            Update LoanApplication
            Set
                Status = @NewState,
                Note = 'SYSTEM AUTO DELETE',
                ModifiedAt = GetDate()
            Where
                CreatedAt <= @DateExpire
            And Status = @CurrentState
        ";

        private const string ScriptCleanRejectedData = @"
            Update LoanApplication
            Set
                Status = @NewState,
                Note = 'SYSTEM AUTO DELETE (REJECTED)',
                ModifiedAt = GetDate()
            Where
                LastUpdateStageTime <= @DateExpire
            And Status = @CurrentState
        ";

        public static bool CleanData(DateTime expireDateTime, int currentState, int newState)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("DateExpire", expireDateTime));
            parameters.Add(new SqlParameter("CurrentState", currentState));
            parameters.Add(new SqlParameter("NewState", newState));

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                if (currentState == StateEnum.Pending)
                {
                    context.Database.ExecuteSqlCommand(ScriptCleanData, parameters.ToArray());
                }
                else if (currentState == StateEnum.Rejected)
                {
                    context.Database.ExecuteSqlCommand(ScriptCleanRejectedData, parameters.ToArray());
                }
            }

            return true;
        }


        private const string ScriptUnlockData = @"
            Update LoanApplication
            Set
                Status = Case
                            When CustomerID Is Not Null And
                                 CustomerID > 0
                            Then 10 -- Wait for DSM Review

                            When SubmittedApplicationNumber = '' Or
                                 SubmittedApplicationNumber Is Null 
                            Then 0 -- Pending

                            Else 4 -- SendBack
                         End,      
                ModifiedAt = GetDate()
            Where
                LastSubmittedTime <= @DateExpire
            And Status = @CurrentState
        ";

        public static bool UnlockData(DateTime expireDateTime, int currentState)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("DateExpire", expireDateTime));
            parameters.Add(new SqlParameter("CurrentState", currentState));

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                context.Database.ExecuteSqlCommand(ScriptUnlockData, parameters.ToArray());
            }

            return true;
        }
    }
}