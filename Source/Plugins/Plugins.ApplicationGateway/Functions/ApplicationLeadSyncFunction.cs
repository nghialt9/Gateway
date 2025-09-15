using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationLeadSyncFunction : MasterFunction
    {
        protected new LeadRequestData RequestContent;

        public override void Execute()
        {
            bool result = ApplicationBusiness.SaveLead(
                RequestContent.LeadUniqueID,
                RequestContent.ApplicationGUID, 
                RequestContent.LeadInfo);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}