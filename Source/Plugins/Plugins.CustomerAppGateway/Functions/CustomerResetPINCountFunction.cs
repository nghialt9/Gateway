using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerResetPINCountFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string cardID = GetFieldValue(PluginFieldEnum.CardID);
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.MemNumber));
            string note = GetFieldValue(PluginFieldEnum.Note);
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(cifNumber))
            {
                return;
            }

            if (memNumber <= 0)
            {
                return;
            }

            bool result = CustomerServiceBusiness.ResetPINCount(
                RequestID,
                cardID,
                GetFieldValue(PluginFieldEnum.MemNumber),
                customerProfile.CIFNumber,
                customerProfile.AccountNumber,
                note,
                out object outcome,
                out ResponseCode,
                out Description);
            if (result)
            {
                Content = outcome;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}