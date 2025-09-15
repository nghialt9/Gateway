using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.CMSGateway.Business
{
    public static class TransactionBusiness
    {
        public static List<TransactionData> SearchTransactions(
            string accountNumber,
            string dateFrom,
            string dateTo)
        {
            List<string> excludeTransactionTypes = new List<string>
            {
                TransactionTypeEnum.Fee
            };

            DateTime datetimeFrom = FunctionBase.GetDate(dateFrom);
            DateTime dateTimeTo = FunctionBase.GetDate(dateTo).AddDays(1).AddSeconds(-1);
            List<TransactionData> transactions =
                TransactionContext.SearchTransactions(accountNumber, datetimeFrom, dateTimeTo);

            transactions = transactions
                .Where(item => excludeTransactionTypes.Contains(item.TransactionType) == false)
                .ToList();

            Serialize(transactions);
            return transactions;
        }

        private static void Serialize(List<TransactionData> transactions)
        {
            foreach (TransactionData transaction in transactions)
            {
                if (string.IsNullOrEmpty(transaction.TransactionDescription))
                {
                    continue;
                }

                transaction.TransactionDescription = Regex
                    .Replace(transaction.TransactionDescription, @"\s+", " ")
                    .Trim();
            }
        }

        public static bool GetStatementTransactionList(
            string requestId,
            string accountNumber,
            string cardId,
            string yearMonth,
            out StatementTransactionData responseData,
            out string responseMessage)
        {
            responseData = null;
            responseMessage = string.Empty;
            try
            {
                responseData = TransactionContext.GetStatementTransactionListData(accountNumber,cardId, yearMonth);
                if (responseData == null)
                {
                    LogController.LogTrace(requestId, "GetCMSInstalmentLoanListData return null");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool GetStatementTransactionNonList(string requestId, string accountNumber, out List<TransactionData> responseData, out string responseMessage)
        {
            responseData = null;
            responseMessage = string.Empty;
            try
            {
                responseData = TransactionContext.GetStatementTransactionNonListData(accountNumber);
                if (responseData == null)
                {
                    LogController.LogTrace(requestId, "GetStatementTransactionNonListData return null");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }
    }
}