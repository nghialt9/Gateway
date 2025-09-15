using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class VerifyChipIDWithBCAFunction : MasterFunction
    {
        public override void Execute()
        {   
            string idNumber = GetFieldValue(PluginFieldEnum.IDNumber);
            string dob = GetFieldValue(PluginFieldEnum.DOB);
            string doe = GetFieldValue(PluginFieldEnum.DOE);
            string loanApplicationID = GetFieldValue(PluginFieldEnum.LoanApplicationID);
            string chipID = GetFieldValue(PluginFieldEnum.ChipID);

            if (FunctionBase.IsNullOrWhiteSpace(loanApplicationID) && 
                (FunctionBase.IsNullOrWhiteSpace(idNumber) || FunctionBase.IsAllNullOrWhiteSpace(dob) || FunctionBase.IsNullOrWhiteSpace(doe) || FunctionBase.IsNullOrWhiteSpace(chipID)))
            {
                return;
            }

            bool result = ChipBusiness.VerifyChipWithBCA(
                RequestID,
                idNumber,
                dob,
                doe,
                chipID,
                loanApplicationID,
                out VerifyChipResponseData dataResponse,
                out _,
                out string responseMessage);

            if (result)
            {
                Content = dataResponse;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                Description = responseMessage;
            }
        }
    }
}