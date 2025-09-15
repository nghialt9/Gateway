using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSStatementTransactionListFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(RequestFieldEnum.AccountNumber);
            string cardId = GetFieldValue(RequestFieldEnum.CardId);
            string yearMonth = GetFieldValue(RequestFieldEnum.YearMonth);
            bool result = TransactionBusiness.GetStatementTransactionList(
                RequestID,
                accountNumber,
                cardId,
                yearMonth,
                out StatementTransactionData responseData,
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
