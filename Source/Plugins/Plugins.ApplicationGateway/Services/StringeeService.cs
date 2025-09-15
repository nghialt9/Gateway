using System;
using System.Collections.Generic;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceStack;
using ServiceStack.Text;

namespace Plugins.ApplicationGateway.Services
{
    public class StringeeService : MasterService
    {
        private static readonly string TicketUrl = PluginSetting.Get(PluginSettingEnum.StringeeTicketBaseURL);
        private static readonly string CustomUrl = PluginSetting.Get(PluginSettingEnum.StringeeCustomBaseURL);
        private static readonly string AgentUrl = PluginSetting.Get(PluginSettingEnum.StringeeAgentBaseURL);
        private static readonly string AccessToken = PluginSetting.Get(PluginSettingEnum.StringeeToken);

        private static readonly string TicketAssigneeGroup = PluginSetting.Get(PluginSettingEnum.StringeeTicketAssigneeGroup);
        private static readonly string TicketContact = PluginSetting.Get(PluginSettingEnum.StringeeTicketContact);
        private static readonly int TicketType = PluginSetting.Get<int>(PluginSettingEnum.StringeeTicketType);
        private static readonly int TicketPriority = PluginSetting.Get<int>(PluginSettingEnum.StringeeTicketPriority);
        private static readonly int TicketReason = PluginSetting.Get<int>(PluginSettingEnum.StringeeTicketReason);

        public StringeeService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
            Headers.Add("X-STRINGEE-AUTH", AccessToken);
        }

        private List<StringeeFieldData> GeneratorCustomField(VideoTicketData ticketData)
        {
            List<StringeeFieldData> fieldValues = new List<StringeeFieldData>();

            fieldValues.Add(new StringeeFieldData(StringeeFieldEnum.SubmitLoanApp, ticketData.ApplicationNumber));
            //fieldValues.Add(new StringeeFieldData(StringeeFieldEnum.CustomerIDCard, ticketData.IdentityNumber));
            //fieldValues.Add(new StringeeFieldData(StringeeFieldEnum.CustomerPhoneNumber, ticketData.PhoneNumber));
            fieldValues.Add(new StringeeFieldData(StringeeFieldEnum.CustomerUserName, ticketData.UserName));

            return fieldValues;
        }

        public StringeeResponseData CreateTicket(string ticketSubject, VideoTicketData ticketData)
        {
            int status = VideoTicketStateEnum.GetStringeeStatus(ticketData.TicketStatus);
            if (status == -1)
            {
                status = 0;
            }

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("create_reason", TicketReason);
            data.Add("subject", ticketSubject);
            data.Add("assignee", ticketData.AgentID);
            data.Add("assigneeGroup", TicketAssigneeGroup);
            data.Add("status", status);
            data.Add("contact", TicketContact);
            data.Add("type", TicketType);
            data.Add("priority", TicketPriority);
            data.Add("customfields", GeneratorCustomField(ticketData));

            string content = FunctionBase.Serialize(data);
            string result = Post(TicketUrl, content);

            return string.IsNullOrWhiteSpace(result)
                ? new StringeeResponseData()
                : FunctionBase.Deserialize<StringeeResponseData>(result);
        }

        public bool PushNotify(string ticketID, string userID)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("ticket_id", ticketID);
            data.Add("user_id", userID);

            string content = FunctionBase.Serialize(data);
            string result = Post(CustomUrl + "/callout", content);
            if (string.IsNullOrWhiteSpace(result))
            {
                return false;
            }

            StringeeResponseData response = FunctionBase.Deserialize<StringeeResponseData>(result);
            return response != null && 
                   response.IsSuccess();
        }

        /// <summary>
        ///     For change Status from NEW >>> PROCESS || ORTHER >>> CLOSED
        /// </summary>
        public StringeeResponseData UpdateTicket(VideoTicketData ticketData, int newStatus)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("status", newStatus);

            string content = FunctionBase.Serialize(data);
            string response = Put(TicketUrl + "/" + ticketData.TicketUniqueID, content);

            return string.IsNullOrWhiteSpace(response) 
                ? new StringeeResponseData() 
                : FunctionBase.Deserialize<StringeeResponseData>(response);
        }

        public StringeeTicketResponseData GetTicket(string subject)
        {
            string url = $"{TicketUrl}?id={subject}";
            string response = Get(url);

            if (string.IsNullOrWhiteSpace(response))
            {
                return null;
            }

            try
            {
                Dictionary<string, string> resData = FunctionBase.Deserialize<Dictionary<string, string>>(response);
                if (resData != null && string.IsNullOrWhiteSpace(resData["data"]) == false)
                {
                    JsonObject resJsonObject = JsonObject.Parse(response);
                    if (resJsonObject != null && resJsonObject.ContainsKey("data"))
                    {
                        JsonObject data = resJsonObject.Object("data");
                        JsonArrayObjects tickets = data.ArrayObjects("rows");
                        if (tickets != null && tickets.Count > 0)
                        {
                            return FunctionBase.
                                Deserialize<StringeeTicketResponseData>(FunctionBase.Serialize(tickets[0]));
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);

                StringeeTicketResponseData errorResponse = new StringeeTicketResponseData();
                errorResponse.TicketStatus = -99;
                errorResponse.Subject = "-99";

                return errorResponse;
            }

            return null;
        }

        /// <summary>
        ///     For update Customer Report: Agree/Disagree || Validate expire/validate failed
        /// </summary>
        public StringeeResponseData UpdateTicketCustomField(string ticketUniqueID, string validateFailCode, string customerExpCode)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            if (string.IsNullOrWhiteSpace(validateFailCode) == false)
            {
                data.Add(StringeeFieldEnum.CustomValidateName, validateFailCode);
            }

            if (string.IsNullOrWhiteSpace(customerExpCode) == false)
            {
                data.Add(StringeeFieldEnum.CustomExperienceName, customerExpCode);
            }

            if (data.Count > 0)
            {
                data.Add(StringeeFieldEnum.CustomUpdateFlag, true);
            }

            string content = FunctionBase.Serialize(data);
            string response = Put(TicketUrl + "/" + ticketUniqueID, content);
            return string.IsNullOrWhiteSpace(response) 
                ? new StringeeResponseData() 
                : FunctionBase.Deserialize<StringeeResponseData>(response);
        }
    }
}