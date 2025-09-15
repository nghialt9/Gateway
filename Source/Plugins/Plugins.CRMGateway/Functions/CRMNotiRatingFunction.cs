using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMNotiRatingFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string title = GetFieldValue(PluginFieldEnum.Title);
            string content = GetFieldValue(PluginFieldEnum.Content);
            string callingID = GetFieldValue(PluginFieldEnum.ID);

            bool result = CRMCustomerServiceBusiness.SendNotificationRating(RequestID, cifNumber, title, content, callingID);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}