using System.Collections.Generic;

using Plugins.EContractGateway.Enum;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.EContractGateway.Business
{
    public static class CRMBusiness
    {
        public static bool ResetTicket(string requestID, string cifNumber)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.Function = FunctionAPIEnum.CRMTicketReset;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}