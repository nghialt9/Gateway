using System.Collections.Generic;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.EContractGateway.Business
{
    public static class CMSBusiness
    {
        public static bool QueryCustomer(
            string requestID,
            string cifNumber,
            out CMSCustomerData card,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            card = result ? FunctionBase.Deserialize<CMSCustomerData>(responseInfo.Data) : null;
            return result;
        }
    }
}