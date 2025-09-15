using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.Linq;

namespace Plugins.CRMGateway.Services
{
    public class CRMService : MasterService
    {
        private static readonly string CRMServiceURL = PluginSetting.Get(PluginSettingEnum.CRMServiceURL);
        private static readonly string CRMToken = PluginSetting.Get(PluginSettingEnum.CRMToken);

        public CRMService(string requestID) : base(requestID)
        {
            BasicAuthentication = null;
            IsLogMessage = true;

            Headers.Add("Token", CRMToken);
        }

        public CRMResponseData CreateOrUpdateTicket(TicketRequestData ticket)
        {
            List<CRMDocumentData> documents = new List<CRMDocumentData>();
            foreach (TicketDocumentData document in ticket.Documents)
            {
                CRMDocumentData item = new CRMDocumentData();
                item.FileName = document.DocumentName;
                item.FileContent = document.DocumentURL;
                item.DocumentType = document.DocumentType;

                documents.Add(item);
            }

            string url = $"{CRMServiceURL}/SaveTicketCardAuthentication";
            CRMRequestData request = new CRMRequestData();
            request.CIF = ticket.CIFNumber;
            request.Documents = FunctionBase.Serialize(documents);
            request.IsFromEContract = ticket.IsHasEContract;
            request.IsLivenessCheck = ticket.IsLivenessCheck;
            request.LivenessCheckRequestID = ticket.LivenessCheckRequestID;
            request.LivenessCheckType = ticket.LivenessCheckType;
            request.DeviceID = ticket.DeviceID;
            request.Latitude = ticket.Latitude;
            request.Longitude = ticket.Longitude;
            request.TicketType = ticket.TicketType;

            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData CreateOrUpdateTicketDisbursement(TicketDisbursementRequestData ticket)
        {
            List<CRMDocumentData> documents = new List<CRMDocumentData>();
            foreach (TicketDocumentData document in ticket.Documents)
            {
                CRMDocumentData item = new CRMDocumentData();
                item.FileName = document.DocumentName;
                item.FileContent = document.DocumentURL;
                item.DocumentType = document.DocumentType;

                documents.Add(item);
            }

            string url = $"{CRMServiceURL}/CreateOrUpdateDisburse";
            CRMDisbursementRequestData request = new CRMDisbursementRequestData();
            request.Id = ticket.TicketGUID;
            request.CIF = ticket.CIFNumber;
            request.ApplicationNumber = ticket.ApplicationNumber;
            request.FullName = ticket.FullName;
            request.Identity = ticket.IdentityNumber;
            request.AccountNumber = ticket.AccountNumber;
            request.AccountId = ticket.AccountID.ToString();
            request.DisbursedAmountRequest = ticket.RequestAmount;
            request.PeriodNumber = ticket.TenorNumber.ToString();
            request.Bank = ticket.BankCode + "-" + ticket.BankName;
            request.BankAccount = ticket.BankAccountNumber;
            request.AccountHolder = ticket.BankAccountName;
            request.DisbursementPurpose = ticket.Description;
            request.IsAutoApprove = ticket.IsAuto;

            request.Documents = FunctionBase.Serialize(documents);

            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData GetTicketStatus(string cifNumber)
        {
            string url = $"{CRMServiceURL}/GetTicketCardAuthenticationByCIF?CIF={cifNumber}";
            string response = Get(url);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData ImportCardRenewalStudent(CRMCardRenewalStudentData cardRenewalStudentData)
        {
            string url = $"{CRMServiceURL}/ImportDataCardUpgrade";
            string content = FunctionBase.Serialize(cardRenewalStudentData);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData GetTicketCreateCustomerFeedBack(CRMCustomerFeedBackData customerFeedBack)
        {
            string url = $"{CRMServiceURL}/CreateTicketFromPortal";
            var createTicketCustomerFeedBack = new CRMCustomerFeedBackData
            {
                Subject = customerFeedBack.Subject,
                FieldDetail = customerFeedBack.FieldDetail,
                CustomerFeedbacks = customerFeedBack.CustomerFeedbacks.Select(f => new Feedback
                {
                    AccountNumber = f.AccountNumber,
                    CustomerFeedback = f.CustomerFeedback
                }).ToList()
            };
            string content = FunctionBase.Serialize(createTicketCustomerFeedBack);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData UpdateTicketCustomerFeedBack(CRMCustomerFeedBackData customerFeedBack)
        {
            string url = $"{CRMServiceURL}/UpdateTicketFromPortal";
            string content = FunctionBase.Serialize(customerFeedBack);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData CreateTicketFromVapp(CreateTicketFromVappData createTicket)
        {
            string url = $"{CRMServiceURL}/CreateTicketFromVapp";

            string content = FunctionBase.Serialize(createTicket);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData UpdateTicketFromVapp(UpdateTicketFromVappData updateTicket)
        {
            string url = $"{CRMServiceURL}/UpdateTicketFromVapp";

            string content = FunctionBase.Serialize(updateTicket);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData CreateTicketFromPortal(CreateTicketFromPortalData createTicket)
        {
            List<CRMDocumentData> documents = new List<CRMDocumentData>();
            foreach (TicketDocumentData document in createTicket.Documents)
            {
                CRMDocumentData item = new CRMDocumentData();
                item.FileName = document.DocumentName;
                item.FileContent = document.DocumentURL;
                item.DocumentType = document.DocumentType;

                documents.Add(item);
            }

            string url = $"{CRMServiceURL}/CreateTicketUpdateInfo";

            CRMRequestData request = new CRMRequestData();
            request.CIF = createTicket.CIFNumber;
            request.Documents = FunctionBase.Serialize(documents);
            request.IsLivenessCheck = createTicket.IsLivenessCheck;
            request.LivenessCheckRequestID = createTicket.LivenessCheckRequestID;
            request.LivenessCheckType = createTicket.LivenessCheckType;
            request.DeviceID = createTicket.DeviceID;
            request.Latitude = createTicket.Latitude;
            request.Longitude = createTicket.Longitude;
            request.AccountNumber = createTicket.AccountNumber;
            request.Subject = createTicket.Subject;
            request.FieldDetail = createTicket.FieldDetail;
            request.Name = createTicket.Name;
            request.Email = createTicket.Email;
            request.DOB = createTicket.DOB;
            request.Sex = createTicket.Sex;
            request.PermanentAddress = createTicket.PermanentAddress;
            request.ResidentialAddress = createTicket.ResidentialAddress;
            request.OfficeAddress = createTicket.OfficeAddress;
            request.IDCard = createTicket.IDCard;
            request.IDCardCreatedDate = createTicket.IDCardCreatedDate;
            request.IDCardPlace = createTicket.IDCardPlace;
            request.ID = createTicket.TicketGUID;
            request.PhoneNumber = createTicket.PhoneNumber;

            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData CallInsurance(InsuranceRequestData data)
        {
            string url = $"{CRMServiceURL}/CreateInsuranceFromWeb";

            InsuranceRequestData request = new InsuranceRequestData();
            request.Birthday = data.Birthday;
            request.CLC = data.CLC;
            request.Gender = data.Gender;
            request.IdentityCardIssuedAt = data.IdentityCardIssuedAt;
            request.IdentityCardNumber = data.IdentityCardNumber;
            request.IdentityCardIssuedDate = data.IdentityCardIssuedDate;
            request.Phone = data.Phone;
            request.Name = data.Name;
            request.ResidentialAddressCity = data.ResidentialAddressCity;
            request.ResidentialAddressDistrict = data.ResidentialAddressDistrict;
            request.ResidentialAddressStreet = data.ResidentialAddressStreet;
            request.RegisteredAddressCity = data.RegisteredAddressCity;
            request.RegisteredAddressDistrict = data.RegisteredAddressDistrict;
            request.RegisteredAddressStreet = data.RegisteredAddressStreet;
            request.Email = data.Email;
            request.OTPType = data.OTPType;
            request.ConfirmDate = data.ConfirmDate;

            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }

        public CRMResponseData UpdateStatusDisbursementTicket(string ticketGUID, string responseStatus)
        {
            string url = $"{CRMServiceURL}/UpdatedDisburseStatus";
            CRMDisbursementRequestData request = new CRMDisbursementRequestData();
            request.Id = ticketGUID;
            request.Status = responseStatus;

            string content = FunctionBase.Serialize(request);
            string response = Post(url, content);
            return FunctionBase.Deserialize<CRMResponseData>(response);
        }
    }
}