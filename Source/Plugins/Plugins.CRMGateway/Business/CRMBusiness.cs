using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using Plugins.CRMGateway.Providers;
using Plugins.CRMGateway.Services;
using Plugins.CRMGateway.Tables;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Plugins.CRMGateway.Business
{
    public static class CRMBusiness
    {
        private static readonly bool IsEnableUpdateCard;
        private static readonly string TemplateApprove;
        private static readonly string TemplateSendBack;
        private static readonly string TemplateRejectAuto;

        static CRMBusiness()
        {
            IsEnableUpdateCard = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableUpdateCard);
            TemplateApprove = PluginSetting.Get(PluginSettingEnum.TicketTemplateApprove);
            TemplateSendBack = PluginSetting.Get(PluginSettingEnum.TicketTemplateSendBack);
            TemplateRejectAuto = PluginSetting.Get(PluginSettingEnum.TicketTemplateRejectAuto);
        }

        public static TicketData GetTicket(string cifNumber)
        {
            return new TicketContext().GetTicket(cifNumber);
        }

        public static TicketData GetTicket(string cifNumber, string ticketType)
        {
            return new TicketContext().GetTicket(cifNumber, ticketType);
        }

        public static TicketData GetTicketByTicketGUID(string ticketGUID)
        {
            return new TicketContext().GetTicketByTicketGUID(ticketGUID);
        }

        public static TicketData GetNewestTicket()
        {
            return new TicketContext().GetNewestTicket();
        }

        public static List<TicketData> GetListTicket(string cifNumber, string ticketType)
        {
            return new TicketContext().GetListTicket(cifNumber, ticketType);
        }

        public static List<TicketData> ListTicket(string cifNumber, string ticketType)
        {
            string today = FunctionBase.GetCurrentDate() + "000000";
            return new TicketContext().ListTicketFromDateTime(cifNumber, ticketType, long.Parse(today));
        }

        public static List<TicketData> GetListTicketByDate(string cifNumber, string ticketType, string fromDate, string toDate)
        {
            return new TicketContext().ListTicketByDate(cifNumber, ticketType, long.Parse(fromDate), long.Parse(toDate));
        }

        public static bool CreateOrUpdateTicket(
                string requestID,
                TicketRequestData ticketRequest,
                out TicketData ticket,
                out string description)
        {
            description = string.Empty;
            ticket = GetTicket(ticketRequest.CIFNumber, ticketRequest.TicketType);
            if (IsInvalidStage(ticket))
            {
                LogController.LogTrace(requestID, "Ticket in-process");
                return false;
            }

            // CRM API Create && Update
            CRMResponseData response = new CRMService(requestID).CreateOrUpdateTicket(ticketRequest);
            switch (response.ResponseCode)
            {
                case CRMResponseEnum.Success:

                    if (ticket == null)
                    {
                        ticket = new TicketData();
                        ticket.CIFNumber = ticketRequest.CIFNumber;
                        ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                        ticket.Rating = 0;
                    }

                    ticket.IsHasEContract = ticketRequest.IsHasEContract;
                    ticket.RequestStatus = TicketStatusEnum.New;
                    ticket.CRMStatus = CRMStatusEnum.InProgress;
                    ticket.Note = string.Empty;
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticket.Documents = ticketRequest.Documents;
                    ticket.IsLivenessCheck = ticketRequest.IsLivenessCheck;
                    ticket.LivenessCheckRequestID = ticketRequest.LivenessCheckRequestID;
                    ticket.LivenessCheckType = ticketRequest.LivenessCheckType;
                    ticket.DeviceID = ticketRequest.DeviceID;
                    ticket.Latitude = ticketRequest.Latitude;
                    ticket.Longitude = ticketRequest.Longitude;
                    ticket.IsMockLocation = ticketRequest.IsMockLocation;
                    ticket.IsJailBroken = ticketRequest.IsJailBroken;
                    ticket.TicketType = ticketRequest.TicketType;
                    ticket.CurrentAddress = ticketRequest.CurrentAddress;

                    return new TicketContext().SaveTicket(ticket);

                case CRMResponseEnum.CIFNotFound:
                    description = CRMResponseEnum.GetDescription(CRMResponseEnum.CIFNotFound);
                    break;
            }

            return false;
        }

        public static bool CreateOrUpdateTicketDisbursment(
                string requestID,
                TicketDisbursementRequestData ticketRequest,
                out TicketData ticket,
                out string description)
        {
            description = string.Empty;
            ticket = GetTicketByTicketGUID(ticketRequest.TicketGUID);
            if (IsInvalidStage(ticket))
            {
                LogController.LogTrace(requestID, "Ticket in-process");
                return false;
            }

            // CRM API Create && Update
            CRMResponseData response = new CRMService(requestID).CreateOrUpdateTicketDisbursement(ticketRequest);
            switch (response.ResponseCode)
            {
                case CRMResponseEnum.Success:

                    if (ticket == null)
                    {
                        ticket = new TicketData();
                        ticket.CIFNumber = ticketRequest.CIFNumber;
                        ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                        ticket.Rating = 0;
                    }

                    ticket.IsHasEContract = ticketRequest.IsHasEContract;
                    ticket.RequestStatus = TicketStatusEnum.New;
                    ticket.CRMStatus = CRMStatusEnum.InProgress;
                    ticket.Note = string.Empty;
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticket.Documents = ticketRequest.Documents;
                    ticket.TicketGUID = response.ID;
                    ticket.TicketType = TicketTypeEnum.DISBURSEMENT;
                    ticket.ApplicationNumber = ticketRequest.ApplicationNumber;
                    ticket.FullName = ticketRequest.FullName;
                    ticket.IdentityNumber = ticketRequest.IdentityNumber;
                    ticket.AccountNumber = ticketRequest.AccountNumber;
                    ticket.AccountID = ticketRequest.AccountID;
                    ticket.RequestAmount = ticketRequest.RequestAmount;
                    ticket.TenorNumber = ticketRequest.TenorNumber;
                    ticket.BankCode = ticketRequest.BankCode;
                    ticket.BankName = ticketRequest.BankName;
                    ticket.BankAccountNumber = ticketRequest.BankAccountNumber;
                    ticket.BankAccountName = ticketRequest.BankAccountName;
                    ticket.Description = ticketRequest.Description;
                    ticket.IsAuto = ticketRequest.IsAuto;
                    ticket.ResponseStatus = DisbursementStatusEnum.Processing;

                    return new TicketContext().SaveTicket(ticket);

                case CRMResponseEnum.CIFNotFound:
                    description = CRMResponseEnum.GetDescription(CRMResponseEnum.CIFNotFound);
                    break;

                default:
                    description = response.ResponseDescription;
                    break;
            }

            return false;
        }

        public static bool IsInvalidStage(TicketData ticket)
        {
            if (ticket == null)
            {
                return false;
            }

            return FunctionBase.IsInArray(
                ticket.RequestStatus,
                TicketStatusEnum.SendBack,
                TicketStatusEnum.Done,
                TicketStatusEnum.Failure,
                TicketStatusEnum.FailureAuto) == false;
        }

        public static bool IsAllowUpdate(string stage)
        {
            return FunctionBase.IsInArray(
                stage,
                TicketStatusEnum.New);
        }

        public static bool ResetTicket(string requestID, string cifNumber)
        {
            TicketData ticket = GetTicket(cifNumber);
            if (ticket == null)
            {
                return false;
            }

            if (FunctionBase.IsInArray(
                ticket.RequestStatus,
                TicketStatusEnum.Failure, TicketStatusEnum.FailureAuto))
            {
                LogController.LogTrace(requestID, "Ticket invalid stage.");
                return false;
            }

            return new TicketContext().DeleteTicket(cifNumber);
        }

        public static bool UpdateStatusTicket(
            string requestID,
            string cifNumber,
            string note,
            string crmStatus,
            string ticketType)
        {
            TicketData ticket;
            ticket = GetTicket(cifNumber, ticketType);

            if (ticket == null)
            {
                return false;
            }

            if (string.Equals(
                ticket.CRMStatus,
                crmStatus,
                StringComparison.OrdinalIgnoreCase))
            {
                LogController.LogTrace(
                    requestID,
                    "Ticket has been updated in the past. Stop processing and do nothing.");
                return true;
            }

            // Update
            ticket.Note = note;
            ticket.CRMStatus = crmStatus;
            ticket.RequestStatus = CRMStatusEnum.GetStatus(crmStatus);

            bool result = new TicketContext().UpdateTicketStatus(ticket);
            if (result == false)
            {
                LogController.LogTrace(requestID, "Update Ticket failure.");
            }

           if (ticket.RequestStatus == TicketStatusEnum.FailureAuto)
            {
                SendNotification(requestID, ticket);
            }
            else
            {
                // Update CMS card status 18 -> 12
                if (ticket.RequestStatus == TicketStatusEnum.Done)
                {
                    UpdateCardStatus(requestID, ticket.CIFNumber);
                }

                // Send app notification
                SendNotification(requestID, ticket);
            }

            return result;
        }

        public static bool SendNotification(string requestID, TicketData ticket)
        {
            string title = "VietCredit xin thông báo";
            string message;
            string shortMessage;
            Dictionary<string, object> payload = new Dictionary<string, object>();

            switch (ticket.RequestStatus)
            {
                case TicketStatusEnum.SendBack:
                    string note = $"<br><br>Lý do:<br>{ticket.Note}";
                    message = TemplateSendBack.Replace("@Message", note);
                    shortMessage = TemplateSendBack.Replace("@Message", string.Empty);
                    break;

                case TicketStatusEnum.FailureAuto:
                    message = TemplateRejectAuto;
                    shortMessage = TemplateRejectAuto;
                    break;

                case TicketStatusEnum.Done:
                    message = TemplateApprove;
                    shortMessage = "Kích hoạt thẻ thành công";
                    payload.Add("navigationType", "deeplink");
                    payload.Add("value", "vcapp://reset-pin-card");
                    payload.Add("actionText", "Tạo PIN");
                    break;

                default:
                    return false;
            }

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.PhoneNumber, ticket.CIFNumber);
            data.Add("Title", title);
            data.Add("Content", message);
            data.Add("ShortMessage", shortMessage);
            data.Add("Type", "1");
            data.Add("ProductType", "1");
            data.Add("Payload", FunctionBase.Serialize(payload));

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.DopNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool LockCustomerAccount(string requestID, TicketData ticket)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, ticket.CIFNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CustomerAccountLock;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool UpdateCardStatus(string requestID, string cifNumber)
        {
            if (IsEnableUpdateCard)
            {
                return CMSBusiness.UpdateCardStatus(requestID, cifNumber);
            }

            return true;
        }

        public static bool ImportCardRenewalStudent(
                string requestID,
                List<string> listAccountNumber,
                out string description)
        {
            CRMCardRenewalStudentData cardRenewalStudentData = new CRMCardRenewalStudentData();
            cardRenewalStudentData.AccountNumbers = listAccountNumber;
            CRMResponseData response = new CRMService(requestID).ImportCardRenewalStudent(cardRenewalStudentData);
            description = response.ResponseDescription;
            return response.ResponseCode == CRMResponseEnum.Success;
        }

        public static bool GetTicketCreateCustomerFeedBack(
         string requestID,
         CRMCustomerFeedBackData customerFeedBack,
         bool isUpdateTicket, 
         string extractedMonth,
         out string description)
        {
            CRMResponseData response;
            if (isUpdateTicket)
            {
                response = new CRMService(requestID).UpdateTicketCustomerFeedBack(customerFeedBack);
            }
            else
            {
                response = new CRMService(requestID).GetTicketCreateCustomerFeedBack(customerFeedBack);
                if (FunctionBase.IsNullOrWhiteSpace(response.AccountsErr) == false)
                {
                    string[] accounts = response.AccountsErr.Split(';');
                    new TicketContext().UpdateIsDraft(accounts, extractedMonth, response.ResponseDescription);
                }
            }
            description = response.ResponseDescription;
            return response.ResponseCode == CRMResponseEnum.Success;
        }

        public static bool InsertCRMTicketRequest(
                string requestID,
                TicketRequestData ticketRequest,
                out TicketData ticket,
                out string description)
        {
            description = string.Empty;
            ticket = new TicketData();

            ticket.CIFNumber = ticketRequest.CIFNumber;
            ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
            ticket.Rating = 0;
            ticket.IsHasEContract = ticketRequest.IsHasEContract;
            ticket.RequestStatus = TicketStatusEnum.FailureAuto;
            ticket.CRMStatus = CRMStatusEnum.Reject;
            ticket.Note = string.Empty;
            ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
            ticket.Documents = ticketRequest.Documents;
            ticket.IsLivenessCheck = ticketRequest.IsLivenessCheck;
            ticket.LivenessCheckRequestID = ticketRequest.LivenessCheckRequestID;
            ticket.LivenessCheckType = ticketRequest.LivenessCheckType;
            ticket.DeviceID = ticketRequest.DeviceID;
            ticket.Latitude = ticketRequest.Latitude;
            ticket.Longitude = ticketRequest.Longitude;
            ticket.IsMockLocation = ticketRequest.IsMockLocation;
            ticket.IsJailBroken = ticketRequest.IsJailBroken;
            ticket.IsRejectedSameDeviceID = ticketRequest.IsRejectedSameDeviceID;
            ticket.TicketType = ticketRequest.TicketType;
            ticket.CurrentAddress = ticketRequest.CurrentAddress;

            return new TicketContext().SaveTicket(ticket);
        }

        public static bool InsertInsuranceRequestData(
                string requestID,
                InsuranceRequestData insuranceRequest,
                out InsuranceData insurance,
                out string description)
        {
            description = string.Empty;
            insurance = new InsuranceData();

            insurance.Name = insuranceRequest.Name;
            insurance.DateTimeCreate = FunctionBase.GetDateTimeModify();
            insurance.DateTimeModify = FunctionBase.GetDateTimeModify();
            insurance.Phone = insuranceRequest.Phone;
            insurance.Email = insuranceRequest.Email;
            insurance.Gender = insuranceRequest.Gender;
            insurance.RegisteredAddressCity = insuranceRequest.RegisteredAddressCity;
            insurance.RegisteredAddressDistrict = insuranceRequest.RegisteredAddressDistrict;
            insurance.RegisteredAddressStreet = insuranceRequest.RegisteredAddressStreet;
            insurance.ResidentialAddressCity = insuranceRequest.ResidentialAddressCity;
            insurance.ResidentialAddressDistrict = insuranceRequest.ResidentialAddressDistrict;
            insurance.ResidentialAddressStreet = insuranceRequest.ResidentialAddressStreet;
            insurance.Birthday = FunctionBase.ToDateTime(insuranceRequest.Birthday, PatternEnum.DateDisplay);
            insurance.IdentityCardIssuedDate = FunctionBase.ToDateTime(insuranceRequest.IdentityCardIssuedDate, PatternEnum.DateDisplay);
            insurance.ResidentialAddressStreet = insuranceRequest.ResidentialAddressStreet;
            insurance.IdentityCardNumber = insuranceRequest.IdentityCardNumber;
            insurance.CLC = insuranceRequest.CLC;
            insurance.IdentityCardIssuedAt = insuranceRequest.IdentityCardIssuedAt;
            insurance.OTPType = insuranceRequest.OTPType;
            insurance.ConfirmDate = insuranceRequest.ConfirmDate;

            if (insurance.Birthday == DateTime.MinValue)
            {
                insurance.Birthday = null;
            }
            if (insurance.IdentityCardIssuedDate == DateTime.MinValue)
            {
                insurance.IdentityCardIssuedDate = null;
            }

            bool createdInsurance = new TicketContext().SaveInsurance(insurance);
            if (createdInsurance)
            {
                CRMResponseData response = new CRMService(requestID).CallInsurance(insuranceRequest);

                switch (response.ResponseCode)
                {
                    case CRMResponseEnum.Success:
                        return true;

                    default:
                        description = response.ResponseDescription;
                        LogController.LogTrace(requestID, "Call Insurance API fail: " + response.ResponseDescription);
                        return false;
                }
            }
            LogController.LogTrace(requestID, "Insert Insurance fail");

            return false;
        }

        //TODO: sua api cho portal goi, ko su dung smschecktime, su dung extractdmonth
        public static bool QueryCustomerFeedBack(string requestID, string customerNumber, string extractedMonth, bool isUpdate, out string description)
        {
            description = string.Empty;
            List<Feedback> customerFeedBack = new TicketContext().GetFeedBack(extractedMonth, customerNumber);

            if (customerFeedBack != null && customerFeedBack.Count > 0)
            {
                CRMCustomerFeedBackData crmCustomerFeedBack = new CRMCustomerFeedBackData();
                crmCustomerFeedBack.CustomerFeedbacks = customerFeedBack;
                return GetTicketCreateCustomerFeedBack(
                              requestID,
                              crmCustomerFeedBack,
                              isUpdate,
                              extractedMonth,
                              out description);
            }

            return false;
        }

        public static bool UpdateFeedBack(string accountNumber, string outcome, out string description)
        {
            description = string.Empty;
            if (FunctionBase.IsInArray(
               outcome,
              "Agree", "Refuse"))
            {
                if (new TicketContext().UpdateCustomerFeedBack(accountNumber, outcome))
                {
                    return true;
                }

                description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                return false;
            }
            description = "CustomerFeedBack is not correct format";
            return false;
        }

        #region next step of Customer Service Handled

        public static void CreateAsyncTask(
            string requestID,
            string functionName,
            ThreadStart thread)
        {
            // Async update DB
            TaskData registerTask = new TaskData(requestID, functionName, thread);
            TaskController.Enqueue(registerTask);
        }

        #endregion next step of Customer Service Handled

        public static bool UpdateStatusDisbursementTicket(
            string requestID,
            string ticketGUID,
            string note,
            string crmStatus,
            out string responseStatus)
        {
            responseStatus = string.Empty;
            TicketData ticket = new TicketContext().GetTicketByTicketGUID(ticketGUID);
            if (ticket == null)
            {
                return false;
            }

            if (string.Equals(
                ticket.CRMStatus,
                crmStatus,
                StringComparison.OrdinalIgnoreCase))
            {
                LogController.LogTrace(
                    requestID,
                    "Ticket has been updated in the past. Stop processing and do nothing.");
                return true;
            }

            // Update
            string requestStatus = CRMStatusEnum.GetStatus(crmStatus);
            ticket.Note = note;
            ticket.CRMStatus = crmStatus;
            ticket.RequestStatus = requestStatus;

            bool result = new TicketContext().UpdateTicketStatus(ticket);
            if (result == false)
            {
                LogController.LogTrace(requestID, "Update Ticket failure.");
            }

            List<string> listTicketStatus = new List<string>() { TicketStatusEnum.Done, TicketStatusEnum.SendBack, TicketStatusEnum.Failure, TicketStatusEnum.FailureAuto };
            if (listTicketStatus.Contains(requestStatus))
            {
                CreateAsyncTask(requestID, "CustomerDisbursementUpdateTicketFunction", () =>
                {
                    // code here
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    data.Add(PluginFieldEnum.TicketGUID, ticketGUID);
                    data.Add(PluginFieldEnum.ResponseStatus, requestStatus);
                    data.Add(PluginFieldEnum.Notes, note);

                    RequestData requestInfo = new RequestData();
                    requestInfo.RequestID = requestID;
                    requestInfo.Function = "CustomerDisbursementUpdateTicket";
                    requestInfo.Data = FunctionBase.Serialize(data);

                    ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                    LogController.LogTrace(requestID, $"CustomerDisbursementUpdateTicketFunction response {responseInfo.ResponseCode} , {responseInfo.Description}");
                });
            }
            return result;
        }

        public static bool GetDataByKey(string tableName, string keyValue, out object data)
        {
            data = null;
            bool result = false;
            switch (tableName)
            {
                case PortalModuleTable.ChipIDData:
                    List<ChipIDData> chipIDDatas = new TicketContext().GetChipIDData(keyValue);
                    if (chipIDDatas.Count > 0)
                    {
                        data = chipIDDatas;
                        result = true;
                    }

                    break;

                case PortalModuleTable.TicketData:
                    List<TicketData> ticketDatas = new TicketContext().GetTicketData(keyValue);
                    if (ticketDatas.Count > 0)
                    {
                        data = ticketDatas;
                        result = true;
                    }

                    break;
            }

            return result;
        }
    }
}