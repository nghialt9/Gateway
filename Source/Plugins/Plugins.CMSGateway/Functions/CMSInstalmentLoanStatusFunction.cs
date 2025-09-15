using System.Collections.Generic;
using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSInstalmentLoanStatusFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(RequestFieldEnum.AccountNumber);
            string listTransactionRef = GetFieldValue(RequestFieldEnum.ListTransactionRef);

            bool result = InstalmentBusiness.GetCMSInstalmentLoanStatus(
                RequestID,
                listTransactionRef,
                accountNumber,
                out List<InstalmentLoanStatus> responseData,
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
