using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Business
{
    public static class StatementBusiness
    {
        private static string PostFeeCMSFolder = PluginSetting.Get(PluginSettingEnum.CMSFolder);

        private static string FolderExport = FunctionBase.ConvertToPathFormat(PluginSetting.Get(PluginSettingEnum.PostFeeSMSFolderStorage));
        private static string FileNameTemplate = PluginSetting.Get(PluginSettingEnum.PostFeeSMSSFTPExportFileName);
        private static string ContentTemplate = PluginSetting.Get(PluginSettingEnum.PostFeeSMSFileContent);

        private static string PostFeeCMFFolderStorage = PluginSetting.Get(PluginSettingEnum.PostFeeCMFFolderStorage);
        private static string PostFeeCMFFileContent = PluginSetting.Get(PluginSettingEnum.PostFeeCMFFileContent);
        private static string PostFeeCMFExportFileName = PluginSetting.Get(PluginSettingEnum.PostFeeCMFExportFileName);

        private static string PostFeeTTSFolderStorage = PluginSetting.Get(PluginSettingEnum.PostFeeTTSFolderStorage);
        private static string PostFeeTTSFileContent = PluginSetting.Get(PluginSettingEnum.PostFeeTTSFileContent);
        private static string PostFeeTTSExportFileName = PluginSetting.Get(PluginSettingEnum.PostFeeTTSExportFileName);

        public static List<InvoiceData> GetTopInvoices(string cifNumber)
        {
            CustomerData customer = CustomerBusiness.GetCustomerByCIFNumber(cifNumber);
            return customer == null ? null : GetTopInvoices(customer.AccountID);
        }

        public static List<InvoiceData> GetTopInvoices(long accountID, int rowCount = 12)
        {
            List<InvoiceData> invoices = StatementContext.GetTopInvoices(accountID, rowCount);
            return invoices ?? new List<InvoiceData>();
        }

        public static StatementData GetStatement(
            string cifNumber,
            string yearMonth)
        {
            CustomerData customer = CustomerBusiness.GetCustomerByCIFNumber(cifNumber);
            if (customer == null)
            {
                return null;
            }

            string queryDate = yearMonth + customer.InvoiceDay;
            if (FunctionBase.TryParse(
                queryDate, 
                out DateTime statementDate,
                PatternEnum.Date) == false)
            {
                return null;
            }

            StatementData statement = StatementContext.GetStatement(customer.AccountID, statementDate);
            return Serialize(statement);
        }

        private static StatementData Serialize(StatementData statement)
        {
            if (statement == null)
            {
                return null;
            }

            statement.CardNumber = FunctionBase.MaskCardNumber(statement.CardNumber);

            decimal totalFeeAmount = 0;
            decimal totalWithdrawAmount = 0;
            decimal totalPaymentAmount = 0;
            foreach (TransactionData transaction in statement.Transactions)
            {
                switch (transaction.TransactionType)
                {
                    case TransactionTypeEnum.Withdraw:
                        totalWithdrawAmount += transaction.TransactionAmount;
                        break;

                    case TransactionTypeEnum.Deposit:
                        totalPaymentAmount += transaction.TransactionAmount;
                        break;

                    case TransactionTypeEnum.Fee:
                        totalFeeAmount += transaction.TransactionAmount;
                        break;
                }

                transaction.TransactionDescription = Regex
                    .Replace(transaction.TransactionDescription, @"\s+", " ")
                    .Trim();
            }

            statement.TotalFeeAmount = totalFeeAmount;
            statement.TotalWithdrawAmount = totalWithdrawAmount;
            statement.TotalPaymentAmount = totalPaymentAmount;
            statement.TotalExpendAmount = totalWithdrawAmount + totalFeeAmount;

            statement.FeeBalance = statement.TotalAmountDue - statement.OverdrafBalance - statement.InterestBalance;

            return statement;
        }

        public static bool PostFeeSMS(bool isBatchFile, int numOFRecords)
        {
            LogController.LogInfo($"Start Post Fee SMS");
            int totalRecords = 0;
            int numOfFile = 1;
            Next:
            {
                List<string> accountNumbers = PaymentContext.GetDataSMSPostFee(numOFRecords);

                if (accountNumbers == null)
                {
                    Thread.Sleep(1000);
                    goto Next;
                }

                if (accountNumbers.Count == 0)
                {
                    goto End;
                }

                if (isBatchFile)
                {
                    CreateBatchFile(accountNumbers, numOfFile++);
                }
                else
                {
                    // Post Fee
                    accountNumbers.ForEach(a =>
                    {
                        bool result = new CMSSoapService(FunctionBase.GetGUID()).PostFeeSMS(a, out string operId);
                        PaymentContext.UpdateSMSPostFeeByAccountNumber(a, result, operId);
                    });
                }

                totalRecords += accountNumbers.Count;
                Thread.Sleep(1000);
                goto Next;
            }
            End:
            {
                LogController.LogInfo($"Post Fee SMS: Process {totalRecords} records. End Post Fee SMS.");
            }

            return true;
        }

        public static bool PostFeeCMF(bool isBatchFile, int numOFRecords,double percent)
        {
            LogController.LogInfo($"Start Post Fee CMF");
            int totalRecords = 0;
            int numOfFile = 1;
            Next:
            {
                List<CMFDataObjectMapper> data = PaymentContext.GetDataCMFPostFee(numOFRecords);

                if (data == null)
                {
                    Thread.Sleep(1000);
                    goto Next;
                }

                if (data.Count == 0)
                {
                    goto End;
                }

                if (isBatchFile)
                {
                    CreateBatchFileCMF(data, numOfFile++, percent);
                }
                totalRecords += data.Count;
                Thread.Sleep(1000);
                goto Next;
            }
            End:
            {
                LogController.LogInfo($"Post Fee CMF: Process {totalRecords} records. End Post Fee CMF.");
            }

            return true;
        }

        public static void CreateBatchFile(List<string> accountNumbers, int numOfFile)
        {
            try
            {
                string xmlPostFeeSMS = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                                    "<clearing xmlns=\"http://bpc.ru/sv/SVXP/clearing\">\n" +
                                        "<file_type>FLTP1700</file_type>";

                DateTime now = DateTime.Now;
                string strNow = now.ToString("yyyy-MM-ddTHH:mm:ss");
                string fileName = string.Format(FileNameTemplate, now.ToString(PatternEnum.Date), numOfFile.ToString().PadLeft(2, '0'));

                foreach (string item in accountNumbers)
                {
                    xmlPostFeeSMS += $"\n{string.Format(ContentTemplate, strNow, item)}";
                }

                string storeFolder = FunctionBase.ConvertToPathFormat(
                        FolderExport +
                        now.ToString(PatternEnum.YearMonth) + "/" +
                        now.ToString(PatternEnum.Date));

                FunctionBase.CreateFolder(storeFolder);
                storeFolder = FunctionBase.ConvertToPathFormat(storeFolder);

                xmlPostFeeSMS += "\n</clearing>";
                File.WriteAllText($"{storeFolder}{fileName}", xmlPostFeeSMS);

                UploadFile($"{storeFolder}{fileName}", fileName);
            }
            catch (Exception ex)
            {
                accountNumbers.ForEach(a =>
                {
                    PaymentContext.UpdateSMSPostFeeByAccountNumber(a, false, string.Empty);
                });

                LogController.LogInfo($"Post Fee SMS by Batch Fail: {ex}");
            }
        }

        private static bool UploadFile(string filePath, string fileName)
        {
            CMSService service = new CMSService();
            return service.UploadFile(filePath, fileName, PostFeeCMSFolder);
        }

        private static double CalculateFeeAmount(int creditLimit, double percent)
        {
            double percents = percent / 100;
            return Math.Floor(percents * creditLimit );
        }

        public static void CreateBatchFileCMF(List<CMFDataObjectMapper> CMFFeeData, int numOfFile, double Percent)
        {
            try
            {
                string xmlPostFeeCMF = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                                   "<clearing xmlns=\"http://bpc.ru/sv/SVXP/clearing\">\n" +
                                       "<file_type>FLTP1700</file_type>";

                DateTime now = DateTime.Now;
                string strNow = now.ToString("yyyy-MM-ddTHH:mm:ss");
                string fileName = string.Format(PostFeeCMFExportFileName, now.ToString(PatternEnum.DateTime), numOfFile.ToString().PadLeft(6, '0'));
                int refNo = 1;
                foreach (var item in CMFFeeData)
                {
                    string originator_refnum = "CMF" + DateTime.Now.ToString(PatternEnum.DateTime) + refNo++.ToString().PadLeft(5,'0');
                    double amount = CalculateFeeAmount(item.CreditLimit, Percent);
                    xmlPostFeeCMF += $"\n{string.Format(PostFeeCMFFileContent, strNow, amount, originator_refnum,item.AccountNumber)}";
                }

                string storeFolder = FunctionBase.ConvertToPathFormat(
                        PostFeeCMFFolderStorage +
                        now.ToString(PatternEnum.YearMonth) + "/" +
                        now.ToString(PatternEnum.Date));

                FunctionBase.CreateFolder(storeFolder);
                storeFolder = FunctionBase.ConvertToPathFormat(storeFolder);

                xmlPostFeeCMF += "\n</clearing>";
                File.WriteAllText($"{storeFolder}{fileName}", xmlPostFeeCMF);
                UploadFile($"{storeFolder}{fileName}", fileName);
            }
            catch (Exception ex)
            {
                CMFFeeData.ForEach(a =>
                {
                    PaymentContext.UpdateCMFPostFeeByAccountNumber(a.AccountNumber, false, string.Empty);
                });

                LogController.LogInfo($"Post Fee CMF by Batch Fail: {ex}");
            }
        }

        public static bool PostFeeTTS(string requestId, int numOFRecords)
        {
            LogController.LogInfo($"Start Post Fee TTS");
            int totalRecords = 0;
            int numOfFile = 1;
            Next:
            {
                List<CMFDataObjectMapper> data = PaymentContext.GetDataTTSPostFee(numOFRecords);

                if (data == null)
                {
                    Thread.Sleep(1000);
                    goto Next;
                }

                if (data.Count == 0)
                {
                    goto End;
                }

                CreateBatchFileTTS(data, numOfFile++);
                totalRecords += data.Count;
                Thread.Sleep(1000);
                goto Next;
            }
            End:
            {
                LogController.LogTrace(requestId, $"Post Fee CMF: Process {totalRecords} records. End Post Fee CMF.");
            }

            return true;
        }

        public static void CreateBatchFileTTS(List<CMFDataObjectMapper> TTSFeeData, int numOfFile)
        {
            try
            {
                string xmlPostFeeTTS = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                                   "<clearing xmlns=\"http://bpc.ru/sv/SVXP/clearing\">\n" +
                                       "<file_type>FLTP1700</file_type>";

                DateTime now = DateTime.Now;
                string strNow = now.ToString("yyyy-MM-ddTHH:mm:ss");
                string fileName = string.Format(PostFeeTTSExportFileName, now.ToString(PatternEnum.DateTime), numOfFile.ToString().PadLeft(6, '0'));

                foreach (var item in TTSFeeData)
                {
                    xmlPostFeeTTS += $"\n{string.Format(PostFeeTTSFileContent, strNow, item.CreditLimit, item.SubRequestId, item.AccountNumber)}";
                }

                string storeFolder = FunctionBase.ConvertToPathFormat(
                        PostFeeTTSFolderStorage +
                        now.ToString(PatternEnum.YearMonth) + "/" +
                        now.ToString(PatternEnum.Date));

                FunctionBase.CreateFolder(storeFolder);
                storeFolder = FunctionBase.ConvertToPathFormat(storeFolder);

                xmlPostFeeTTS += "\n</clearing>";
                File.WriteAllText($"{storeFolder}{fileName}", xmlPostFeeTTS);
                UploadFile($"{storeFolder}{fileName}", fileName);
                PaymentContext.UpdateTTSPostFee(true, TransactionStatusEnum.Paid);
            }
            catch (Exception ex)
            {
                PaymentContext.UpdateTTSPostFee(false, TransactionStatusEnum.New);
                LogController.LogInfo($"Post Fee TTS by Batch Fail: {ex}");
            }
        }
    }
}