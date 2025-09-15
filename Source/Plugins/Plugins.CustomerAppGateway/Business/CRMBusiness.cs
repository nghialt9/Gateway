using System.Collections.Generic;
using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CRMBusiness
    {
        private static void PreSignURL(TicketData ticket)
        {
            if (ticket != null)
            {
                foreach (DocumentData document in ticket.Documents)
                {
                    if (string.IsNullOrWhiteSpace(document.DocumentURL))
                    {
                        continue;
                    }

                    AmazonBusiness.GetPreSignedUrl(document.DocumentURL, out string preSignedUrl);
                    document.DocumentURL = preSignedUrl;
                }
            }
        }

        public static bool SaveTicket(
            string requestID,
            string cifNumber,
            bool isHasEContract,
            List<DocumentData> documents,
            bool isLivenessCheck,
            string livenessCheckRequestID,
            string livenessCheckType,
			string latitude,
            string longitude,
            string deviceID,
            bool isMockLocation,
            bool isJailBroken,
            bool isRejectedSameDeviceID,
            string ticketType,
            bool isSkipToCRM,
            string currentAddress,
            out TicketData ticket,
            out string responseCode,
            out string description)
        {
            ticket = null;

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.Documents, documents);
            data.Add("IsHasEContract", isHasEContract);
            data.Add("IsLivenessCheck", isLivenessCheck);
            data.Add("LivenessCheckRequestID", livenessCheckRequestID);
            data.Add("LivenessCheckType", livenessCheckType);
			data.Add("DeviceID", deviceID);
            data.Add("Latitude", latitude);
            data.Add("Longitude", longitude);
            data.Add("IsMockLocation", isMockLocation);
            data.Add("IsJailBroken", isJailBroken);
            data.Add("IsRejectedSameDeviceID", isRejectedSameDeviceID);
            data.Add("TicketType", ticketType);
            data.Add("IsSkipToCRM", isSkipToCRM);
            data.Add("CurrentAddress", currentAddress);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketSave;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);
            }

            PreSignURL(ticket);
            return result;
        }

        public static bool GetTicket(
            string requestID,
            string cifNumber,
            out TicketData ticket,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);

                if (ticket.Documents.Count == 3)
                {
                    DocumentData defaultDocument = ticket
                        .Documents
                        .FirstOrDefault(item =>
                            item.DocumentType == CRMDocumentTypeEnum.Contract &&
                            item.SortOrder == 3);

                    if (defaultDocument == null)
                    {
                        DocumentData contractPage03 = new DocumentData();
                        contractPage03.DocumentType = CRMDocumentTypeEnum.Contract;
                        contractPage03.SortOrder = 3;

                        ticket.Documents.Add(contractPage03);
                    }
                }
            }

            PreSignURL(ticket);
            return result;
        }

        public static bool GetTicketByCifAndType(
            string requestID,
            string cifNumber,
            string ticketType,
            out TicketData ticket,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);
            }

            return result;
        }

        public static bool SaveTicketRating(
            string requestID,
            string cifNumber,
            string note,
            string callingID,
            string rating,
            string quickNote,
            bool isCustomerRating,
            out string responseCode,
            out string description)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.Note, note);
            data.Add(PluginFieldEnum.Rating, rating);
            data.Add(PluginFieldEnum.ID, callingID);
            data.Add(PluginFieldEnum.QuickNote, quickNote);
            data.Add(PluginFieldEnum.IsCustomerRating, isCustomerRating);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMUpdateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            return result;
        }

        public static bool NumberOfLockUnlockRequest(
            string requestID,
            string cifNumber,
            string ticketType,
            out NumberLockUnlockCardData numberOfRequest,
            out string responseCode,
            out string description)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMGetNumberLockUnlockCard;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            numberOfRequest = result ? FunctionBase.Deserialize<NumberLockUnlockCardData>(responseInfo.Data) : null;
            return result;
        }

        public static bool CreateTicketFromVAPP(
            string requestID,
            CreateTicketFromVappRequestData requestData,
            out object outcome,
            out string responseCode,
            out string description)
        {
            outcome = null;
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, requestData.CIFNumber);
            data.Add(PluginFieldEnum.AccountNumber, requestData.AccountNumber);
            data.Add(PluginFieldEnum.Subject, requestData.Subject);
            data.Add(PluginFieldEnum.FieldDetail, requestData.FieldDetail);
            data.Add(PluginFieldEnum.Note, requestData.Note);
            data.Add(PluginFieldEnum.TicketType, requestData.TicketType);
            data.Add(PluginFieldEnum.CardStatusChange, requestData.CardStatusChange);
            data.Add(PluginFieldEnum.Description, requestData.Description);
            data.Add(PluginFieldEnum.PlasticType, requestData.PlasticType);
            data.Add(PluginFieldEnum.IsLivenessCheck, requestData.IsLivenessCheck);
            data.Add(PluginFieldEnum.LivenessCheckRequestID, requestData.LivenessCheckRequestID);
            data.Add(PluginFieldEnum.LivenessCheckType, requestData.LivenessCheckType);
            data.Add(PluginFieldEnum.Documents, requestData.Documents);
            data.Add(PluginFieldEnum.DeviceID, requestData.DeviceID);
            data.Add(PluginFieldEnum.Latitude, requestData.Latitude);
            data.Add(PluginFieldEnum.Longitude, requestData.Longitude);
            data.Add(PluginFieldEnum.CurrentAddress, requestData.CurrentAddress);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                CRMResponseTicketData ticketData = FunctionBase.Deserialize<CRMResponseTicketData>(responseInfo.Data);
                outcome = new { callingID = ticketData.ID };
            }
            return result;
        }

        public static bool GetTicket(
            string requestID,
            string cifNumber,
            string ticketType,
            out TicketData ticket,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);
            }

            return result;
        }

        public static bool CreateTicketFromPortal(
            string requestID,
            CreateTicketFromPortalData requestData,
            out object outcome,
            out string responseCode,
            out string description)
        {
            outcome = null;
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, requestData.CIFNumber);
            data.Add(PluginFieldEnum.AccountNumber, requestData.AccountNumber);
            data.Add(PluginFieldEnum.Subject, requestData.Subject);
            data.Add(PluginFieldEnum.FieldDetail, requestData.FieldDetail);
            data.Add(PluginFieldEnum.TicketType, requestData.TicketType);
            data.Add(PluginFieldEnum.IsLivenessCheck, requestData.IsLivenessCheck);
            data.Add(PluginFieldEnum.LivenessCheckRequestID, requestData.LivenessCheckRequestID);
            data.Add(PluginFieldEnum.LivenessCheckType, requestData.LivenessCheckType);
            data.Add(PluginFieldEnum.Name, requestData.Name);
            data.Add(PluginFieldEnum.Email, requestData.Email);
            data.Add(PluginFieldEnum.Sex, requestData.Sex);
            data.Add(PluginFieldEnum.PermanentAddress, requestData.PermanentAddress);
            data.Add(PluginFieldEnum.ResidentialAddress, requestData.ResidentialAddress);
            data.Add(PluginFieldEnum.OfficeAddress, requestData.OfficeAddress);
            data.Add(PluginFieldEnum.IDCard, requestData.IDCard);
            data.Add(PluginFieldEnum.IDCardPlace, requestData.IDCardPlace);
            data.Add(PluginFieldEnum.DOB, requestData.DOB);
            data.Add(PluginFieldEnum.IDCardCreatedDate, requestData.IDCardCreatedDate);
            data.Add(PluginFieldEnum.Documents, requestData.Documents);
            data.Add(PluginFieldEnum.DeviceID, requestData.DeviceID);
            data.Add(PluginFieldEnum.Latitude, requestData.Latitude);
            data.Add(PluginFieldEnum.Longitude, requestData.Longitude);
            data.Add(PluginFieldEnum.CurrentAddress, requestData.CurrentAddress);
            data.Add(PluginFieldEnum.IsHasCard, requestData.IsHasCard);
            data.Add(PluginFieldEnum.PhoneNumber, requestData.PhoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromPortal;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                CRMResponseTicketData ticketData = FunctionBase.Deserialize<CRMResponseTicketData>(responseInfo.Data);
                outcome = new { callingID = ticketData.ID };
            }
            return result;
        }

        public static bool GetBankAccount(
            string requestID,
            string accountNo,
            string bankCode,
            out LendinggwBVBInquiryData inquiry,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNo, accountNo);
            data.Add(PluginFieldEnum.BankCode, bankCode);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMBankAccountQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            inquiry = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                inquiry = FunctionBase.Deserialize<LendinggwBVBInquiryData>(responseInfo.Data);
            }
            return result;
        }

        public static bool GetListTicket(
           string requestID,
           string cif,
           string ticketType,
           string fromDate,
           string toDate,
           out List<TicketData> tickets,
           out string responseCode,
           out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cif);
            data.Add(PluginFieldEnum.TicketType, ticketType);
            data.Add(PluginFieldEnum.FromDate, fromDate);
            data.Add(PluginFieldEnum.ToDate, toDate);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketHistoryQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            tickets = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                tickets = FunctionBase.Deserialize<List<TicketData>>(responseInfo.Data);
            }
            return result;
        }

    }
}