using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSActivateCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            bool result = CardBusiness.ActivateCard(RequestID, cardID, memNumber);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}