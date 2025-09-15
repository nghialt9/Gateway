using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerReplaceCardFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string cardID = GetFieldValue(PluginFieldEnum.CardID);
            string note = GetFieldValue(PluginFieldEnum.Note);
            string deliveryAddress = GetFieldValue(PluginFieldEnum.DeliveryAddress);
            bool isNewPIN = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsNewPIN));
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.MemNumber));
            string plasticType = GetFieldValue(PluginFieldEnum.PlasticType);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (memNumber <= 0)
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(deliveryAddress))
            {
                return;
            }

            bool result = CustomerServiceBusiness.ReplaceCard(
                RequestID,
                cardID,
                GetFieldValue(PluginFieldEnum.MemNumber),
                deliveryAddress,
                note,
                isNewPIN,
                customerProfile.CIFNumber,
                customerProfile.AccountNumber,
                plasticType,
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