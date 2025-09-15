using System.Collections.Generic;

using Plugins.OTPGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.OTPGateway.Business
{
    public static class CustomerBusiness
    {
        public static bool QueryCustomer(
            string requestID,
            string customerInfo,
            out CustomerData customer,
            out string responseCode,
            out string description)
        {
            bool isPhoneNumber = customerInfo.Length == 10;

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(isPhoneNumber ? "PhoneNumber" : "AccountNumber", customerInfo);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "CMSCustomerQuery";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            customer = result ? FunctionBase.Deserialize<CustomerData>(responseInfo.Data) : null;
            return customer != null;
        }

        public static bool GetCustomer(
            string requestID,
            string customerInfo,
            out CustomerData customer)
        {
            return QueryCustomer(
                requestID, customerInfo,
                out customer, out _, out _);
        }
    }
}