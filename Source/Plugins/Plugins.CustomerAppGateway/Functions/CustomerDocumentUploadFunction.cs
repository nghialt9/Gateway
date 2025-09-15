using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerDocumentUploadFunction : MasterFunction
    {
        protected new ApplicationDocumentData RequestContent;

        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                RequestContent == null)
            {
                return;
            }

            bool result = ApplicationBusiness.Upload(
                RequestID, 
                customerProfile.UserID, 
                RequestContent, 
                out Description);

            if (result)
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
