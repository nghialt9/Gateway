using System.Collections.Generic;

using Plugins.ESBGateway.Enums;
using Plugins.ESBGateway.Models;
using Plugins.ESBGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ESBGateway.Business
{
    internal static class EContractBusiness
    {
        public static bool QueryContract(
            string requestID,
            string cifNumber,
            out EContractData contract)
        {
            Dictionary<string, object> content = new Dictionary<string, object>();
            content.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractQuery;
            requestInfo.Data = FunctionBase.Serialize(content);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            contract = result ? FunctionBase.Deserialize<EContractData>(responseInfo.Data) : null;
            return result;
        }

        public static EContractCustomerData GetCustomerByCifNumber(string cifNumber)
        {
            return EContractContext.QueryCustomer(cifNumber);
        }
    }
}