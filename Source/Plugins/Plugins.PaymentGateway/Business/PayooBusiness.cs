using System;
using System.Collections.Generic;
using System.IO;

using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Business
{
    public static class PayooBusiness
    {
        private static readonly string FolderStorage;
        private static readonly string FolderImport;
        private static readonly string FileNameTemplate;

        private static readonly int ImportFile01Hour;
        private static readonly int ImportFile02Hour;

        public static readonly string VendorID;
        private static readonly bool IsEnable;

        static PayooBusiness()
        {
            FolderStorage = FunctionBase.ConvertToPathFormat(PluginSetting.Get(PluginSettingEnum.PayooFolderStorage));
            FolderImport = FunctionBase.ConvertToPathFormat(PluginSetting.Get(PluginSettingEnum.PayooSFTPImportFolder));
            FileNameTemplate = PluginSetting.Get(PluginSettingEnum.PayooSFTPImportFileName);

            ImportFile01Hour = PluginSetting.Get<int>(PluginSettingEnum.PayooImportFile01Hour);
            ImportFile02Hour = PluginSetting.Get<int>(PluginSettingEnum.PayooImportFile02Hour);

            VendorID = PluginSetting.Get(PluginSettingEnum.PayooVendorID);
            IsEnable = PluginSetting.Get<bool>(PluginSettingEnum.IsEnablePayooSchedule);
        }

        public static bool IsRun()
        {
            if (IsEnable == false)
            {
                return false;
            }

            int currentHour = DateTime.Now.Hour;
            return FunctionBase.IsInArray(currentHour, ImportFile01Hour, ImportFile02Hour);
        }

        public static bool ImportFile(out long totalRecords)
        {
            bool isConfirm;
            string filePart;
            int importDay;
            totalRecords = 0;

            int currentHour = DateTime.Now.Hour;
            if (currentHour == ImportFile01Hour)
            {
                filePart = "01";
                importDay = 0;  // Current Date
                isConfirm = false;
            }
            else if (currentHour == ImportFile02Hour)
            {
                filePart = "02";
                importDay = -1; // Next Date
                isConfirm = true;
            }
            else
            {
                // Sleep time
                return false;
            }

            DateTime importDate = DateTime.Now.AddDays(importDay);
            string fileName = string.Format(FileNameTemplate,
                importDate.ToString("ddMMyyyy"),
                filePart);

            // Validate file has been imported
            if (TransactionFileBusiness.IsImportTransactionFile(
                PaymentTypeEnum.Payoo, fileName,
                out long previousFileID))
            {
                return false;
            }

            // Import Data
            TransactionFileRequestData request = new TransactionFileRequestData();
            request.ImportFileName = fileName;
            request.PreviousFileID = previousFileID;
            request.IsConfirm = isConfirm;
            request.ImportDate = importDate;
            bool result = ImportFile(request);

            totalRecords = request.Transactions.Count;
            return result;
        }

        ///// <summary>
        ///// Import file
        ///// </summary>
        ///// <param name="business"></param>
        public static bool ImportFile(TransactionFileRequestData request)
        {
            try
            {
                string downloadFolder = FunctionBase.ConvertToPathFormat(
                    FolderStorage + 
                    request.ImportDate.ToString(PatternEnum.YearMonth) + "/" +
                    request.ImportDate.ToString(PatternEnum.Date));

                bool result = SFTPBusiness.DownloadFile(
                    PaymentTypeEnum.Payoo,
                    FolderImport, request.ImportFileName, downloadFolder, true,
                    out string downloadFileName);

                if (result == false)
                {
                    LogController.LogError($"Can not download file {request.ImportFileName}.");
                    return false;
                }

                // Import
                string filePath = downloadFolder + downloadFileName;
                request.FilePath = filePath;

                List<PayooTransactionData> transactions = ImportTransactions(filePath);
                string content = FunctionBase.Serialize(transactions);
                request.Transactions = FunctionBase.Deserialize<List<TransactionFileRecordsData>>(content);

                // Insert database
                return InsertTransactions(request);
            }
            catch (Exception exception)
            {
                TransactionFileBusiness.SendEmailNotify(
                    "Payoo thanh toán fail",
                    "VHHT@vietcredit.com.vn;MIS@vietcredit.com.vn;CORE@vietcredit.com.vn;PhngPTNV2@vietcredit.com.vn", 
                    $"Lỗi khi xử lý thanh toán Payoo: {FunctionBase.Serialize(exception)}");
                LogController.LogError($"Read file error: {exception}");
                return false;
            }
        }

        ///// <summary>
        ///// Import excels (.xlsx) convert to list object
        ///// </summary>
        ///// <param name="filePath"></param>
        ///// <returns></returns>
        public static List<PayooTransactionData> ImportTransactions(string filePath)
        {
            List<PayooTransactionData> result;

            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                const int rowHeader = 3;
                result = FunctionBase.ImportExcel<PayooTransactionData>(fileStream, rowHeader, true);
            }

            return result;
        }

        ///// <summary>
        ///// file1 fileBusiness  -> to insert all transaction in file
        ///// file2 fileBusiness  -> update transactions in file1 isConfirm to 1 if, insert transactions exist in file2 but not in file1
        ///// </summary>
        ///// <param name="results"></param>
        ///// <param name="business"></param>
        ///// <returns></returns>
        public static bool InsertTransactions(TransactionFileRequestData request)
        {
            bool result = TransactionFileBusiness.InsertTransactionFile(
                PaymentTypeEnum.Payoo,
                request.ImportFileName,
                request.FilePath,
                int.Parse(request.ImportDate.ToString(PatternEnum.Date)),
                request.Transactions.Count,
                out TransactionFileData file);

            if (result == false)
            {
                return false;
            }

            result = TransactionFileBusiness.InsertOfflineTransactions(
                file.FileID,
                request.PreviousFileID,
                request.Transactions,
                request.IsConfirm);

            return result;
        }
    }
}