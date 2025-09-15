using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;


namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerApplicationVerifyEmailFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            string email = GetFieldValue("Email");
            bool result = ApplicationBusiness.VerifyEmail(RequestID, email, customerProfile.UserID, out Description);

            if (result)
            {
                Content = Description;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }
        }
    }
}
