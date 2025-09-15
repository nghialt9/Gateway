using System;
using System.Collections.Generic;
using System.Security.Claims;

using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

using ServiceStack.Text;

namespace Plugins.ApplicationGateway.Business
{
    public static class VideoTicketBusiness
    {
        private static readonly string StringeeAPIKey = PluginSetting.Get(PluginSettingEnum.StringeeAPIKey);
        private static readonly string StringeeAPISecret = PluginSetting.Get(PluginSettingEnum.StringeeAPISecret); //"b0hHYUZrN3h5TVljSHdyMW9ndm1KV3pkc1JmWVM4M2w=";
        private static readonly int TokenExpire = PluginSetting.Get<int>(PluginSettingEnum.StringeeTokenExpire);   //60;

        public const string TicketPrefix = "video_";
        private static readonly int TicketRenewTime = PluginSetting.Get<int>(PluginSettingEnum.VideoTicketRenewTime);
        private static readonly int TicketExpireTime = PluginSetting.Get<int>(PluginSettingEnum.VideoTicketExpireTime);

        private static readonly int MaxFailPhoneCount = PluginSetting.Get<int>(PluginSettingEnum.VideoMaxFailPhoneCount);
        private static readonly int MaxFailCodeCount = PluginSetting.Get<int>(PluginSettingEnum.VideoMaxFailCodeCount);

        // SMS
        private static readonly string SMSTemplate = PluginSetting.Get(PluginSettingEnum.VideoSMSTemplate);
        private static readonly string VideoLink = PluginSetting.Get(PluginSettingEnum.VideoLink);

        private static readonly List<string> TicketValidStatuses = new List<string>
        {
            VideoTicketStateEnum.New,
            VideoTicketStateEnum.Processing,
            VideoTicketStateEnum.TimeOut
        };

        static VideoTicketBusiness()
        {
        }

        #region TICKETS
        public static VideoTicketData GetTicket(string ticketUniqueID)
        {
            return VideoTicketContext.GetTicket(ticketUniqueID);
        }

        public static VideoTicketData GetTicket(string phoneNumber, string code)
        {
            return VideoTicketContext.GetTicket(phoneNumber, code);
        }

        public static bool CreateTicket(VideoTicketData ticket, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;

            // Check create time
            long nextCreateTime = long.Parse(DateTime.Now.AddMinutes(TicketRenewTime * -1).ToString(PatternEnum.DateTime));
            bool isAllowCreate = VideoTicketContext.IsAllowCreateTicket(ticket.ApplicationNumber, nextCreateTime);

            if (isAllowCreate == false)
            {
                description = "Can not create Ticket. The last ticket is not expire.";
                return false;
            }

            string time = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string ticketSubject = $"[{ticket.ApplicationNumber}]_{time}";
            StringeeResponseData response = new StringeeService(ticket.RequestID).CreateTicket(ticketSubject, ticket);

            if (response != null &&
                response.Reason == "0" &&
                response.Mess.ToLower() == "success")
            {
                ticket.TicketUniqueID = response.Id;
                return InsertTicket(ticket) &&
                       SendMessageToCustomer(ticket);
            }

            responseCode = ResponseEnum.ServiceError;
            description = FunctionBase.GetCoalesceString(response?.Message, response?.Mess);
            return false;
        }

        private static void CloseTickets(string applicationNumber)
        {
            if (string.IsNullOrWhiteSpace(applicationNumber))
            {
                return;
            }

            VideoTicketContext.CloseTickets(applicationNumber);
        }

        private static bool InsertTicket(VideoTicketData ticketData)
        {
            CloseTickets(ticketData.ApplicationNumber);

            // ADD TICKET: expired time/ createTime
            ticketData.DateTimeCreate = FunctionBase.GetDateTimeModify();
            ticketData.DateTimeExpire =
                long.Parse(DateTime.Now.AddMinutes(TicketExpireTime).ToString(PatternEnum.DateTime));

            // Generator customer token + username
            ticketData.UserToken = GenerateUserToken(ticketData.UserName);

            //Gen Code/ link
            ticketData.Code = FunctionBase.GetRandomNumber(6);
            ticketData.Link = $"{VideoLink}{ticketData.TicketUniqueID}";

            return VideoTicketContext.InsertTicket(ticketData);
        }

        public static bool IsInvalidTicket(
            string requestID,
            string ticketUniqueID,
            out string errorType,
            out string errorMessage)
        {
            VideoTicketData ticket = GetTicket(ticketUniqueID);
            return IsInvalidTicket(requestID, ticket, out errorType, out errorMessage);
        }

        private static bool IsInvalidTicket(
            string requestID,
            VideoTicketData ticket,
            out string errorType,
            out string errorMessage)
        {
            errorMessage = string.Empty;
            errorType = string.Empty;

            if (ticket == null)
            {
                errorType = ResponseEnum.NotFound;
                errorMessage = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                return true;
            }

            if (ticket.TicketStatus == VideoTicketStateEnum.Success ||
                TicketValidStatuses.Contains(ticket.TicketStatus) == false)
            {
                if (ticket.TicketStatus == VideoTicketStateEnum.Expired)
                {
                    errorType = VideoTicketValidateEnum.TicketInvalid;
                    errorMessage = VideoTicketValidateEnum.TicketInvalidMessage;
                }
                else
                {
                    errorType = VideoTicketValidateEnum.CustomerReject;
                    errorMessage = VideoTicketValidateEnum.CustomerRejectMessage;
                }
                return true;
            }

            // CHECK EXPIRE TIME
            long currentTime = FunctionBase.GetDateTimeModify();
            if (ticket.DateTimeExpire <= currentTime)
            {
                ticket.TicketStatus = VideoTicketStateEnum.Expired;
                TaskData taskUpdateTicketStatus = new TaskData(
                    requestID,
                    "Update Ticket Status", () =>
                    {
                        UpdateTicketStatus(ticket);
                        UpdateStringeeTicketStatus(requestID, ticket);
                    }
                );
                TaskController.Enqueue(taskUpdateTicketStatus);

                errorType = VideoTicketValidateEnum.TicketInvalid;
                errorMessage = VideoTicketValidateEnum.TicketInvalidMessage;
                return true;
            }

            return false;
        }

        private static void UpdateStringeeTicketStatus(string requestID, VideoTicketData ticket)
        {
            string validateStatusCode = ticket.TicketStatus == VideoTicketStateEnum.VerificationFailed
                ? StringeeFieldEnum.CustomValidateValueFailed
                : StringeeFieldEnum.CustomValidateValueExpired;

            new StringeeService(requestID).UpdateTicketCustomField(
                ticket.TicketUniqueID,
                validateStatusCode,
                string.Empty);
        }

        public static void UpdateStringeeTicketFeedback(
            string requestID,
            string ticketUniqueID,
            bool isFeedBack)
        {
            string customerFeedBackCode = isFeedBack
                ? StringeeFieldEnum.CustomExperienceValueAgree
                : StringeeFieldEnum.CustomExperienceValueDisagree;

            new StringeeService(requestID).UpdateTicketCustomField(
                ticketUniqueID,
                string.Empty,
                customerFeedBackCode);
        }

        private static bool UpdateTicketStatus(VideoTicketData ticket)
        {
            return VideoTicketContext.UpdateTicketStatus(ticket);
        }

        private static bool UpdateTicketCallStatus(VideoTicketUpdateRequestData ticket)
        {
            return VideoTicketContext.UpdateTicketCallStatus(ticket);
        }

        private static bool IsInvalidTicket(
            string requestID,
            VideoTicketValidateRequestData request,
            VideoTicketData ticket,
            out string errorType,
            out string errorMessage)
        {
            bool isInvalid = IsInvalidTicket(requestID, ticket, out errorType, out errorMessage);
            if (isInvalid)
            {
                return true;
            }

            // VALIDATE STRINGEE TICKET
            StringeeTicketResponseData response = new StringeeService(requestID).GetTicket(ticket.TicketUniqueID);
            if (response != null)
            {
                string ticketStatus = VideoTicketStateEnum.GetStatus(response.TicketStatus, "");
                if (TicketValidStatuses.Contains(ticketStatus) == false)
                {
                    ticket.TicketStatus = VideoTicketStateEnum.VerificationFailed;
                    TaskData taskUpdateTicketStatus = new TaskData(
                        requestID,
                        "Update Ticket Status", () =>
                        {
                            UpdateTicketStatus(ticket);
                            UpdateStringeeTicketStatus(requestID, ticket);
                        }
                    );
                    TaskController.Enqueue(taskUpdateTicketStatus);

                    errorType = VideoTicketValidateEnum.CustomerReject;
                    errorMessage = VideoTicketValidateEnum.CustomerRejectMessage;
                    return true;
                }
            }

            // WRONG CODE
            if (ticket.Code != request.Code)
            {
                if (ticket.FailCodeCount >= MaxFailCodeCount - 1)
                {
                    errorType = VideoTicketValidateEnum.CustomerReject;
                    errorMessage = VideoTicketValidateEnum.CustomerRejectMessage;
                    return true;
                }

                errorType = VideoTicketValidateEnum.CodeNotMatch;
                errorMessage = string.Format(
                    VideoTicketValidateEnum.CodeNotMatchMessage,
                    $"{ MaxFailCodeCount - ticket.FailCodeCount - 1 }");
                return true;
            }

            // WRONG PHONE NUMBER
            if (ticket.PhoneNumber != request.PhoneNumber)
            {
                if (ticket.FailPhoneCount >= MaxFailPhoneCount - 1)
                {
                    errorType = VideoTicketValidateEnum.CustomerReject;
                    errorMessage = VideoTicketValidateEnum.CustomerRejectMessage;
                    return true;
                }

                errorType = VideoTicketValidateEnum.PhoneNumberNotMatch;
                errorMessage = string.Format(
                    VideoTicketValidateEnum.PhoneNumberNotMatchMessage,
                    $"{MaxFailPhoneCount - ticket.FailPhoneCount - 1}");
                return true;
            }

            return false;
        }

        public static bool ValidateTicket(
            string requestID,
            VideoTicketValidateRequestData request,
            out string responseCode,
            out string description,
            out string errorType,
            out string errorMessage)
        {
            responseCode = string.Empty;
            description = string.Empty;

            VideoTicketData ticket = request.IsMobileCustomer
                ? GetTicket(request.PhoneNumber, request.Code)
                : GetTicket(request.TicketUniqueID);

            if (ticket == null)
            {
                errorMessage = "Mã Code/Số điện thoại không chính xác.";
                errorType = string.Empty;

                responseCode = ResponseEnum.BadRequest;
                description = errorMessage;
                return false;
            }

            request.Ticket = ticket;
            bool isAllowUpdateStatus = false;
            bool isInvalid = IsInvalidTicket(requestID, request, ticket, out errorType, out errorMessage);
            if (isInvalid)
            {
                switch (errorType)
                {
                    case VideoTicketValidateEnum.CodeNotMatch:
                        ticket.FailCodeCount += 1;
                        break;

                    case VideoTicketValidateEnum.PhoneNumberNotMatch:
                        ticket.FailPhoneCount += 1;
                        break;
                }
            }
            else if (ticket.TicketStatus != VideoTicketStateEnum.Processing)
            {
                isAllowUpdateStatus = true;
                ticket.TicketStatus = VideoTicketStateEnum.Processing;
                new StringeeService(requestID)
                    .UpdateTicket(ticket, VideoTicketStateEnum.GetStringeeStatus(ticket.TicketStatus));
            }

            long currentTime = FunctionBase.GetDateTimeModify();
            ticket.CountLinkClick += 1;
            ticket.DateTimeLinkLastClick = currentTime;
            if (ticket.DateTimeLinkFirstClick <= 0)
            {
                ticket.DateTimeLinkFirstClick = currentTime;
            }

            VideoTicketContext.UpdateTicketValidateStatus(ticket, isAllowUpdateStatus);
            bool result = isInvalid == false;
            if (result)
            {
                TaskData taskNotify = new TaskData(
                    requestID,
                    "Push Notification to Agent",
                    () =>
                    {
                        PushNotificationToAgent(requestID, ticket.TicketUniqueID, ticket.UserName);
                    });
                TaskController.Enqueue(taskNotify);
            }

            return result;
        }

        public static bool UpdateTicket(
            string requestID,
            VideoTicketUpdateRequestData request,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;
            VideoTicketData ticket = GetTicket(request.TicketUniqueID);
            if (ticket == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = "Ticket not exist.";
                return false;
            }

            if (ticket.TicketStatus == VideoTicketStateEnum.Success)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Ticket has been complete.";
                return false;
            }

            if (VideoTicketStateEnum.IsStringeeStatus(request.Status))
            {
                int stringeeStatus = VideoTicketStateEnum.GetStringeeStatus(request.Status);
                StringeeResponseData response = new StringeeService(requestID).UpdateTicket(ticket, stringeeStatus);
                if (response.IsSuccess() == false)
                {
                    responseCode = ResponseEnum.ServiceError;
                    description = ResponseEnum.GetDescription(responseCode);
                    return false;
                }

                return UpdateTicketCallStatus(request);
            }

            ticket.TicketStatus = request.Status;
            return UpdateTicketStatus(ticket);
        }

        public static bool UpdateTicketCallInfo(
            VideoTicketUpdateRequestData request,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;

            VideoTicketData ticket = GetTicket(request.TicketUniqueID);
            if (ticket == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = "Ticket not exist.";
                return false;
            }

            if (ticket.TicketStatus == VideoTicketStateEnum.Success)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Ticket has been complete.";
                return false;
            }

            return VideoTicketContext.UpdateTicketCallStatus(request);
        }

        public static bool CompleteTicket(
            string requestID,
            VideoTicketCompleteRequestData request,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;
            VideoTicketData ticket = GetTicket(request.TicketUniqueID);
            if (ticket == null)
            {
                responseCode = ResponseEnum.NotFound;
                description = "Ticket not exist.";
                return false;
            }

            bool result = VideoTicketContext.UpdateTicketComplete(request);
            if (result &&
                request.Status == VideoTicketStateEnum.Success)
            {
                TaskData updateFeedbackTask = new TaskData(
                    requestID,
                    "Update customer feedback to Stringee",
                    () =>
                    {
                        UpdateStringeeTicketFeedback(requestID, request.TicketUniqueID, request.Feedback);
                    });
                TaskController.Enqueue(updateFeedbackTask);
            }

            return result;
        }
        #endregion

        public static bool IsAllowCall(string userName, string agentID)
        {
            return VideoTicketContext.IsAllowCall(userName, agentID);
        }

        public static VideoTicketData GetTicketFromApplicationNumber(string applicationNumber)
        {
            return VideoTicketContext.GetTicket(applicationNumber);
        }

        public static string GenerateUserToken(string userName)
        {
            //new AuthFe
            if (string.IsNullOrWhiteSpace(userName))
            {
                return string.Empty;
            }

            long currentTimeInSecond = DateTime.Now.ToUnixTime();
            DateTime customerTicketExpired = DateTime.Now.Add(TimeSpan.FromMinutes(TokenExpire));

            Claim[] claimList = new Claim[]
            {
                new Claim(JwtRegisteredClaimNames.Jti, StringeeAPIKey + "-" + currentTimeInSecond * 1000),
                new Claim(JwtRegisteredClaimNames.Iss, StringeeAPIKey),
                new Claim("userId", userName)
            };

            return FunctionBase.GeneratorJWTAccessToken(
                StringeeAPISecret,
                claimList,
                customerTicketExpired,
                SecurityAlgorithms.HmacSha256);
        }

        public static bool SendMessageToCustomer(VideoTicketData ticket)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>();
            fields.Add("Link", ticket.Link);
            fields.Add("Code", ticket.Code);
            fields.Add("ExpireTime", FunctionBase.GetDate(ticket.DateTimeExpire.ToString()).ToString("HH:mm").Replace(":", "h"));

            string message = SMSTemplate;
            foreach (KeyValuePair<string, string> pair in fields)
            {
                message = message.Replace($"@{pair.Key}", pair.Value);
            }

            return SendMessage(
                ticket.RequestID,
                ticket.PhoneNumber,
                message,
                out string _,
                out string _);
        }

        private static bool SendMessage(
            string requestID,
            string phoneNumber,
            string content,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("To", phoneNumber);
            data.Add("Content", content);
            data.Add("MessageType", "VKYC");

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "SmsNotify";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        private static bool PushNotificationToAgent(string requestID, string ticketUniqueID, string userName)
        {
            return new StringeeService(requestID).PushNotify(ticketUniqueID, userName);
        }
    }
}