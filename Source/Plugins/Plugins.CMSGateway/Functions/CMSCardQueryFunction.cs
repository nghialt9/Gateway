using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCardQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            bool isFullCardnumber = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsFullCardnumber));
            CardData card = CardBusiness.GetCardByAccountNumber(accountNumber);

            if (isFullCardnumber == false && card != null)
            {
                card.FullCardNumber = string.Empty;
            }

            if (card != null)
            {
                ResponseCode = ResponseEnum.Success;
                Content = card;
            }
        }
    }
}
