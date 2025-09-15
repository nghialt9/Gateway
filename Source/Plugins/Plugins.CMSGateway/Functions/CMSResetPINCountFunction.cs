using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSResetPINCountFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (memNumber <= 0)
            {
                return;
            }

            if(CardBusiness.ResetPINCount(
                RequestID,
                cardID,
                memNumber))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}