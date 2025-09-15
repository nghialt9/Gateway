using System;
using System.Collections.Generic;
using System.Threading;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using Plugins.CRMGateway.Providers;
using Plugins.CRMGateway.Services;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CRMGateway.Business
{
    public static class CRMCustomerServiceBusiness
    {
        public static TicketData GetTicketRating(string cifNumber, string ticketGUID)
        {
            return new TicketContext().GetTicketRating(cifNumber, ticketGUID);
        }
        public static bool CreateTicketFromVapp(
               string requestID,
               CreateTicketFromVappRequestData requestData,
               out CRMResponseData response,
               out string description)
        {
            description = string.Empty;

            List<CRMDocumentData> documents = new List<CRMDocumentData>();
            foreach (TicketDocumentData document in requestData.Documents)
            {
                CRMDocumentData item = new CRMDocumentData();
                item.FileName = document.DocumentName;
                item.FileContent = document.DocumentURL;
                item.DocumentType = document.DocumentType;

                documents.Add(item);
            }

            CreateTicketFromVappData createTicketData = new CreateTicketFromVappData();
            createTicketData.AccountNumber = requestData.AccountNumber;
            createTicketData.CIFNumber = requestData.CIFNumber;
            createTicketData.Subject = requestData.Subject;
            createTicketData.FieldDetail = requestData.FieldDetail;
            createTicketData.Desc = requestData.Description;
            createTicketData.Documents = FunctionBase.Serialize(documents);
            createTicketData.CardReasonLiquidation = requestData.CardReasonLiquidation;

            response = new CRMService(requestID).CreateTicketFromVapp(createTicketData);
            switch (response.ResponseCode)
            {
                case CRMResponseEnum.Success:
                    TicketData ticket = new TicketData();
                    ticket.TicketType = requestData.TicketType;
                    ticket.CIFNumber = requestData.CIFNumber;
                    ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                    ticket.AccountNumber = requestData.AccountNumber;
                    ticket.Note = requestData.Note;
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticket.Subject = requestData.Subject;
                    ticket.FieldDetail = requestData.FieldDetail;
                    ticket.CardStatusChange = requestData.CardStatusChange;
                    ticket.Description = requestData.Description;
                    ticket.TicketGUID = response.ID;
                    ticket.PlasticType = requestData.PlasticType;
                    ticket.IsLivenessCheck = requestData.IsLivenessCheck;
                    ticket.LivenessCheckRequestID = requestData.LivenessCheckRequestID;
                    ticket.LivenessCheckType = requestData.LivenessCheckType;
                    ticket.Documents = requestData.Documents;
                    ticket.Longitude = requestData.Longitude;
                    ticket.Latitude = requestData.Latitude;
                    ticket.DeviceID = requestData.DeviceID;
                    ticket.CurrentAddress = requestData.CurrentAddress;
                    if (requestData.TicketType == CustomerServiceEnum.TicketTypeReplaceCard || requestData.TicketType == CustomerServiceEnum.TicketTypeEmbossedInfo)
                    {
                        ticket.RequestStatus = TicketStatusEnum.New;
                        ticket.CRMStatus = CRMStatusEnum.InProgress;
                    }
                    ticket.IsHasCard = false;
                    ticket.ExternalCode = requestData.ExternalCode;

                    return new TicketContext().SaveTicketRating(ticket);

                case CRMResponseEnum.CIFNotFound:
                    description = CRMResponseEnum.GetDescription(CRMResponseEnum.CIFNotFound);
                    break;
            }

            return false;
        }

        public static bool SendRatingToCRM(
                string requestID,
                string cifNumber,
                string ticketGUID,
                string note,
                string strRating,
                string quickNote,
                bool isCustomerRating,
                out string description)
        {
            description = string.Empty;
            double rating = Convert.ToDouble(strRating.Replace(".", ","));
            TicketData ticket = null;

            if (!isCustomerRating)
            {
                ticket = GetTicketRating(cifNumber, ticketGUID);
                if (ticket != null)
                {
                    LogController.LogTrace(requestID, "Ticket rating have existed");
                    return false;
                }
            }
            else
            {
                ticket = GetTicketRating(cifNumber, ticketGUID);
                if (ticket == null)
                {
                    LogController.LogTrace(requestID, "Ticket rating not existed");
                    return false;
                }
            }
            UpdateTicketFromVappData updateTicketData = new UpdateTicketFromVappData();
            updateTicketData.ID = ticketGUID;
            updateTicketData.Rating = rating;
            updateTicketData.Note = note;
            updateTicketData.QuickNote = quickNote;
            updateTicketData.RatingType = isCustomerRating ? CustomerServiceEnum.Customer : CustomerServiceEnum.CustomerService;

            CRMResponseData response = new CRMService(requestID).UpdateTicketFromVapp(updateTicketData);
            switch (response.ResponseCode)
            {
                case CRMResponseEnum.Success:
                    ticket = new TicketData();
                    ticket.CIFNumber = cifNumber;
                    ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();

                    ticket.RequestStatus = TicketStatusEnum.Done;
                    ticket.CRMStatus = CRMStatusEnum.Approve;
                    ticket.Note = note;
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticket.Rating = rating;
                    ticket.TicketGUID = ticketGUID;
                    ticket.TicketType = CustomerServiceEnum.TicketTypeRating;
                    ticket.QuickNote = quickNote;
                    return new TicketContext().SaveTicketRating(ticket);

                case CRMResponseEnum.CIFNotFound:
                    description = CRMResponseEnum.GetDescription(CRMResponseEnum.CIFNotFound);
                    break;
            }
            return false;
        }

        public static bool SendNotificationRating(string requestID, string cifNumber, string title, string message, string callingID)
        {
            InsensitiveDictionary<string> payload = new InsensitiveDictionary<string>();
            payload.Add("CIFNumber", cifNumber);
            payload.Add("NotificationType", "Rate");
            payload.Add("CallingID", callingID);

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add("Title", title);
            data.Add("Content", message);
            data.Add("ShortDescription", message);
            data.Add("Payload", payload);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CustomerNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool SendNotificationReplaceCard(string requestID, string cifNumber, string title, string message)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add("Title", title);
            data.Add("Content", message);
            data.Add("ShortDescription", message);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CustomerNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool SendNotificationUpdateCustomerInfo(string requestID, string cifNumber, string title, string message,
            string callingID, string note, string crmStatus)
        {
            TicketData ticket = GetTicketRating(cifNumber, callingID);
            if (ticket == null)
            {
                LogController.LogTrace(requestID, "Ticket not existed");
                return false;
            }

            /*if (string.Equals(
                ticket.CRMStatus,
                crmStatus,
                StringComparison.OrdinalIgnoreCase))
            {
                LogController.LogTrace(
                    requestID,
                    "Ticket has been updated in the past. Stop processing and do nothing.");
                return true;
            }*/

            ticket.Note = note;
            ticket.CRMStatus = crmStatus;
            ticket.RequestStatus = CRMStatusEnum.GetStatus(crmStatus);

            bool result = new TicketContext().UpdateTicketStatus(ticket);
            if (result == false)
            {
                LogController.LogTrace(requestID, "Update Ticket failure.");
            }

            if (string.IsNullOrEmpty(message))
            {
                LogController.LogTrace(requestID, "Skip notification");
                return true;
            }

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.PhoneNumber, ticket.CIFNumber);
            data.Add("Title", title);
            data.Add("Content", message);
            data.Add("ShortMessage", message);
            data.Add("Type", "1");
            data.Add("ProductType", "1");

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.DopNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool CreateTicketFromPortal(
           string requestID,
           CreateTicketFromPortalData requestData,
           out CRMResponseData response,
           out string description)
        {
            description = string.Empty;
            response = new CRMResponseData();

            if (requestData.IsSkipToCRM)
            {
                if (FunctionBase.IsNullOrWhiteSpace(requestData.PhoneNumber))
                {
                    description = $"{nameof(requestData.PhoneNumber)} is not null/empty";

                    return false;
                }

                if (FunctionBase.IsInArray(requestData.Subject, 
                    CRMSSubjectEnum.OTP, CRMSSubjectEnum.OCR, CRMSSubjectEnum.Selfie, CRMSSubjectEnum.FrontCCCD, CRMSSubjectEnum.BackCCCD) == false)
                {
                    description = $"{nameof(requestData.Subject)} is not true";

                    return false;
                }

                if (FunctionBase.IsInArray(requestData.FieldDetail, CRMFieldDetailEnum.Success, CRMFieldDetailEnum.Fail) == false)
                {
                    description = $"{nameof(requestData.FieldDetail)} is not true";

                    return false;
                }

                response.ResponseCode = CRMResponseEnum.Success;
            }
            else
            {
                response = new CRMService(requestID).CreateTicketFromPortal(requestData);
            }

            switch (response.ResponseCode)
            {
                case CRMResponseEnum.Success:
                    TicketData ticket = new TicketData();
                    ticket.TicketType = requestData.TicketType;
                    ticket.CIFNumber = requestData.CIFNumber;
                    ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                    ticket.AccountNumber = requestData.AccountNumber;
                    ticket.RequestStatus = TicketStatusEnum.New;
                    ticket.CRMStatus = CRMStatusEnum.InProgress;
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticket.Subject = requestData.Subject;
                    ticket.FieldDetail = requestData.FieldDetail;
                    ticket.TicketGUID = response.ID;
                    ticket.IsLivenessCheck = requestData.IsLivenessCheck;
                    ticket.LivenessCheckRequestID = requestData.LivenessCheckRequestID;
                    ticket.LivenessCheckType = requestData.LivenessCheckType;
                    ticket.Documents = requestData.Documents;
                    ticket.FullName = requestData.Name;
                    ticket.Email = requestData.Email;
                    ticket.Sex = requestData.Sex;
                    ticket.PermanentAddress = requestData.PermanentAddress;
                    ticket.ResidentialAddress = requestData.ResidentialAddress;
                    ticket.OfficeAddress = requestData.OfficeAddress;
                    ticket.IDCard = requestData.IDCard;
                    ticket.IDCardPlace = requestData.IDCardPlace;
                    ticket.IDCardCreatedDate = requestData.IDCardCreatedDate;
                    ticket.DOB = requestData.DOB;
                    ticket.Longitude = requestData.Longitude;
                    ticket.Latitude = requestData.Latitude;
                    ticket.DeviceID = requestData.DeviceID;
                    ticket.CurrentAddress = requestData.CurrentAddress;
                    ticket.IsHasCard = requestData.IsHasCard;
                    ticket.PhoneNumber = requestData.PhoneNumber;

                    return new TicketContext().SaveTicketRating(ticket, requestData.IsSkipToCRM);

                case CRMResponseEnum.CIFNotFound:
                    description = CRMResponseEnum.GetDescription(CRMResponseEnum.CIFNotFound);
                    break;
            }

            return false;
        }

        // active omni
        public static void ActiveVirtualActiveOmni(
           string requestID,
           TicketRequestData requestData,
           out CRMResponseData response,
           out object aContent)
        {
            response = new CRMResponseData();
            Dictionary<string, object> dataResponse = new Dictionary<string, object>();
            response.ResponseDescription = string.Empty;
            response.ResponseCode = ResponseEnum.Error;

            aContent = string.Empty;
            if (FunctionBase.IsNullOrWhiteSpace(requestData.CIFNumber))
            {
                response.ResponseDescription = "CIFNumber không hợp lệ!";
                return;
            }

            if (FunctionBase.IsInvalidPhoneNumber(requestData.PhoneNumber))
            {
                response.ResponseDescription = "PhoneNumber không hợp lệ!";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.AccountNumber))
            {
                response.ResponseDescription = "AccountNumber không hợp lệ!";
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.MemNumber))
            {
                response.ResponseDescription = "MemNumber không hợp lệ!";
                return;
            }

            bool result = CreateTikect(requestID, requestData, out TicketData ticketData, out string message);
            if (result == false)
            {
                response.ResponseDescription = "Create ticket fail";
                return;
            }

            string contentNoti = "Quý khách đã kích hoạt thẻ ảo thành công";
            result = ActiveVirtualActiveOmniBlockAndReactive(requestID, requestData.AccountNumber, requestData.MemNumber);

            if (result)
            {
                response = OmniUpdateTicket(requestID, requestData.CIFNumber, true);
                dataResponse.Add("Code", ActiveVirtualActiveOmniEnum.SUCCESS);
            }
            else
            {
                response = OmniUpdateTicket(requestID, requestData.CIFNumber, false);
                dataResponse.Add("Code", ActiveVirtualActiveOmniEnum.SCORE_LESS_THAN_85_PERCENT);
                response.ResponseDescription = "Quý khách đã kích hoạt thẻ ảo thất bại!";
                response.ResponseCode = ResponseEnum.Success;
            }

            LogController.LogTrace(requestID, "ActiveVirtualActiveOmni OmniUpdateTicket : => " + FunctionBase.Serialize(response));
            contentNoti = result ? response.ResponseDescription : contentNoti;


            new Thread(() =>
            {
                PushNotificationVnpay(requestID, requestData.PhoneNumber, contentNoti);
            }).Start();

            response.ResponseDescription = response.ResponseDescription;

            aContent = FunctionBase.Serialize(dataResponse);
        }

        public static bool CreateTikect(
                string requestID,
                TicketRequestData ticketRequest,
                out TicketData ticket,
                out string description)
        {
            description = string.Empty;
            ticket = new TicketContext().GetTicket(ticketRequest.CIFNumber, CustomerServiceEnum.TicketTypeActiveVirtualCard);

            if (ticket == null)
            {
                ticket = new TicketData();
                ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                ticket.TicketType = CustomerServiceEnum.TicketTypeActiveVirtualCard;
            }

            ticket.CIFNumber = ticketRequest.CIFNumber;
            ticket.Rating = 0;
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
            ticket.CurrentAddress = ticketRequest.CurrentAddress;

            return new TicketContext().SaveTicket(ticket);
        }

        //Omni change status approver after score large or equal 85 percent;
        public static CRMResponseData OmniUpdateTicket(
            string requestID,
            string cifNumber,
            bool isDone)
        {
            string status = isDone ? CRMStatusEnum.Approve : CRMStatusEnum.SendBack;
            CRMResponseData response = new CRMResponseData();
            TicketData ticket = new TicketContext().GetTicket(cifNumber, CustomerServiceEnum.TicketTypeActiveVirtualCard);
            ticket.Note = "";
            ticket.CRMStatus = status;
            ticket.RequestStatus = CRMStatusEnum.GetStatus(status);
            bool result = new TicketContext().UpdateTicketStatus(ticket);
            response.ResponseCode = ResponseEnum.Success;

            LogController.LogTrace(requestID, "OmniUpdateTicket : => " + result);

            if (result == false)
            {
                LogController.LogTrace(requestID, "Update Ticket failure.");
                response.ResponseDescription = CRMStatusEnum.SendBack;
            }
            else
            {
                response.ResponseDescription = CRMStatusEnum.Approve;
            }

            return response;
        }

        //Request block and reactive omni card
        public static bool ActiveVirtualActiveOmniBlockAndReactive(
            string requestID,
            string accountNumber,
            string memNumber)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.MemNumber, memNumber);
            data.Add(PluginFieldEnum.RestrictionType, "ATM,POS");

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.Function = FunctionAPIEnum.CMSBlockATMPOSTrans;
            requestInfo.Data = FunctionBase.Serialize(data);
            ResponseData respData = CoreBusiness.Execute(requestInfo);

            LogController.LogTrace(requestID, "ActiveVirtualActiveOmniBlockAndReactive CMSBlockATMPOSTrans : => " + respData.ResponseCode);

            if (respData.ResponseCode == ResponseEnum.Success)
            {
                requestInfo.RequestID = requestID;
                requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
                requestInfo.Function = FunctionAPIEnum.CMSActivateVirtualCard;
                requestInfo.Data = FunctionBase.Serialize(data);
                respData = CoreBusiness.Execute(requestInfo);

                LogController.LogTrace(requestID, "ActiveVirtualActiveOmniBlockAndReactive CMSActivateVirtualCard : => " + respData.ResponseCode);

                return respData.ResponseCode == ResponseEnum.Success;
            }

            return false;
        }

        public static void PushNotificationVnpay(string requestID, string phoneNumber, string content)
        {
            Dictionary<string, string> request = new Dictionary<string, string>();
            request.Add("PhoneNumber", phoneNumber);
            request.Add("Content", content);
            request.Add("Type", "ActiveVirtualCard");

            RequestData requestInfo = new RequestData();
            requestInfo.Function = FunctionAPIEnum.VnpayNotify;
            requestInfo.Data = FunctionBase.Serialize(request);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            LogController.LogTrace(requestID, "PushNotificationVnpay : => " + result);
        }
    }
}