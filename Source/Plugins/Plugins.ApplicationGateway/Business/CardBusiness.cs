using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models.Card;
using Plugins.ApplicationGateway.Models.RequestModels;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Business
{
    public class CardBusiness
    {
        public static bool ChangeCardStatus(
            string requestID,
            string cardID,
            string cardStatus,
            string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.CardStatus, cardStatus);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSChangeCardStatus;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool ActivateCard(
    string requestID,
    string cardID,
    string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSActivateCard;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static CardRenewalData GetCardRenewalStatus(string requestID, string customerNumber)
        {
            return PortalModuleContext.GetCardRenewalData(requestID, customerNumber);
        }
    }
}