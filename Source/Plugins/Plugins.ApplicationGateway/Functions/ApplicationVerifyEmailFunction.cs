using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationVerifyEmailFunction : MasterFunction
    {

        public override void Execute()
        {
            string email = GetFieldValue(PluginFieldEnum.Email);
            string loanApplicationID = GetFieldValue(PluginFieldEnum.LoanApplicationID);


            if (FunctionBase.IsNullOrWhiteSpace(email))
            {
                Description = "Email không hợp lệ";
                return;
            }

            bool result = CustomerAppBusiness.VerifyEmail(RequestID, email, loanApplicationID, out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
