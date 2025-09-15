using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPINUpdateFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string pinOld = GetFieldValue(PluginFieldEnum.PINOld);
            string pinNew = GetFieldValue(PluginFieldEnum.PINNew);

            bool result = CardBusiness.UpdatePIN(
                RequestID,
                Request.RawRequestID,
                accountNumber, 
                pinOld, 
                pinNew,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
