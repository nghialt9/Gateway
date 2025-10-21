using System.Collections.Generic;

using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CRMGateway.Business
{
    public static class EContractBusiness
    {
        public static bool QueryContract(
            string requestID, 
            string cifNumber,
            out EContractData contract)
        {
            contract = null;

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractQuery;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                contract = FunctionBase.Deserialize<EContractData>(responseInfo.Data);
            }

            return result;
        }

        public static bool UpdateContract(
            string requestID,
            string cifNumber,
            string ticketStatus,
            string note)
        {
            string status = ticketStatus == TicketStatusEnum.Done
                ? "Approve"
                : "Reject";

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.CIFNumber, cifNumber);
            dictionary.Add("Status", status);
            dictionary.Add("Reason", note);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractStatusUpdate;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}