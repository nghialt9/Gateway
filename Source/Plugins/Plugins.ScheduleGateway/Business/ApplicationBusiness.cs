using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using Plugins.ScheduleGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ScheduleGateway.Business
{
    public static class ApplicationBusiness
    {
        private static readonly bool IsEnableSync;
        private static readonly bool IsEnableNotify;
        //private static readonly bool IsEnableAdjust;
        private static readonly string CASApproveMessage;
        private static readonly string CASRejectMessage;

        static ApplicationBusiness()
        {
            IsEnableSync = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableSync);
            IsEnableNotify = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableNotify);
            //IsEnableAdjust = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableAdjust);
            CASApproveMessage = PluginSetting.Get(PluginSettingEnum.CASApproveMessage);
            CASRejectMessage = PluginSetting.Get(PluginSettingEnum.CASRejectMessage);
        }


        public static List<F1ApplicationStepData> GetLastUpdate(DateTime dateFrom, DateTime dateTo)
        {
            return F1ApplicationContext.GetLastUpdate(dateFrom, dateTo);
        }

        public static List<F1ApplicationData> GetSyncData(List<long> applications)
        {
            return F1ApplicationContext.GetSyncData(applications);
        }

        public static List<F1CommentData> GetComments(string applicationNumber)
        {
            return F1ApplicationContext.GetComments(applicationNumber);
        }

        public static string GetComment(string applicationNumber)
        {
            StringBuilder sb = new StringBuilder();
            F1DecisionData decision = GetDecisionData(applicationNumber, F1StageEnum.SendBack);
            List<F1CommentData> comments = GetComments(applicationNumber);

            if (decision != null)
            {
                sb.AppendLine(decision.Description);
            }

            foreach (F1CommentData comment in comments)
            {
                string datetimeCreate = comment.DateTimeCreate.ToString(PatternEnum.DateTimeDisplay);
                string text = FunctionBase.DecodeHtml(comment.Text + string.Empty)
                    .Replace("<p>", string.Empty)
                    .Replace("</p>", string.Empty)
                    .Replace("\n", ", ")
                    .Replace("  ", " ")
                    .Trim();

                sb.AppendLine($"{datetimeCreate} {text}");
            }

            return sb.ToString();
        }

        public static F1DecisionData GetDecisionData(string applicationNumber, string stageName)
        {
            switch (stageName)
            {
                case F1StageEnum.Cancel:
                    return F1ApplicationContext.GetCancelData(applicationNumber);

                case F1StageEnum.Reject:
                    return F1ApplicationContext.GetRejectData(applicationNumber);

                case F1StageEnum.SendBack:
                    return F1ApplicationContext.GetSendBackData(applicationNumber);

                default:
                    return null;
            }
        }

        public static bool SyncData(List<F1ApplicationData> listApplications)
        {
            bool result = LoanApplicationContext.SyncData(
                listApplications, 
                out HashSet<string> listNotifyApplications,
                out List<LoanApplicationData> listApprovedLoan,
                out HashSet<string> listNotifyApproves,
                out HashSet<string> listNotifyRejects,
                out OnlineData onlineData);

            if (listNotifyApplications.Count > 0)
            {
                SendNotification(listNotifyApplications);
            }

            if (listNotifyApproves.Count > 0)
            {
                SendNotification(listNotifyApproves, true);
            }

            if (listNotifyRejects.Count > 0)
            {
                SendNotification(listNotifyRejects, false);
            }

            if (listApprovedLoan.Any())
            {
                MGM2Business.SyncApprovedF1(listApprovedLoan);
            }

            if (onlineData.ListApproved.Count > 0 || onlineData.ListSenback.Count > 0 || onlineData.ListRejectCancel.Count > 0)
            {
                SyncOnlineChannel(onlineData);
            }

            return result;
        }

        public static bool CleanData(DateTime expireDateTime)
        {
            return LoanApplicationContext.CleanData(expireDateTime, StateEnum.Pending, StateEnum.Deleted);
        }

        public static bool CleanRejectedData(DateTime expireDateTime)
        {
            return LoanApplicationContext.CleanData(expireDateTime, StateEnum.Rejected, StateEnum.Deleted);
        }

        public static bool UnlockData(DateTime expireDateTime)
        {
            return LoanApplicationContext.UnlockData(expireDateTime, StateEnum.Sending);
        }

        public static bool SyncOnlineChannel(OnlineData onlineData)
        {
            if (IsEnableSync == false)
            {
                return false;
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = "ApplicationSync";
            requestInfo.Data = FunctionBase.Serialize(onlineData);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool SendNotification(HashSet<string> applications)
        {
            if (IsEnableNotify == false)
            {
                return false;
            }

            return new VCASService().SendNotification(applications);
        }

        public static bool SyncApplicationStatus(string applicationNumber)
        {
            try
            {
                F1ApplicationStepData f1ApplicationStepData = F1ApplicationContext.GetLastUpdateByApplicationNumber(applicationNumber);
                if (f1ApplicationStepData == null)
                {
                    return false;
                }

                List<long> listApplications = new List<long>();
                listApplications.Add(f1ApplicationStepData.ID);

                List<F1ApplicationData> result = ApplicationBusiness.GetSyncData(listApplications);

                if (result.Count == 0)
                {
                    return false;
                }

                if (result.Count > 0)
                {
                    ApplicationBusiness.SyncData(result);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
            }
            return true;
        }

        public static bool SendNotification(HashSet<string> listPhoneNumber, bool isApprove = true)
        {
            string title = "VietCredit xin thông báo";
            string content = isApprove ? CASApproveMessage : CASRejectMessage;

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload.Add("NotificationID", 0);
            payload.Add("NotificationType", "AppNotification");

            Dictionary<string, object> body = new Dictionary<string, object>();
            body.Add("PhoneNumber", string.Join(",", listPhoneNumber));
            body.Add("ReceiverId", string.Join(",", listPhoneNumber));
            body.Add("Title", title);
            body.Add("Content", content);
            body.Add("ShortDescription", content);
            body.Add("ShortMessage", content.Length > 50 ? content.Substring(0, 50) + " ..." : content);
            body.Add("Type", "1");
            body.Add("ProductType", "1");

            return NotificationBusiness.SendNotification(FunctionBase.GetGUID(), body, true);
        }
    }
}