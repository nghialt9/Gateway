using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMNotiReplaceCardFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string title = GetFieldValue(PluginFieldEnum.Title);
            string content = GetFieldValue(PluginFieldEnum.Content);

            bool result = CRMCustomerServiceBusiness.SendNotificationReplaceCard(RequestID, cifNumber, title, content);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}