using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;


namespace Plugins.CMSGateway.Providers
{
    public class PaymentContext : DataContext
    {
        static PaymentContext()
        {
        }

        public DbSet<InstalmentLoanData> InstalmentLoans { get; set; }
        public DbSet<InstalmentLoanDetailData> InstalmentLoanDetails { get; set; }
        public DbSet<PaymentPlanData> PaymentPlans { get; set; }
        public DbSet<PaymentPlanRefundData> PaymentPlanRefunds { get; set; }

        private PaymentContext() : base(Enum.ConnectionEnum.Payment, DataProviderEnum.SqlServer)
        {
            this.Database.CommandTimeout = 300;
        }

        private static readonly string ScriptGetSMSPostFee = @"
                Declare @AccountNumber As Table ( AccountNumber varchar(10) );

                Insert Into @AccountNumber
                Select Top (@TotalRecords) AccountNumber From SMSPostFee
                Where DateTimeCreate = @DateTimeCreate
                And IsPost = 0
                And OperId is null 

                Update SMSPostFee Set IsPost = 1
                Where AccountNumber In (Select AccountNumber From @AccountNumber)

                Select AccountNumber From @AccountNumber";

        private static readonly string ScriptUpdateSMSPostFeeByAccountNumber = @"
                Update SMSPostFee Set IsPost = @IsPost, OperId = @OperId
                Where AccountNumber = @AccountNumber
                And DateTimeCreate = @DateTimeCreate
                And IsPost = 1";

        private static readonly string ScriptGetCMFPostFee = @"
                Declare @Table As Table ( AccountNumber varchar(10),CreditLimit int);

                Insert Into @Table
                Select Top (@TotalRecords) AccountNumber,CreditLimit From CMFPostFeeData
                Where DateTimeCreate = @DateTimeCreate
                And IsPost = 0
                And OperId is null 

                Update CMFPostFeeData Set IsPost = 1
                Where AccountNumber In (Select AccountNumber From @Table)

                Select AccountNumber,CreditLimit From @Table";

        private static readonly string ScriptUpdateCMFPostFeeByAccountNumber = @"
                Update CMFPostFeeData Set IsPost = @IsPost, OperId = @OperId
                Where AccountNumber = @AccountNumber
                And DateTimeCreate = @DateTimeCreate
                And IsPost = 1";
        
        public static List<string> GetDataSMSPostFee(int totalRecords)
        {
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", dateCreate));
                parameters.Add(new SqlParameter("TotalRecords", totalRecords));

                List<string> accountNumbers = new List<string>();

                using (PaymentContext context = new PaymentContext())
                {
                    accountNumbers = context.Database.SqlQuery<string>(ScriptGetSMSPostFee, parameters.ToArray()).ToList();
                }

                return accountNumbers;
            }
            catch (Exception exception)
            {
                LogController.LogError("Get Data From SMSPostFee error:" + exception);
                return null;
            }
        }

        public static bool UpdateSMSPostFeeByAccountNumber(string accountNumber, bool result, string operId)
        {
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", dateCreate));
                parameters.Add(new SqlParameter("AccountNumber", accountNumber));
                parameters.Add(new SqlParameter("IsPost", result));
                parameters.Add(new SqlParameter("OperId", operId));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptUpdateSMSPostFeeByAccountNumber, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Update Data To SMSPostFee error:" + exception);
                return false;
            }
        }

        public static List<CMFDataObjectMapper> GetDataCMFPostFee(int totalRecords)
        {
            List<CMFDataObjectMapper> data = new List<CMFDataObjectMapper>();
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", dateCreate));
                parameters.Add(new SqlParameter("TotalRecords", totalRecords));

                using (PaymentContext context = new PaymentContext())
                {
                    data = context.Database.SqlQuery<CMFDataObjectMapper>(ScriptGetCMFPostFee, parameters.ToArray()).ToList();
                }

                return data;
            }
            catch (Exception exception)
            {
                LogController.LogError("Get Data From CMFPostFee error:" + exception);
                return null;
            }
        }

        public static bool UpdateCMFPostFeeByAccountNumber(string accountNumber, bool result, string operId)
        {
            try
            {
                long dateCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeCreate", dateCreate));
                parameters.Add(new SqlParameter("AccountNumber", accountNumber));
                parameters.Add(new SqlParameter("IsPost", result));
                parameters.Add(new SqlParameter("OperId", operId));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptUpdateCMFPostFeeByAccountNumber, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Update Data To CMFPostFee error:" + exception);
                return false;
            }
        }

        public static bool CMSInstalmentLoanQuery(InstalmentLoansRequestData requestData, out List<InstalmentLoanData> instalmentLoanDatas)
        {
            instalmentLoanDatas = null;
            try
            {
                DateTime now = DateTime.Now;
                int day = now.Day, month = now.Month;
                string invoiceDate = requestData.InvoiceInfo?.InvoiceDate ?? day.ToString().PadLeft(2, '0');
                int dayInvoice = FunctionBase.ConvertToInteger(invoiceDate.Substring(invoiceDate.Length - 2));
                if (dayInvoice >= day)
                {
                    month -= 1;
                }

                if (month == 0)
                {
                    month = 12;
                    now = now.AddYears(-1);
                }

                string strDate = $"{now:yyyy}{month:D2}{dayInvoice:D2}";

                long date = FunctionBase.ConvertToLong($"{strDate.PadRight(14, '0')}");
                using (PaymentContext context = new PaymentContext())
                {
                    instalmentLoanDatas = context.InstalmentLoans
                        .AsNoTracking()
                        .Include(i => i.InstalmentLoanDetails)
                        .Where(i => i.AccountNumber == requestData.AccountNumber && i.DateTimeCreate >= date)
                        .ToList();
                }

                return instalmentLoanDatas != null && instalmentLoanDatas.Count > 0;
            }
            catch (Exception exception)
            {
                LogController.LogError("Query InstalmentLoan error:" + exception);
                return false;
            }
        }

        public static bool CMSInstalmentLoanCreate(InstalmentLoansRequestData requestData, out InstalmentLoanData instalmentLoan, out string responseMessage)
        {
            long now = FunctionBase.GetDateTimeModify();
            instalmentLoan = null;
            responseMessage = string.Empty;
            try
            {
                instalmentLoan = new InstalmentLoanData
                {
                    AccountNumber = requestData.AccountNumber,
                    Terms = requestData.Terms,
                    FirstInvoice = requestData.FirstInvoice,
                    TransactionRef = requestData.TransactionRef,
                    Amount = requestData.Amount,
                    InterestRate = requestData.InterestRate,
                    CardNumber = requestData.CardNumber,
                    Fee = requestData.Fee,
                    IsPostFile = false,
                    InstalmentStatus = TransactionStatusEnum.New,
                    InvoiceDate = requestData.InvoiceInfo?.InvoiceDate ?? string.Empty,
                    InvoiceID = requestData.InvoiceInfo?.InvoiceID ?? 0,
                    TotalAmountDue = requestData.InvoiceInfo?.TotalAmountDue ?? 0,
                    InstalmentLoanDetails = requestData.TransactionInfo?.Select(t => new InstalmentLoanDetailData
                    {
                        TransactionId = t.TransactionId,
                        TransactionAmount = t.TransactionAmount,
                        DateTimeCreate = now,
                        DateTimeModify = now
                    }).ToList(),
                    DateTimeCreate = now,
                    DateTimeModify = now
                };

                using (PaymentContext context = new PaymentContext())
                {
                    context.InstalmentLoans.Add(instalmentLoan);
                    context.SaveChanges();
                }

                return true;
            }
            catch (Exception exception)
            {
                responseMessage = "An error occurred while processing the data";
                LogController.LogError("Create InstalmentLoan error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptUpdateInstalmentLoan = @"
                Update InstalmentLoan Set InstalmentStatus = @InstalmentStatus, OperId = @OperId, DateTimeModify = @DateTimeModify{0}
                Where InstalmentId = @InstalmentId";

        private static readonly string ScriptUpdateInstalmentLoanDetail = @"
                Update InstalmentLoanDetail Set IsCDA = 1, OperId = @OperId, DateTimeModify = @DateTimeModify
                Where InstalmentDetailId = @InstalmentDetailId";

        public static bool CMSInstalmentLoanUpdate(long id, bool invoice, string operId, string instalmentStatus = "", bool isPostFile = false, bool isCreateFile = false, string filePath = "")
        {
            try
            {
                string sql = string.Empty;
                List<object> parameters = new List<object>();
                if (invoice)
                {
                    if (isPostFile)
                    {
                        sql = string.Format(ScriptUpdateInstalmentLoan, ", IsPostFile = @IsPostFile");
                        parameters.Add(new SqlParameter("IsPostFile", true));
                    }
                    else if (isCreateFile)
                    {
                        sql = string.Format(ScriptUpdateInstalmentLoan, ", IsCreateFile = @IsCreateFile, FilePath = @FilePath");
                        parameters.Add(new SqlParameter("IsCreateFile", true));
                        parameters.Add(new SqlParameter("FilePath", filePath));
                    }
                    else
                    {
                        sql = string.Format(ScriptUpdateInstalmentLoan, "");
                    }

                    parameters.Add(new SqlParameter("InstalmentStatus", instalmentStatus));
                    parameters.Add(new SqlParameter("InstalmentId", id));
                }
                else
                {
                    sql = ScriptUpdateInstalmentLoanDetail;
                    parameters.Add(new SqlParameter("InstalmentDetailId", id));
                }

                parameters.Add(new SqlParameter("OperId", operId));
                parameters.Add(new SqlParameter("DateTimeModify", FunctionBase.GetDateTimeModify()));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Update InstalmentLoan error:" + exception);
                return false;
            }
        }

        public static bool CMSPaymentPlanQuery(PaymentPlanRequest requestData, out List<PaymentPlanData> paymentPlanDatas)
        {
            paymentPlanDatas = null;
            try
            {
                using (PaymentContext context = new PaymentContext())
                {
                    paymentPlanDatas = context.PaymentPlans
                        .AsNoTracking()
                        .Where(i => i.AccountNumber == requestData.AccountNumber && i.OrderId == requestData.OrderId && i.IsRefund == false)
                        .ToList();
                }

                return paymentPlanDatas != null && paymentPlanDatas.Count > 0;
            }
            catch (Exception exception)
            {
                LogController.LogError("Query InstalmentLoan error:" + exception);
                return false;
            }
        }

        public static bool CMSPaymentPlanCreate(PaymentPlanRequest requestData, out List<PaymentPlanData> paymentPlans, out string responseMessage)
        {
            long now = FunctionBase.GetDateTimeModify();
            paymentPlans = null;
            responseMessage = string.Empty;
            try
            {
                paymentPlans = requestData.OrderInfo.Select(t => new PaymentPlanData
                {
                    OrderId = requestData.OrderId,
                    AccountNumber = requestData.AccountNumber,
                    SubOrderId = t.SubOrderId,
                    Amount = t.Amount,
                    Tenor = t.Tenor,
                    IsDpp = requestData.IsDpp,
                    DppId = t.DppId,
                    DateTimeCreate = now,
                    DateTimeModify = now
                }).ToList();

                using (PaymentContext context = new PaymentContext())
                {
                    context.PaymentPlans.AddRange(paymentPlans);
                    context.SaveChanges();
                }

                return true;
            }
            catch (Exception exception)
            {
                responseMessage = "An error occurred while processing the data";
                LogController.LogError("Create PaymentPlan error:" + exception);
                return false;
            }
        }

        public static bool CMSPaymentPlanRefundQuery(PaymentPlanRequest requestData, out List<PaymentPlanRefundData> paymentPlanDatas)
        {
            paymentPlanDatas = null;
            try
            {
                using (PaymentContext context = new PaymentContext())
                {
                    paymentPlanDatas = context.PaymentPlanRefunds
                        .AsNoTracking()
                        .Where(i => i.AccountNumber == requestData.AccountNumber && i.RequestId == requestData.RequestId)
                        .ToList();
                }

                return paymentPlanDatas != null && paymentPlanDatas.Count > 0;
            }
            catch (Exception exception)
            {
                LogController.LogError("Query PaymentPlanRefund error:" + exception);
                return true;
            }
        }

        public static bool CMSPaymentPlanRefundCreate(List<PaymentPlanRefundData> paymentPlanRefundData, out string responseMessage)
        {
            responseMessage = string.Empty;
            try
            {
                using (PaymentContext context = new PaymentContext())
                {
                    context.PaymentPlanRefunds.AddRange(paymentPlanRefundData);
                    context.SaveChanges();
                }

                return true;
            }
            catch (Exception exception)
            {
                responseMessage = "An error occurred while processing the data";
                LogController.LogError("Create PaymentPlanRefund error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptUpdatePaymentPlan = @"
                Update PaymentPlan Set IsDpp = 1, OperId = @OperId, DateTimeModify = @DateTimeModify{0}
                Where PaymentPlanId = @PaymentPlanId";

        public static bool CMSPaymentPlanUpdate(long id, string operId, out string message, string dppId = "", string property = "")
        {
            message = string.Empty;
            try
            {
                string sql = string.Empty;
                List<object> parameters = new List<object>();

                if (FunctionBase.IsNullOrWhiteSpace(dppId) == false)
                {
                    sql = string.Format(ScriptUpdatePaymentPlan, ", DppId = @DppId");
                    parameters.Add(new SqlParameter("DppId", dppId));
                }
                else if (FunctionBase.IsNullOrWhiteSpace(property) == false)
                {
                    sql = string.Format(ScriptUpdatePaymentPlan, $", {property} = 1");
                }
                else
                {
                    sql = string.Format(ScriptUpdatePaymentPlan, "");
                }

                parameters.Add(new SqlParameter("OperId", operId));
                parameters.Add(new SqlParameter("DateTimeModify", FunctionBase.GetDateTimeModify()));
                parameters.Add(new SqlParameter("PaymentPlanId", id));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                message = $"{exception.Message} {exception.InnerException?.Message}";
                LogController.LogError("Update PaymentPlan error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptUpdatePaymentPlanRefund = @"
                Update PaymentPlanRefund Set IsRefund = 1, OperId = @OperId, DateTimeModify = @DateTimeModify{0}
                Where PaymentPlanRefundId = @PaymentPlanRefundId";

        public static bool CMSPaymentPlanRefundUpdate(long id, string operId, out string message, string property = "")
        {
            message = string.Empty;
            try
            {
                string sql = string.Empty;
                List<object> parameters = new List<object>();

                if (FunctionBase.IsNullOrWhiteSpace(property) == false)
                {
                    sql = string.Format(ScriptUpdatePaymentPlanRefund, $", {property} = 1");
                }
                else
                {
                    sql = string.Format(ScriptUpdatePaymentPlanRefund, "");
                }

                parameters.Add(new SqlParameter("OperId", operId));
                parameters.Add(new SqlParameter("DateTimeModify", FunctionBase.GetDateTimeModify()));
                parameters.Add(new SqlParameter("PaymentPlanRefundId", id));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(sql, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                message = $"{exception.Message} {exception.InnerException?.Message}";
                LogController.LogError("Update PaymentPlanRefund error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptGetTTSPostFee = @"
                SET XACT_ABORT ON;

                BEGIN TRY
                    BEGIN TRAN;

                    IF OBJECT_ID('tempdb..#BatchTTS') IS NOT NULL DROP TABLE #BatchTTS;
                    CREATE TABLE #BatchTTS (
                        AccountNumber VARCHAR(10) NOT NULL,
                        CreditLimit   INT         NOT NULL,
                        SubRequestId  VARCHAR(50) NOT NULL,
                        CONSTRAINT PK_BatchTTS PRIMARY KEY CLUSTERED (AccountNumber, SubRequestId)
                    );

                    ;WITH Pick AS (
                        SELECT TOP (@TotalRecords) T.*
                        FROM TTSPostFee AS T WITH (ROWLOCK, READPAST, UPDLOCK) -- READPAST + UPDLOCK giúp nhiều tiến trình lấy batch khác nhau mà không tranh chấp
                        WHERE T.DateImport = @DateImport
                          AND T.IsPost = 0
                          AND T.[Status] = 'New'
                    )
                    UPDATE P
                       SET P.[Status] = 'Active'
                    OUTPUT inserted.AccountNumber,
                           inserted.FeeAmount,           -- CreditLimit
                           inserted.SubRequestId
                      INTO #BatchTTS (AccountNumber, CreditLimit, SubRequestId)
                    FROM Pick AS P;

                    SELECT AccountNumber, CreditLimit, SubRequestId
                    FROM #BatchTTS;

                    COMMIT;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK;
                    THROW;
                END CATCH;";

        public static List<CMFDataObjectMapper> GetDataTTSPostFee(int totalRecords)
        {
            List<CMFDataObjectMapper> data = new List<CMFDataObjectMapper>();
            try
            {
                int dateImport = FunctionBase.ConvertToInteger(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateImport", dateImport));
                parameters.Add(new SqlParameter("TotalRecords", totalRecords));

                using (PaymentContext context = new PaymentContext())
                {
                    data = context.Database.SqlQuery<CMFDataObjectMapper>(ScriptGetTTSPostFee, parameters.ToArray()).ToList();
                }

                return data;
            }
            catch (Exception exception)
            {
                LogController.LogError("Get Data From CMFPostFee error:" + exception);
                return null;
            }
        }

        private static readonly string ScriptUpdateTTSPostFee = @"
                SET XACT_ABORT ON;
                BEGIN TRY
                  BEGIN TRAN;

                  UPDATE T WITH (ROWLOCK)
                    SET T.IsPost = @IsPost,
                        T.[Status] = @Status
                  FROM dbo.TTSPostFee AS T
                  WHERE T.DateImport = @DateImport
                    AND T.[Status]   = 'Active'
                    AND T.IsPost     = 0;

                  SELECT @@ROWCOUNT AS AffectedRows;

                  COMMIT;
                END TRY
                BEGIN CATCH
                  IF @@TRANCOUNT > 0 ROLLBACK;
                  THROW;
                END CATCH;";

        public static bool UpdateTTSPostFee(bool result, string status)
        {
            try
            {
                int dateImport = FunctionBase.ConvertToInteger(DateTime.Now.ToString(PatternEnum.Date));
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateImport", dateImport));
                parameters.Add(new SqlParameter("IsPost", result));
                parameters.Add(new SqlParameter("Status", status));

                using (PaymentContext context = new PaymentContext())
                {
                    context.Database.ExecuteSqlCommand(ScriptUpdateTTSPostFee, parameters.ToArray());
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Update Data To CMFPostFee error:" + exception);
                return false;
            }
        }
    }
}