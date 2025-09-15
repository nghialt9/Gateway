using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class PaymentBusiness
    {
        public static bool RequestPayment(
            string requestID,
            PaymentData requestData,
            out string responseData,
            out string responseCode)
        {
            new LoanService(requestID).WebPayment(requestData, out responseData);
            responseCode = ResponseEnum.Success;

            return true;
        }

        public static bool RequestPayment(
            string requestID, 
            string content,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "PaymentRuleValidate";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static List<PaymentHistoryData> HistoryPayment(
            string content,
            out string responseCode,
            out string description)
        {
            responseCode = ResponseEnum.Success;
            description = string.Empty;

            Random random = new Random();
            List<PaymentHistoryData> paymentHistoryDatas = new List<PaymentHistoryData>();

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = "PaymentHistory";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            if(responseInfo.ResponseCode == ResponseEnum.Success)
            {
                paymentHistoryDatas = JsonConvert.DeserializeObject<List<PaymentHistoryData>>(responseInfo.Data);
            }

            return paymentHistoryDatas;
        }
    }
}