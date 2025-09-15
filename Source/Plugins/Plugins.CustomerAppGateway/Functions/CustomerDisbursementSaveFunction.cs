using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerDisbursementSaveFunction : MasterFunction
    {
        protected new CustomerDisbursementRequestData RequestContent;
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                ResponseCode = ResponseEnum.Gone;
                return;
            }

            RequestContent.CIFNumber = customerProfile.CIFNumber;
            RequestContent.CustomerPhone = customerProfile.PhoneNumber;
            RequestContent.IdentityNumber = customerProfile.IdentityNumber;
            RequestContent.CustomerName = customerProfile.FullName;
            RequestContent.AccountNumber = customerProfile.AccountNumber;
            RequestContent.UserID = customerProfile.UserID;
            RequestContent.AccountID = customerProfile.AccountID.ToString();

            RequestContent.RequestID = RequestID;

            if (DisbursementBusiness.Save(
                RequestID,
                RequestContent,
                out ResponseCode,
                out Description,
                out CustomerDisbursementData disbursementData
                ))
            {
                Content = disbursementData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
