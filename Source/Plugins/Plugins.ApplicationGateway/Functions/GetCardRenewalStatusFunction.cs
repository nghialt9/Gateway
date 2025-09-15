using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models.Card;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class GetCardRenewalStatusFunction : MasterFunction
    {
        public override void Execute()
        {
            string customerNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            if (FunctionBase.IsAllNullOrWhiteSpace(customerNumber))
            {
                Description = "Invalid CIF Number";
                return;
            }
            CardRenewalData result = CardBusiness.GetCardRenewalStatus(RequestID, customerNumber);

            if (result == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                Description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                return;
            }

            Content = result;
            ResponseCode = ResponseEnum.Success;
        }
    }
}