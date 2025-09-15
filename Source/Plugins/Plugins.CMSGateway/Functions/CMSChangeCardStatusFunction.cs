using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSChangeCardStatusFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);
            string cardStatus = GetFieldValue(RequestFieldEnum.CardStatus);
            int memNumber = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.MemNumber));

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            if (FunctionBase.IsNullOrWhiteSpace(cardStatus))
            {
                return;
            }

            bool result = CardBusiness.ChangeCardStatus(RequestID, cardID, cardStatus, memNumber);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}