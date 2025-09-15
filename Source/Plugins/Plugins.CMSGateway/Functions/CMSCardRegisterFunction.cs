using System.Collections.Generic;
using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCardRegisterFunction : MasterFunction
    {
        protected new ApplicationData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                RequestContent.CIFNumber == 0)
            {
                return;
            }

            bool result = CardBusiness.RegisterCard(
                RequestID, 
                RequestContent, 
                out string cardId,
                out string cardNumber,
                out string accountNumber);

            if (result)
            {
                Dictionary<string, string> content = new Dictionary<string, string>();
                content.Add(PluginFieldEnum.CardId, cardId);
                content.Add(PluginFieldEnum.CardNumber, cardNumber);
                content.Add(PluginFieldEnum.AccountNumber, accountNumber);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}