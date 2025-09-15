using System;
using System.Collections.Generic;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Services
{
    public class BVBankService : MasterService
    {
        public static string ServiceURL = PluginSetting.Get(PluginSettingEnum.BVBankServiceURL);

        public BVBankService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }
       
        public bool Inquiry(InquiryRequest inquiryRequest, out InquiryResponse response)
        {
            response = new InquiryResponse();
            string url = $"{ServiceURL}/inquiry";

            try
            {
                string content = ConvertFormDataToString(inquiryRequest.ToDictionary());
                string responseData = Post(url, content, ContentEnum.FormUrlEncoded, "*/*");
                
                response = FunctionBase.Deserialize<InquiryResponse>(responseData);
                return HttpStatusCode.ToString() == "OK";
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool InquiryEscrow(InquiryEscrowAccountRequest inquiryEscrowAccountRequest, out InquiryEscrowAccountResponse response)
        {
            response = new InquiryEscrowAccountResponse();
            string url = $"{ServiceURL}/inquiryEscrowAccount";

            try
            {
                string content = ConvertFormDataToString(inquiryEscrowAccountRequest.ToDictionary());
                string responseData = Post(url, content, ContentEnum.FormUrlEncoded, "*/*");
                
                response = FunctionBase.Deserialize<InquiryEscrowAccountResponse>(responseData);
                return HttpStatusCode.ToString() == "OK";
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool FundTranfer(FundTransferRequest fundTransferRequest, out FundTransferResponse response)
        {
            response = new FundTransferResponse();
            string url = $"{ServiceURL}/fundTransfer";

            try
            {
                string content = ConvertFormDataToString(fundTransferRequest.ToDictionary());
                string responseData = Post(url, content, ContentEnum.FormUrlEncoded, "*/*");
                
                response = FunctionBase.Deserialize<FundTransferResponse>(responseData);
                return HttpStatusCode.ToString() == "OK";
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public bool StatusQuery(QueryStatusRequest queryStatusRequest, out QueryStatusResponse response)
        {
            response = new QueryStatusResponse();
            string url = $"{ServiceURL}/querystatus";

            try
            {
                string content = ConvertFormDataToString(queryStatusRequest.ToDictionary());
                string responseData = Post(url, content, ContentEnum.FormUrlEncoded, "*/*");
                
                response = FunctionBase.Deserialize<QueryStatusResponse>(responseData);
                return HttpStatusCode.ToString() == "OK";
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        private string ConvertFormDataToString(Dictionary<string, string> form)
        {
            List<string> parameters = new List<string>();
            foreach (string key in form.Keys)
            {
                parameters.Add($"{key}={form[key]}");
            }

            return string.Join("&", parameters);
        }
    }
}
