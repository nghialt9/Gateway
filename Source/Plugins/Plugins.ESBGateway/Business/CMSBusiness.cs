using System.Collections.Generic;

using Plugins.ESBGateway.Enums;
using Plugins.ESBGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ESBGateway.Business
{
    internal static class CMSBusiness
    {
        public static bool GetCIFNumber(
            string requestID, string phoneNumber,
            out string cifNumber)
        {
            bool result = GetCustomerByPhoneNumber(requestID, phoneNumber, out CustomerData customer);
            cifNumber = customer?.CIFNumber;
            return result;
        }

        public static bool GetCustomerByPhoneNumber(
            string requestID,
            string phoneNumber,
            out CustomerData customer)
        {
            Dictionary<string, string> request = new Dictionary<string, string>();
            request.Add(PluginFieldEnum.PhoneNumber, phoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerQuery;
            requestInfo.Data = FunctionBase.Serialize(request);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            customer = result ? FunctionBase.Deserialize<CustomerData>(responseInfo.Data) : null;
            return result;
        }
    }
}