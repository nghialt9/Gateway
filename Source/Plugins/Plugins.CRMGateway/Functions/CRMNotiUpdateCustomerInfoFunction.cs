using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMNotiUpdateCustomerInfoFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string title = GetFieldValue(PluginFieldEnum.Title);
            string content = GetFieldValue(PluginFieldEnum.Content);
            string note = GetFieldValue(PluginFieldEnum.Notes);
            string crmStatus = GetFieldValue(PluginFieldEnum.OutCome);
            string callingID = GetFieldValue(PluginFieldEnum.ID);

            bool result = CRMCustomerServiceBusiness.SendNotificationUpdateCustomerInfo(RequestID, cifNumber, title, content, callingID, note, crmStatus);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}