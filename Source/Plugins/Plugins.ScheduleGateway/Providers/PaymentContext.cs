using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ScheduleGateway.Providers
{
    public class PaymentContext : DataContext
    {
        static PaymentContext()
        {
        }

        private PaymentContext() : base(Enum.ConnectionEnum.Payment, DataProviderEnum.SqlServer)
        {
            this.Database.CommandTimeout = 300;
        }

        private static readonly string ScriptInsertSMSPostFee = @"
                INSERT INTO [dbo].[SMSPostFee]
		        (
			        [AccountNumber],
			        [PhoneNumber],
			        [DailyTAD],
			        [InvoiceDate],
			        [NextInvoiceDate],
			        [DateTimeCreate]
		        )
		        VALUES {0}";

        private static readonly string ScriptDeleteSMSPostFee = @"
                DELETE [dbo].[SMSPostFee] where DateTimeCreate = @DateTimeCreate";

        private static readonly string ScriptDeleteCMFPostFee = @"
                DELETE [dbo].[CMFPostFeeData] where DateTimeCreate = @DateTimeCreate";

        private static readonly string ScriptInsertCMFPostFee = @"
                INSERT INTO [dbo].[CMFPostFeeData]
		        (
			        [AccountNumber],
			        [PhoneNumber],
			        [DailyTAD],
			        [InvoiceDate],
			        [NextInvoiceDate],
                    [ProductID],
                    [CreditLimit],
                    [DateTimeCreate]
		        )
		        VALUES {0}";

        public static bool InsertDataToSMSPostFee(List<PostFeeSMSData> items)
        {
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                string value = "('{0}', '{1}', {2}, '{3}', '{4}', {5})";
                List<string> script = new List<string>();

                foreach (PostFeeSMSData item in items)
                {
                    string store = string.Format(value, item.ACCOUNT_NUMBER, item.PHONE_NUMBER, item.DAILY_TAD,
                        item.INVOICE_DATE ?? null, item.NEXT_INVOICE_DATE ?? null, dateCreate);

                    script.Add(store);
                }

                string sql = string.Format(ScriptInsertSMSPostFee, string.Join(",", script));

                using (PaymentContext context = new PaymentContext())
                { 
                    context.Database.ExecuteSqlCommand(sql);
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Insert Data To SMSPostFee error:" + exception);
                return false;
            }
        }

        public static bool DeleteDataFromSMSPostFee()
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date))));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptDeleteSMSPostFee, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Delete Data From SMSPostFee error:" + exception);
                return false;
            }
        }

        public static bool InsertDataToCMFPostFee(List<CMFFeeData> items)
        {
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                string value = "('{0}', '{1}', {2}, '{3}', '{4}', {5}, '{6}',{7})";

                List<string> script = new List<string>();

                foreach (CMFFeeData item in items)
                {
                    string store = string.Format(value, item.AccountNumber, item.PhoneNumber, item.DailyTAD,
                        item.InvoiceDate ?? null, item.NextInvoiceDate ?? null, item.ProductID, item.CreditLimit,dateCreate);

                    script.Add(store);
                }

                string sql = string.Format(ScriptInsertCMFPostFee, string.Join(",", script));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(sql);
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Insert Data To CMFPostFee error:" + exception);
                return false;
            }
        }

        public static bool DeleteDataFromCMFPostFee()
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date))));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptDeleteCMFPostFee, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Delete Data From CMFPostFee error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptInsertAccountChange = @"
            INSERT INTO [dbo].[AccountChange]
            (
                [UserId],
                [AccountNumber],
                [Version],
                [ChangeType],
                [UserStatus],
                [TotalCreditAmount],
                [AvailableCreditAmount],
                [UsedCreditAmount],
                [FreezeCreditAmount],
                [OverpaidBalanceAmount],
                [Currency],
                [DateImport],
                [DateTimeCreate],
                [DateTimeModify]
            )
            VALUES {0}";

        /// <summary>
        /// Insert theo batch script
        /// </summary>
        /// <param name="items"></param>
        /// <param name="batchSize"></param>
        /// <returns></returns>
        public static bool InsertAccountChangesInBatch(List<AccountChangeData> items, int batchSize = 200)
        {
            try
            {
                int total = items.Count;
                int processed = 0;

                while (processed < total)
                {
                    List<AccountChangeData> batch = items.Skip(processed).Take(batchSize).ToList();
                    processed += batch.Count;

                    string valueFormat = "('{0}', '{1}', {2}, '{3}', '{4}', {5}, {6}, {7}, {8}, {9}, '{10}', {11}, {12}, {13})";
                    List<string> values = new List<string>();
                    long now = FunctionBase.GetDateTimeModify();
                    int dateImport = FunctionBase.ConvertToInteger(FunctionBase.GetCurrentDate());
                    foreach (AccountChangeData item in batch)
                    {
                        string row = string.Format(valueFormat,
                            item.UserId?.Replace("'", "''"),         // escape nếu có dấu nháy
                            item.AccountNumber,
                            item.Version,
                            item.ChangeType?.Replace("'", "''"),
                            item.UserStatus?.Replace("'", "''"),
                            item.TotalCreditAmount,
                            item.AvailableCreditAmount,
                            item.UsedCreditAmount,
                            item.FreezeCreditAmount,
                            item.OverpaidBalanceAmount,
                            item.Currency?.Replace("'", "''"),
                            dateImport,
                            now,
                            now
                        );

                        values.Add(row);
                    }

                    string sql = string.Format(ScriptInsertAccountChange, string.Join(",", values));

                    using (var context = new PaymentContext())
                    {
                        context.Database.ExecuteSqlCommand(sql);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError("InsertAccountChangesInBatch error: " + ex);
                return false;
            }
        }

        /// <summary>
        /// Insert theo SqlBulkCopy 
        /// </summary>
        /// <param name="items"></param>
        /// <param name="batchSize"></param>
        public static bool BulkInsertAccountChange(List<AccountChangeData> items, int batchSize = 5000)
        {
            if (items == null || items.Count == 0) return false;

            using (PaymentContext context = new PaymentContext())
            {
                SqlConnection conn = (SqlConnection)context.Database.Connection;
                bool openedHere = false;

                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    openedHere = true;
                }

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlBulkCopy bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints, tran))
                        {
                            bulk.DestinationTableName = "[dbo].[AccountChange]";
                            bulk.BatchSize = batchSize;

                            // Map 13 cột
                            bulk.ColumnMappings.Add("UserId", "UserId");
                            bulk.ColumnMappings.Add("AccountNumber", "AccountNumber");
                            bulk.ColumnMappings.Add("Version", "Version");
                            bulk.ColumnMappings.Add("ChangeType", "ChangeType");
                            bulk.ColumnMappings.Add("UserStatus", "UserStatus");
                            bulk.ColumnMappings.Add("TotalCreditAmount", "TotalCreditAmount");
                            bulk.ColumnMappings.Add("AvailableCreditAmount", "AvailableCreditAmount");
                            bulk.ColumnMappings.Add("UsedCreditAmount", "UsedCreditAmount");
                            bulk.ColumnMappings.Add("FreezeCreditAmount", "FreezeCreditAmount");
                            bulk.ColumnMappings.Add("OverpaidBalanceAmount", "OverpaidBalanceAmount");
                            bulk.ColumnMappings.Add("Currency", "Currency");
                            bulk.ColumnMappings.Add("DateImport", "DateImport");
                            bulk.ColumnMappings.Add("DateTimeCreate", "DateTimeCreate");
                            bulk.ColumnMappings.Add("DateTimeModify", "DateTimeModify");

                            using (DataTable dt = BuildDataTable(items))
                            {
                                bulk.WriteToServer(dt);
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
                    finally
                    {
                        if (openedHere) conn.Close();
                    }
                }
            }
        }

        private static DataTable BuildDataTable(List<AccountChangeData> rows)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("UserId", typeof(string));
            dt.Columns.Add("AccountNumber", typeof(string));
            dt.Columns.Add("Version", typeof(long));
            dt.Columns.Add("ChangeType", typeof(string));
            dt.Columns.Add("UserStatus", typeof(string));
            dt.Columns.Add("TotalCreditAmount", typeof(decimal));
            dt.Columns.Add("AvailableCreditAmount", typeof(decimal));
            dt.Columns.Add("UsedCreditAmount", typeof(decimal));
            dt.Columns.Add("FreezeCreditAmount", typeof(decimal));
            dt.Columns.Add("OverpaidBalanceAmount", typeof(decimal));
            dt.Columns.Add("Currency", typeof(string));
            dt.Columns.Add("DateImport", typeof(int));
            dt.Columns.Add("DateTimeCreate", typeof(long));
            dt.Columns.Add("DateTimeModify", typeof(long));
            long now = FunctionBase.GetDateTimeModify();
            int dateImport = FunctionBase.ConvertToInteger(FunctionBase.GetCurrentDate());
            foreach (AccountChangeData r in rows)
            {
                dt.Rows.Add(r.UserId, r.AccountNumber, r.Version, r.ChangeType, r.UserStatus,
                            r.TotalCreditAmount, r.AvailableCreditAmount, r.UsedCreditAmount,
                            r.FreezeCreditAmount, r.OverpaidBalanceAmount, r.Currency,
                            dateImport, now, now);
            }

            return dt;
        }

        private static string SqlGetAccountChange = @"
            BEGIN TRANSACTION;
            BEGIN TRY
                DECLARE @Picked TABLE
                (
                    UserId VARCHAR(50),
                    AccountNumber VARCHAR(10),
                    [Version] BIGINT,
                    ChangeType VARCHAR(50),
                    UserStatus VARCHAR(10),
                    TotalCreditAmount DECIMAL(18,0),
                    AvailableCreditAmount DECIMAL(18,0),
                    UsedCreditAmount DECIMAL(18,0),
                    FreezeCreditAmount DECIMAL(18,0),
                    OverpaidBalanceAmount DECIMAL(18,0),
                    Currency VARCHAR(5)
                );

                DECLARE @Now BIGINT = CONVERT(BIGINT, CONVERT(VARCHAR(8), GETDATE(), 112) 
                                                + REPLACE(CONVERT(VARCHAR(8), GETDATE(), 114), ':', ''));

                ;WITH cte AS
                (
                    SELECT TOP (@TopN)
                            AC.AccountChangeId
                    FROM dbo.AccountChange AS AC WITH (ROWLOCK, UPDLOCK, READPAST)
                    WHERE AC.IsNotify = 0
                        AND AC.DateImport = @DateImport
                    ORDER BY AC.AccountChangeId
                )
                UPDATE AC
                    SET AC.IsNotify = 1,
                        AC.DateTimeModify = @Now
                    OUTPUT inserted.UserId,
                            inserted.AccountNumber,
                            inserted.Version,
                            inserted.ChangeType,
                            inserted.UserStatus,
                            inserted.TotalCreditAmount,
                            inserted.AvailableCreditAmount,
                            inserted.UsedCreditAmount,
                            inserted.FreezeCreditAmount,
                            inserted.OverpaidBalanceAmount,
                            inserted.Currency
                    INTO @Picked
                    FROM dbo.AccountChange AS AC
                    INNER JOIN cte ON cte.AccountChangeId = AC.AccountChangeId;

                SELECT * FROM @Picked;

                COMMIT TRANSACTION;
                SELECT @Result = 1;
            END TRY
            BEGIN CATCH
                ROLLBACK TRANSACTION;
                SELECT @Result = -1;
            END CATCH;
        ";

        public static List<AccountChangeData> GetAccountChanges(int dateImport, int records = 200)
        {
            List<AccountChangeData> result;

            List<object> parameters = new List<object>();
            SqlParameter outParameter = new SqlParameter();
            outParameter.ParameterName = "Result";
            outParameter.SqlDbType = SqlDbType.Int;
            outParameter.Direction = ParameterDirection.Output;

            parameters.Add(new SqlParameter("DateImport", dateImport));
            parameters.Add(new SqlParameter("TopN", records));
            parameters.Add(outParameter);

            using (PaymentContext context = new PaymentContext())
            {
                result = context.Database
                    .SqlQuery<AccountChangeData>(SqlGetAccountChange, parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        /// <summary>
        /// Insert theo SqlBulkCopy 
        /// </summary>
        /// <param name="items"></param>
        /// <param name="batchSize"></param>
        public static bool BulkInsertPostFeeTTS(List<TTSPostFeeData> items, int batchSize = 5000)
        {
            if (items == null || items.Count == 0) return false;

            using (PaymentContext context = new PaymentContext())
            {
                SqlConnection conn = (SqlConnection)context.Database.Connection;
                bool openedHere = false;

                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                    openedHere = true;
                }

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlBulkCopy bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.CheckConstraints, tran))
                        {
                            bulk.DestinationTableName = "[dbo].[TTSPostFee]";
                            bulk.BatchSize = batchSize;

                            // Map 13 cột
                            bulk.ColumnMappings.Add("AccountNumber", "AccountNumber");
                            bulk.ColumnMappings.Add("FeeAmount", "FeeAmount");
                            bulk.ColumnMappings.Add("RequestId", "RequestId");
                            bulk.ColumnMappings.Add("SubRequestId", "SubRequestId");
                            bulk.ColumnMappings.Add("UserId", "UserId");
                            bulk.ColumnMappings.Add("Tenor", "Tenor");
                            bulk.ColumnMappings.Add("TotalAmount", "TotalAmount");
                            bulk.ColumnMappings.Add("AmountCaptured", "AmountCaptured");
                            bulk.ColumnMappings.Add("AmountRefunded", "AmountRefunded");
                            bulk.ColumnMappings.Add("DateImport", "DateImport");
                            bulk.ColumnMappings.Add("DateTimeCreate", "DateTimeCreate");
                            bulk.ColumnMappings.Add("DateTimeModify", "DateTimeModify");
                            bulk.ColumnMappings.Add("IsPost", "IsPost");
                            bulk.ColumnMappings.Add("Status", "Status");

                            using (DataTable dt = BuildDataTableTTS(items))
                            {
                                bulk.WriteToServer(dt);
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
                    finally
                    {
                        if (openedHere) conn.Close();
                    }
                }
            }
        }

        private static DataTable BuildDataTableTTS(List<TTSPostFeeData> rows)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("AccountNumber", typeof(string));
            dt.Columns.Add("FeeAmount", typeof(int));
            dt.Columns.Add("RequestId", typeof(string));
            dt.Columns.Add("SubRequestId", typeof(string));
            dt.Columns.Add("UserId", typeof(string));
            dt.Columns.Add("Tenor", typeof(byte));
            dt.Columns.Add("TotalAmount", typeof(int));
            dt.Columns.Add("AmountCaptured", typeof(int));
            dt.Columns.Add("AmountRefunded", typeof(int));
            dt.Columns.Add("DateImport", typeof(int));
            dt.Columns.Add("DateTimeCreate", typeof(long));
            dt.Columns.Add("DateTimeModify", typeof(long));
            dt.Columns.Add("IsPost", typeof(bool));
            dt.Columns.Add("Status", typeof(string));
            long now = FunctionBase.GetDateTimeModify();
            int dateImport = FunctionBase.ConvertToInteger(FunctionBase.GetCurrentDate());
            foreach (TTSPostFeeData r in rows)
            {
                dt.Rows.Add(r.AccountNumber, r.FeeAmount, r.RequestId, r.SubRequestId,
                            r.UserId, r.Tenor, r.TotalAmount, r.AmountCaptured, r.AmountRefunded,
                            dateImport, now, now, 0, "New");
            }

            return dt;
        }
    }
}