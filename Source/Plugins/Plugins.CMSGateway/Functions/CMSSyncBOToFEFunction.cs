using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSSyncBOToFEFunction : MasterFunction
    {
        public override void Execute()
        {
            string cardID = GetFieldValue(RequestFieldEnum.CardID);

            if (FunctionBase.IsDigit(cardID) == false)
            {
                return;
            }

            bool result = CardBusiness.SyncDataFromBOToFE(RequestID, cardID);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}