using System.Collections.Generic;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Models;

namespace Plugins.PaymentGateway.Business
{
    public static class TransactionFileBusiness
    {
        public static bool InsertTransactionFile(
            string source, 
            string fileName, 
            string filePath,
            int transactionDate,
            int totalTransactions,
            out TransactionFileData file)
        {
            file = new TransactionFileData();
            file.Source = source;
            file.FileName = fileName;
            file.FilePath = filePath;
            file.DateTimeCreate = FunctionBase.GetDateTimeModify();
            file.IsDisable = false;
            file.TransactionDate = transactionDate;
            file.TotalTransactions = totalTransactions;

            return ESBContext.InsertTransactionFile(file);
        }

        public static bool IsImportTransactionFile(string source, string fileName, out long importedID)
        {
            return ESBContext.IsImportTransactionFile(source, fileName, out importedID);
        }

        public static bool InsertOfflineTransactions(
            long fileID,
            long importedID,
            List<TransactionFileRecordsData> transactions,
            bool isConfirm)
        {
            return ESBContext.InsertOfflineTransactions(transactions, fileID, importedID, isConfirm);
        }

        public static bool ProcessTransactions(out long totalRecords)
        {
            return ESBContext.ProcessTransactions(out totalRecords);
        }

        public static void SendEmailNotify(string title, string email, string content)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("To", email);
            data.Add("Title", title);
            data.Add("Content", content);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = FunctionBase.GetGUID();
            requestInfo.Function = FunctionAPIEnum.EmailNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            CoreBusiness.Execute(requestInfo);
        }
    }
}