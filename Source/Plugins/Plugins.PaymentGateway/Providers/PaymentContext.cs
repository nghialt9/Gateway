using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

using ConnectionEnum = Plugins.PaymentGateway.Enum.ConnectionEnum;

namespace Plugins.PaymentGateway.Providers
{
    public class PaymentContext : DataContext
    {
        public PaymentContext() : base(ConnectionEnum.PaymentGateway)
        {
        }

        public DbSet<TransactionRequestData> Transactions { get; set; }

        public static bool InsertTransactionRequest(TransactionRequestData transaction)
        {
            try
            {
                using (PaymentContext context = new PaymentContext())
                {
                    context.Transactions.Add(transaction);
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool UpdateTransactionRequest(TransactionRequestData transaction)
        {
            using (PaymentContext context = new PaymentContext())
            {
                TransactionRequestData source = context.Transactions
                    .FirstOrDefault(item =>
                        item.IsSettle == false &&
                        item.AccountNumber == transaction.AccountNumber &&
                        item.TransactionReference == transaction.TransactionReference &&
                        item.TransactionAmount == transaction.TransactionAmount);

                if (source == null)
                {
                    return false;
                }

                switch (source.StateCode)
                {
                    case StateCodeEnum.InProcess:
                        if (FunctionBase.IsInArray(
                            transaction.StateCode,
                            StateCodeEnum.Done, StateCodeEnum.Failure) == false)
                        {
                            return false;
                        }

                        source.StateCode = transaction.StateCode;
                        source.DateTimeModify = FunctionBase.GetDateTimeModify();

                        // Response PaymentService 
                        source.IsSettle = transaction.IsSettle;
                        source.SettleCode = transaction.SettleCode;
                        source.SettleDescription = transaction.SettleDescription;
                        source.TransactionStatus = transaction.TransactionStatus;
                        source.ResponseCode = transaction.ResponseCode;
                        source.ResponseDescription = transaction.ResponseDescription;
                        source.ResponseDateTime = transaction.ResponseDateTime;
                        break;

                    case StateCodeEnum.New:
                        if (FunctionBase.IsInArray(
                            transaction.StateCode,
                            StateCodeEnum.InProcess, StateCodeEnum.Failure) == false)
                        {
                            return false;
                        }

                        source.TransactionNo = transaction.TransactionNo;
                        source.TransactionMessage = transaction.TransactionMessage;
                        source.TransactionStatus = transaction.TransactionStatus;
                        source.TransactionType = transaction.TransactionType;
                        source.PaymentDate = transaction.PaymentDate;
                        source.BankTransactionNo = transaction.BankTransactionNo;

                        source.StateCode = transaction.StateCode;
                        source.DateTimeModify = FunctionBase.GetDateTimeModify();
                        break;

                    default:
                        return false;
                }

                context.SaveChanges();
                return true;
            }
        }

        public static TransactionRequestData GetTransactionRequest(string accountNumber, string transactionReference, string transactionType)
        {
            TransactionRequestData transaction;
            using (PaymentContext context = new PaymentContext())
            {
                transaction = context.Transactions
                    .FirstOrDefault(item => 
                        item.TransactionReference == transactionReference &&
                        item.AccountNumber == accountNumber &&
                        item.TransactionType == transactionType);
            }

            return transaction;
        }

        /// <summary>Gets the total transactions in current date start from 12AM.</summary>
        /// <param name="accountNumber">The account number.</param>
        public static int GetTotalTransactions(string accountNumber, string transactionType)
        {
            List<string> listStatus = new List<string>
            {
                StateCodeEnum.InProcess,
                StateCodeEnum.Done
            };

            int result;
            long datetimeStart = long.Parse(
                new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day)
                .ToString(PatternEnum.DateTime)
            );

            using (PaymentContext context = new PaymentContext())
            {
                result = context.Transactions.Count(item => 
                    item.AccountNumber == accountNumber &&
                    item.TransactionType == transactionType &&
                    item.DateTimeCreate >= datetimeStart &&
                    listStatus.Contains(item.StateCode));
            }

            return result;
        }

        public static bool IsAllowInitPayment(
            string accountNumber,
            string transactionType,
            int minutes,
            int limit,
            out long dateTimeCreate)
        {
            dateTimeCreate = 0;

            long limitTime = long.Parse(
                DateTime.Now
                    .AddMinutes(minutes * -1)
                    .ToString(PatternEnum.DateTime));

            using (PaymentContext context = new PaymentContext())
            {
                List<TransactionRequestData> source = context.Transactions
                    .Where(item =>
                        item.AccountNumber == accountNumber && 
                        item.StateCode == StateCodeEnum.New && 
                        item.TransactionType == transactionType &&
                        item.DateTimeCreate >= limitTime)
                    .ToList();

                if (source.Count < limit)
                {
                    return true;
                }

                dateTimeCreate = source.First().DateTimeCreate;
            }

            return false;
        }

        public static TransactionRequestData GetDisburments(
            string accountNumber,
            string transactionType,
            string terminalCode)
        {
            try
            {
                using (PaymentContext context = new PaymentContext())
                {
                    TransactionRequestData source = context.Transactions
                        .FirstOrDefault(item =>
                            item.AccountNumber == accountNumber &&
                            item.TransactionType == transactionType &&
                            item.TerminalCode == terminalCode);

                    return source;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }
    }
}