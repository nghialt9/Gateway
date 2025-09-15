using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCheckPINCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string pinOld = GetFieldValue(PluginFieldEnum.PINOld);

            if (FunctionBase.IsAllNullOrWhiteSpace(accountNumber,pinOld))
            {
                Description = "Invalid Account Number or Pin";
                return;
            }          
            
            //truyen accountNumber -> carrd query -> check status card (can test cac status goi check pin duoc) -> goi CMS tra ra true false
            bool result = CardBusiness.PINCheck(RequestID, Request.RawRequestID, accountNumber, pinOld, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}