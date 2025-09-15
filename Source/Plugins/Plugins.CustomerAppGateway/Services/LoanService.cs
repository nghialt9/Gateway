using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Services
{
    public class LoanService : MasterService
    {
        static LoanService()
        {
            WebServiceURL = PluginSetting.Get(PluginSettingEnum.WebServiceURL);
            WebServiceKey = PluginSetting.Get(PluginSettingEnum.WebServiceKey);
            ServiceURL = PluginSetting.Get(PluginSettingEnum.LoanServiceURL);
            SecretKey = PluginSetting.Get(PluginSettingEnum.LoanServiceKey);
        }

        public LoanService(string requestID) : base(requestID)
        {
            BasicAuthentication = null;
            SignatureSalt = null;
            IsLogMessage = true;
            Timeout = 60 * UnitEnum.Second;

            string token = FunctionBase.GetGUID();
            Headers.Add("Token", token);
            Headers.Add("Signature", CryptographyBase.Hash(token, SecretKey));
        }

        private static readonly string WebServiceURL;
        private static readonly string WebServiceKey;
        private static readonly string ServiceURL;
        private static readonly string SecretKey;

        public bool Save(ref LoanApplicationData application,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = string.Empty;
            responseMessage = string.Empty;

            string url = ServiceURL + "/api/customer/save-application";
            string content = FunctionBase.Serialize(application);

            string response = Post(url, content);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            if (result)
            {
                application = FunctionBase.Deserialize<LoanApplicationData>(response);
            }
            else
            {
                LoanResponseData responseContent = FunctionBase.Deserialize<LoanResponseData>(response);
                if (responseContent == null)
                {
                    return false;
                }

                responseCode = responseContent.Code;
                responseMessage = responseContent.Message;
            }

            return result;
        }

        public LoanApplicationData Query(string applicationGUID, string customerID)
        {
            if (string.IsNullOrWhiteSpace(applicationGUID))
            {
                applicationGUID = Guid.Empty.ToString();
            }

            string url = ServiceURL + $"/api/customer/get-application/{applicationGUID}?CusId={customerID}";
            string response = Post(url, string.Empty);

            return HttpStatusCode == HttpStatusCode.OK
                ? FunctionBase.Deserialize<LoanApplicationData>(response)
                : null;
        }

        public bool Finish(string applicationGUID, string DeviceID, out string message)
        {
            message = string.Empty;
            string url = ServiceURL + $"/api/customer/finish-application/{applicationGUID}";
            var data = new { DeviceID };
            string content = FunctionBase.Serialize(data);
            string response = Post(url, content);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            if (result == false)
            {
                LoanResponseData responseContent = FunctionBase.Deserialize<LoanResponseData>(response);
                message = responseContent?.Message;
            }

            return result;
        }

        public bool Submit(string applicationGUID, out string message)
        {
            message = string.Empty;
            string url = ServiceURL + $"/api/customer/submit-application/{applicationGUID}";
            string response = Post(url, string.Empty);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            if (result == false)
            {
                LoanResponseData responseContent = FunctionBase.Deserialize<LoanResponseData>(response);
                message = responseContent?.Message;
            }

            return result;
        }

        public bool UploadOld(LoanGroupDocumentData loanDocument)
        {
            string url = ServiceURL + $"/api/uploader/{loanDocument.ApplicationGUID}/cus-documents";

            NameValueCollection form = new NameValueCollection();
            form.Add("groupDocuments[0].Name", loanDocument.Name);
            form.Add("groupDocuments[0].DisplayName", loanDocument.DisplayName);
            form.Add("groupDocuments[0].Documents[0].Name", loanDocument.Name);
            form.Add("groupDocuments[0].Documents[0].DisplayName", loanDocument.DisplayName);
            form.Add("groupDocuments[0].MergeAllDocumentBeforeSend", "true");

            foreach (LoanDocumentData document in loanDocument.Documents)
            {
                for (int i = 0; i < document.Paths.Count; i++)
                {
                    LoanDocumentPathData image = document.Paths[i];
                    form.Add($"groupDocuments[0].Documents[0].FilesPath[{i}]", image.Path);
                }
            }

            List<string> parameters = new List<string>();
            foreach (string key in form.Keys)
            {
                parameters.Add($"{key}={form[key]}");
            }

            Put(url, string.Join("&", parameters), ContentEnum.FormUrlEncoded);
            return HttpStatusCode == HttpStatusCode.OK;
        }

        public bool Upload(LoanGroupDocumentData loanDocument, out string message, out LoanApplicationData responseContent)
        {
            message = string.Empty;
            string url = ServiceURL + $"/api/customer/upload-document/{loanDocument.ApplicationGUID}";
            string content = FunctionBase.Serialize(loanDocument);

            string response = Post(url, content);
            bool result = HttpStatusCode == HttpStatusCode.OK;

            if (result == false)
            {
                var loanResponseData = FunctionBase.Deserialize<LoanResponseData>(response);
                message = loanResponseData?.Message;
                responseContent = null;
                return result;
            }

            responseContent = FunctionBase.Deserialize<LoanApplicationData>(response);
            return result;
        }

        public bool Validate(
            string applicationGUID,
            string fullName,
            string phoneNumber,
            string identityNumber,
            string oldIdentityNumber,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = string.Empty;
            responseMessage = string.Empty;

            string url = ServiceURL + "/api/customer/check-pcb";

            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("ApplicationGUID", applicationGUID);
            parameters.Add("FullName", fullName);
            parameters.Add("PhoneNumber", phoneNumber);
            parameters.Add("IdentityCardNumber", identityNumber);
            parameters.Add("OldIdentityCardNumber", oldIdentityNumber);

            string content = FunctionBase.Serialize(parameters);

            string response = Post(url, content);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            if (result == false)
            {
                LoanResponseData responseContent = FunctionBase.Deserialize<LoanResponseData>(response);

                responseCode = responseContent?.Code;
                responseMessage = responseContent?.Message;
            }

            return result;
        }

        public bool UpdateStatus(string applicationGUID, string status, string note)
        {
            string url = ServiceURL + $"/api/customer/change-status/{applicationGUID}";

            Dictionary<string, string> requestDictionary = new Dictionary<string, string>();
            requestDictionary.Add("Status", status);
            requestDictionary.Add("Note", note);
            string json = FunctionBase.Serialize(requestDictionary);

            Post(url, json);
            return HttpStatusCode == HttpStatusCode.OK;
        }

        public bool CheckPCB(CheckPCBRequestData request,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = string.Empty;
            responseMessage = string.Empty;

            string url = ServiceURL + "/api/customer/check-pcb";
            string content = FunctionBase.Serialize(request);

            string response = Post(url, content);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            return result;
        }

        public bool WebPayment(PaymentData requestData, out string response)
        {
            string guidId = FunctionBase.GetGUID();
            string dateAt = FunctionBase.GetCurrentDateTime();
            Headers.Add("GuidID", guidId);
            Headers.Add("DateAt", dateAt);
            Headers.Add("HashCode", CryptographyBase.Hash(string.Concat(guidId, dateAt, WebServiceKey)));

            string content = FunctionBase.Serialize(new
            {
                requestData.Amount,
                CustomerName = requestData.FullName,
                AccountNo = requestData.AccountNumber
            });

            response = Post(WebServiceURL, content);

            return HttpStatusCode == HttpStatusCode.OK;
        }
    }
}