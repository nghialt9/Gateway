using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CollectingVerifyFunction : MasterFunction
    {
        public override void Execute()
        {
            string loanApplicationID = GetFieldValue(PluginFieldEnum.LoanApplicationID);
            string schoolTaxCode = GetFieldValue(PluginFieldEnum.SchoolTaxCode);

            if (FunctionBase.IsNullOrWhiteSpace(loanApplicationID, schoolTaxCode))
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = $"LoanApplicationID, SchoolTaxCode is required!";
                return;
            }

            CollectingBusiness.Verify(loanApplicationID, schoolTaxCode, out ResponseCode, out Description);
        }
    }
}