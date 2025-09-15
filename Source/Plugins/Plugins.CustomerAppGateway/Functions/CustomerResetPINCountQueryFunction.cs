using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerResetPINCountQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string cardID = GetFieldValue(PluginFieldEnum.CardID);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            bool result = CMSBusiness.ResetPINCountQuery(
                RequestID,
                cardID,
                out PINCountQueryData cardData,
                out Description);
            if (result)
            {
                Content = cardData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}