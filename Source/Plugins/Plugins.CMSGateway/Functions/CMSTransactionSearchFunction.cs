using System.Collections.Generic;

using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSTransactionSearchFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string dateFrom = GetFieldValue(PluginFieldEnum.DateFrom);
            string dateTo = GetFieldValue(PluginFieldEnum.DateTo);

            if (int.TryParse(dateFrom, out int dateFromResult) == false ||
                int.TryParse(dateTo, out int dateToResult) == false || 
                dateToResult < dateFromResult)
            {
                return;
            }

            List<TransactionData> result = TransactionBusiness.SearchTransactions(
                accountNumber, 
                dateFromResult.ToString(), 
                dateToResult.ToString());

            ResponseCode = ResponseEnum.Success;
            Content = result;
        }
    }
}
