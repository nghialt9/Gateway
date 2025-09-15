using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMTicketCreateCustomerFeedBackFunction : MasterFunction
    {
        public override void Execute()
        {
            string customerNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string extractedMonth = GetFieldValue(PluginFieldEnum.ExtractedMonth);
            bool isUpdate = FunctionBase.ToBoolean(GetFieldValue(PluginFieldEnum.IsUpdateTicket));

            if (FunctionBase.IsAllNullOrWhiteSpace(extractedMonth) && FunctionBase.IsAllNullOrWhiteSpace(customerNumber))
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }
            // truyen them address vao de update sang CRM
            if (CRMBusiness.QueryCustomerFeedBack(
                 Request.RequestID,
                 customerNumber,
                 extractedMonth,
                 isUpdate,
                 out Description))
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