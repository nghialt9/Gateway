using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CheckExistCustomerFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            bool isLoan = FunctionBase.ConvertToBool(GetFieldValue(PluginFieldEnum.IsLoan));
            CustomerResponseData applicationData;

            if (isLoan)
            {
                if (FunctionBase.IsInvalidIdentityNumber(identityNumber))
                {
                    ResponseCode = ResponseEnum.BadRequest;
                    Description = DescriptionEnum.IdentityNumberValidate;
                    return;
                }
                applicationData = ApplicationBusiness.LoanApplicationDup(identityNumber);
            }
            else
            {
                if (FunctionBase.IsInvalidPhoneNumber(phoneNumber))
                {
                    ResponseCode = ResponseEnum.BadRequest;
                    Description = DescriptionEnum.PhoneValidate;
                    return;
                }

                CustomerAppBusiness.CheckExistCustomer(RequestID, phoneNumber, out applicationData);
            }

            ResponseCode = ResponseEnum.Success;
            Content = applicationData;
        }
    }
}
