using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models.Operation;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSWithDrawFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardNumber = GetFieldValue(RequestFieldEnum.CardNumber);
            int amount = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.Amount));
            bool result = CardBusiness.WithDraw(RequestID, cardNumber, amount, out string operId);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.BadRequest;
            Content = new { OperId = operId };
        }
    }
}