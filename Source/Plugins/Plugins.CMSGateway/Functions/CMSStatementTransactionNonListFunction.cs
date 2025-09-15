using System.Collections.Generic;
using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSStatementTransactionNonListFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(RequestFieldEnum.AccountNumber);
            bool result = TransactionBusiness.GetStatementTransactionNonList(
                RequestID,
                accountNumber,
                out List<TransactionData> responseData,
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
