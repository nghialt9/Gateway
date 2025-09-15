using System.Collections.Generic;

using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerTransactionSearchFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string dateFrom = GetFieldValue(PluginFieldEnum.DateFrom);
            string dateTo = GetFieldValue(PluginFieldEnum.DateTo);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }

            List<TransactionData> transactions =
                CMSBusiness.SearchTransactions(RequestID, accountNumber, dateFrom, dateTo);

            Content = transactions;
            ResponseCode = ResponseEnum.Success;
        }
    }
}
