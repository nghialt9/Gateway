using System.Collections.Generic;

using Plugins.CRMGateway.Enum;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CRMGateway.Business
{
    public static class CMSBusiness
    {
        public static bool UpdateCardStatus(string requestID, string cifNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.CardStatus, CardStatusEnum.NotActivate);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCardStatusUpdate;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}