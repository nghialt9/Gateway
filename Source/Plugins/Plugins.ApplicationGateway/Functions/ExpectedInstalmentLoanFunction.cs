using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ExpectedInstalmentLoanFunction : MasterFunction
    {
        public override void Execute()
        {
            bool isSimulate = FunctionBase.ConvertToBool(GetFieldValue("IsSimulate"));
            string pAccountNumber = GetFieldValue("AccountNumber");
            string pApplNumber = GetFieldValue("ApplNumber");

            string responseMessage = string.Empty;
            ExpectedLoanInformationResponseData responseData = new ExpectedLoanInformationResponseData();
            responseData.IsSimulate = isSimulate;
            bool result = false;

            if (isSimulate)
            {
                result = ApplicationBusiness.ExpectedLoanInformation(RequestID, pApplNumber, out responseMessage, ref responseData);
            }
            else
            {
                result = ApplicationBusiness.AccurateLoanInformation(RequestID, pAccountNumber, out responseMessage, ref responseData);
            }

            if (!result)
            {
                Description = responseMessage;
                ResponseCode = ResponseEnum.Error;
                return;
            }

            Content = responseData;
            ResponseCode = ResponseEnum.Success;
        }
    }
}