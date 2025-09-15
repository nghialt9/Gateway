using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

using ConnectionEnum = Plugins.PaymentGateway.Enum.ConnectionEnum;

namespace Plugins.PaymentGateway.Providers
{
    public class ESBContext : DataContext
    {
        public static decimal TransactionFee;
        public ESBContext() : base(ConnectionEnum.ESB)
        {
        }

        public DbSet<TransactionFileData> TransactionFiles { get; set; }
        public DbSet<TransactionFileRecordsData> TransactionFileRecords { get; set; }


        private static readonly string SqlQueryTransactionAmount = @"
            SELECT 
               TotalTransactions = Count(*),
               TotalAmount = IsNull(Sum(TransactionAmount), 0)
            FROM
            (
                SELECT
                    Vendor = VENDOR,
                    AccountNumber = ACC_NO,
                    TransactionID = SOURCE_TRAN_REF,
                    TransactionAmount = AMOUNT
                FROM 
                   dbo.PMNT_TXN_POST With(NoLock)
                WHERE 
                   TXN_TYPE = 'TRA'
                   AND ERR_CODE = '00'               
                   AND POST_DT >= @DateTime
                   AND ACC_NO = @AccountNumber

                UNION

                SELECT 
                    Vendor = VENDOR, 
                    AccountNumber = ACC_NO, 
                    TransactionID = SOURCE_TRAN_REF, 
                    TransactionAmount = AMOUNT
                FROM 
                    [dbo].[PMNT_TXN_REQ] With(NoLock)
                WHERE 
                    TXN_TYPE = 'TRA'
                    AND REQ_DT >= @DateTime
                    AND ACC_NO = @AccountNumber
            ) Result;
        ";

        public static TransactionSummaryData GetTransactionSummary(string accountNumber, int hourRange)
        {
            TransactionSummaryData result;
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("AccountNumber", accountNumber));
            parameters.Add(new SqlParameter("DateTime", DateTime.Now.AddHours(hourRange * -1)));

            using (ESBContext context = new ESBContext())
            {
                result = context.Database.SqlQuery<TransactionSummaryData>(
                    SqlQueryTransactionAmount,
                    parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }


        #region OFFLINE TRANSACTIONS

        private const string ScriptInsertOfflineTransaction = @"
            Execute [dbo].[InsertOfflineTransaction]
		        @AccountNumber = '{0}',
                @DueDate = '{1}',
		        @CustomerName = N'{2}',
		        @TransactionReference = '{3}',
                @TransactionType = '{4}',
		        @TransactionAmount = {5},
		        @TransactionFee = {6},
		        @TransactionTotalAmount = {7},		        
		        @TransactionDate = '{8}',
		        @TransactionDateTime = '{9}',
		        @CurrencyCode = '{10}',
                @PartnerCode = '{11}',
		        @TerminalCode = '{12}',
                @DateTimeOriginal = '{13}',
                @PaymentMode = '{14}',
                @AccountFasmoNumber = '{15}',
                @FasmoTotalAmountDue = '{16}',

		        @IsConfirm = @IsConfirm,
		        @CurrentDateTime = @CurrentDateTime,		        
		        @FileID = @FileID,
                @ImportedID = @ImportedID
        ";

        /// <summary>
        /// Insert by Business Transactions 
        /// </summary>
        /// <param name="transactions">List transaction to insert</param>
        /// <param name="fileID"></param>
        /// <param name="importedID"></param>
        /// <param name="isConfirm">confirm transaction flag</param>
        /// <param name="isNoCharge">by pass fee if file sent T+1 day of T day</param>
        /// <returns></returns>
        public static bool InsertOfflineTransactions(
            List<TransactionFileRecordsData> transactions,
            long fileID,
            long importedID,
            bool isConfirm = false,
            bool isNoCharge = false)
        {
            TransactionFee = ODSContext.GetFeeInfo(transactions[0].PartnerCode).Fee;
            if (isNoCharge)
            {
                TransactionFee = 0;
            }

            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("IsConfirm", isConfirm));
            parameters.Add(new SqlParameter("CurrentDateTime", FunctionBase.GetDateTimeModify()));
            parameters.Add(new SqlParameter("FileID", fileID));
            parameters.Add(new SqlParameter("ImportedID", importedID));

            using (ESBContext context = new ESBContext())
            {
                string sqlCommand = string.Empty;

                int index = 0;
                foreach (TransactionFileRecordsData transaction in transactions)
                {
                    PaymentData paymentData = QueryBalance(transaction.AccountNumber);
                    decimal totalAmount = transaction.TransactionAmount - TransactionFee;
                    ++index;
                    try
                    {
                        sqlCommand += string.Format(ScriptInsertOfflineTransaction,
                            transaction.AccountNumber,
                            transaction.DueDate,
                            (transaction.CustomerName + string.Empty).Replace("'", string.Empty),
                            transaction.TransactionReference,
                            transaction.TransactionType,
                            transaction.TransactionAmount,
                            TransactionFee,
                            totalAmount,
                            transaction.TransactionDate,
                            transaction.TransactionDateTime,
                            transaction.CurrencyCode,
                            transaction.PartnerCode,
                            transaction.TerminalCode,
                            transaction.DateTimeOriginal,
                            transaction.PaymentMode,
                            paymentData?.AccountFasmoNumber,
                            paymentData?.FasmoTotalAmountDue);

                        //execute per 100 command and last of record
                        if (index % 100 == 0 || index == transactions.Count)
                        {
                            context.Database.ExecuteSqlCommand(sqlCommand, parameters.ToArray());
                            sqlCommand = string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogController.LogError("Insert error:" + ex);
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Insert Transaction File to log
        /// </summary>
        /// <param name="transactionFile"></param>
        /// <returns></returns>
        public static bool InsertTransactionFile(TransactionFileData transactionFile)
        {
            using (ESBContext context = new ESBContext())
            {
                context.TransactionFiles.Add(transactionFile);
                context.SaveChanges();

                return true;
            }
        }

        /// <summary>
        /// Determines whether [is import transaction file] [the specified file name].
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="source">The source.</param>
        /// <param name="importedID">The imported identifier.</param>
        /// <returns><c>true</c> if [is import transaction file] [the specified file name]; otherwise, <c>false</c>.</returns>
        public static bool IsImportTransactionFile(string source, string fileName, out long importedID)
        {
            importedID = 0;

            using (ESBContext context = new ESBContext())
            {
                TransactionFileData result = context.TransactionFiles
                    .FirstOrDefault(x =>
                        x.FileName == fileName &&
                        x.Source == source);

                if (result == null)
                {
                    return false;
                }

                importedID = result.FileID;
                return result.IsDisable == false;
            }
        }

        #endregion

        #region ESB TRANSACTIONS

        private const string ScriptProcessTransactions = @"
            Execute dbo.ProcessTransactions
                @CurrentDateTime = @CurrentDateTime,
                @TotalRecords = @TotalRecords OutPut
        ";

        public static bool ProcessTransactions(out long totalRecords)
        {
            try
            {
                SqlParameter outTotalRecords = new SqlParameter();
                outTotalRecords.ParameterName = "TotalRecords";
                outTotalRecords.SqlDbType = SqlDbType.BigInt;
                outTotalRecords.Direction = ParameterDirection.Output;

                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("CurrentDateTime", DateTime.Now.ToString("yyyyMMddHHmm")));
                parameters.Add(outTotalRecords);

                using (ESBContext context = new ESBContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptProcessTransactions, parameters.ToArray());
                }

                long.TryParse(outTotalRecords.Value.ToString(), out totalRecords);
                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);

                totalRecords = 0;
                return false;
            }
        }

        private static PaymentData QueryBalance(string accountNumber)
        {
            string result = ODSContext.QueryBalance(accountNumber);
            PaymentData payment = FunctionBase.Deserialize<PaymentData>(result);
            return payment.ResponseCode == "00" ? payment : null;
        }

        #endregion
    }
}