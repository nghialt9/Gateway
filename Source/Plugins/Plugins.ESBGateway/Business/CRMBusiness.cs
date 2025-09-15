using Plugins.ESBGateway.Enums;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System.Collections.Generic;

namespace Plugins.ESBGateway.Business
{
    public static class CRMBusiness
    {
        public static bool TicketDisbursementApprove(
            string requestID,
            string ticketGUID)
        {
            Dictionary<string, string> request = new Dictionary<string, string>();
            request.Add(PluginFieldEnum.DisbursementID, ticketGUID);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketDisbursementApprove;
            requestInfo.Data = FunctionBase.Serialize(request);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;

            return result;
        }
    }
}
