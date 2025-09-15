using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketCreateCustomerFeedBackSyncFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string outcome = GetFieldValue(PluginFieldEnum.OutCome);
            if (string.IsNullOrEmpty(accountNumber) || string.IsNullOrEmpty(outcome))
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            if (CRMBusiness.UpdateFeedBack(
                accountNumber,
                outcome, out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }



        }
    }
}