using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSInstalmentLoanDetailFunction : MasterFunction
    {
        public override void Execute()
        {
            string instalmentLoanId = GetFieldValue(RequestFieldEnum.InstalmentLoanId);
            string accountNumber = GetFieldValue(RequestFieldEnum.AccountNumber);

            bool result = InstalmentBusiness.GetCMSInstalmentLoanDetail(
                RequestID,
                instalmentLoanId,
                accountNumber,
                out InstalmentLoanDetail responseData,
                out string responseMessage);

            if (result)
            {
                Content = responseData;
                ResponseCode = ResponseEnum.Success;
                return;
            }

            if (!FunctionBase.IsAllNullOrWhiteSpace(responseMessage))
            {
                Description = responseMessage;
            }

            ResponseCode = ResponseEnum.NotFound;
        }
    }
}
