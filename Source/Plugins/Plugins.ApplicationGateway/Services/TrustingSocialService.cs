using System;
using System.Collections.Generic;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class TrustingSocialService : MasterService
    {
        private static string Username => PluginSetting.Get(PluginSettingEnum.TSServiceUsername);
        private static string Password => PluginSetting.Get(PluginSettingEnum.TSServicePassword);
        private static string LoginURL => PluginSetting.Get(PluginSettingEnum.TSServiceLoginURL);
        private static string UpdateURL => PluginSetting.Get(PluginSettingEnum.TSServiceUpdateURL);

        private static readonly object Locker = new object();
        private static TrustingSocialLoginData Session;

        private static bool IsInvalidSession
        {
            get
            {
                lock (Locker)
                {
                    if (Session == null ||
                        Session.ExpireDateTime <= DateTime.Now)
                    {
                        bool result = new TrustingSocialService(FunctionBase.GetGUID()).Login();
                        if (result == false)
                        {
                            LogController.LogError("TrustingSocial: Login Failure.");
                        }
                    }
                }

                return Session != null && 
                       Session.ExpireDateTime > DateTime.Now;
            }
        }

        public TrustingSocialService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
            Headers.Add("X-REQUEST-ID", requestID);
        }

        private bool Login()
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("user_name", Username);
            data.Add("password", Password);

            string content = FunctionBase.Serialize(data);
            string response = Post(LoginURL, content);
            if (string.IsNullOrWhiteSpace(response))
            {
                return false;
            }

            Session = FunctionBase.Deserialize<TrustingSocialLoginData>(response);
            return Session != null;
        }

        public bool SyncApplication(string applicationGUID, string stageName, string note)
        {
            if (IsInvalidSession)
            {
                LogController.LogTrace(RequestID, "TrustingSocial: Token is not defined, need to login again.");
                return false;
            }

            Headers.Add(FieldEnum.Authorization, $"Bearer {Session.Data.AccessToken}");

            string stage;
            switch (stageName)
            {
                case F1StageEnum.Complete:
                case F1StageEnum.Approve:
                    stage = "underwriting.approved";
                    break;

                case F1StageEnum.Cancel:
                case F1StageEnum.Reject:
                    stage = "underwriting.rejected";
                    break;

                // F1StageEnum.SendBack:
                default:
                    stage = "document";
                    break;
            }

            // Reduce length of Note
            note = FunctionBase.Truncate(note + string.Empty, 500);

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("lender_application_id", applicationGUID);
            data.Add("state", stage);
            data.Add("note", note);

            string content = FunctionBase.Serialize(data);
            string response = Post(UpdateURL, content);
            return string.IsNullOrWhiteSpace(response) == false;
        }
    }
}