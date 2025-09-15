using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using Plugins.PaymentGateway.Attributes;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Business
{
    public static class VNPostBusiness
    {
        private static readonly string FolderStorage;

        private static readonly string FolderImport;
        private static readonly string FileNameTemplate;

        private static readonly int ImportFile01Hour;
        private static readonly int ImportFile02Hour;

        public static readonly string VendorID;
        private static readonly bool IsEnable;

        static VNPostBusiness()
        {
            FolderStorage = FunctionBase.ConvertToPathFormat(PluginSetting.Get(PluginSettingEnum.VNPostFolderStorage));
            FolderImport = FunctionBase.ConvertToPathFormat(PluginSetting.Get(PluginSettingEnum.VNPostSFTPImportFolder));
            FileNameTemplate = PluginSetting.Get(PluginSettingEnum.VNPostSFTPImportFileName);

            ImportFile01Hour = PluginSetting.Get<int>(PluginSettingEnum.VNPostImportTimes01Hour);
            ImportFile02Hour = PluginSetting.Get<int>(PluginSettingEnum.VNPostImportTimes02Hour);

            VendorID = PluginSetting.Get(PluginSettingEnum.VNPostVendorID);
            IsEnable = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableVNPostSchedule);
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
                filePart = "_183000";
                importDay = 0;  // Current Date
                isConfirm = false;
            }
            else if (currentHour == ImportFile02Hour)
            {
                filePart = string.Empty; // File 3 have no time part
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
                importDate.ToString("yyyyMMdd"),
                filePart);

            // Validate file has been imported
            if (TransactionFileBusiness.IsImportTransactionFile(
                PaymentTypeEnum.VNPost, fileName,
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

        public static bool ImportFile(TransactionFileRequestData request)
        {
            try
            {
                string downloadFolder = FunctionBase.ConvertToPathFormat(
                    FolderStorage +
                    request.ImportDate.ToString(PatternEnum.YearMonth) + "/" +
                    request.ImportDate.ToString(PatternEnum.Date));

                bool result = SFTPBusiness.DownloadFile(
                    PaymentTypeEnum.VNPost,
                    FolderImport, request.ImportFileName, downloadFolder, false,
                    out string downloadFileName);

                if (result == false)
                {
                    LogController.LogError($"Can not download file {request.ImportFileName}.");
                    return false;
                }

                // Import
                string filePath = downloadFolder + downloadFileName;
                request.FilePath = filePath;

                List<VNPostTransactionData> transactions = ImportTransactions(filePath);
                string content = FunctionBase.Serialize(transactions);
                request.Transactions = FunctionBase.Deserialize<List<TransactionFileRecordsData>>(content);

                // Insert database
                return InsertTransactions(request);
            }
            catch (Exception exception)
            {
                LogController.LogError($"Read file error: {exception}");
                return false;
            }
        }

        /// <summary>
        /// Import batch file convert to list object
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static List<VNPostTransactionData> ImportTransactions(string filePath)
        {
            List<VNPostTransactionData> transactions = new List<VNPostTransactionData>();

            string extractFolder = Path.GetDirectoryName(filePath) + "/" + Path.GetFileNameWithoutExtension(filePath);
            CompressionBase.ExtractFile(filePath, extractFolder, out List<string> files);

            StringBuilder message = new StringBuilder();
            foreach (string file in files)
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (i == 0 ||
                        i == lines.Length - 1)
                    {
                        continue;
                    }

                    string line = lines[i];
                    transactions.Add(GetData<VNPostTransactionData>(line));
                }
            }

            int reversalRecords = transactions.Count(i => i.PaymentMode == "C");
            int successRecords = transactions.Count - reversalRecords;

            message.AppendLine($"File: {Path.GetFileName(filePath)}, Total: {transactions.Count}, A: {successRecords}, C: {reversalRecords}.");
            LogController.LogInfo(message.ToString());

            return transactions;
        }

        /// <summary>
        /// file1 fileBusiness  -> to insert all transaction in file
        /// file2 fileBusiness  -> update transactions by TransactionStatus
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static bool InsertTransactions(TransactionFileRequestData request)
        {
            bool result = TransactionFileBusiness.InsertTransactionFile(
                PaymentTypeEnum.VNPost,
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

        private static T GetData<T>(string value)
        {
            Type type = typeof(T);
            T instance = (T)Activator.CreateInstance(type);

            foreach (PropertyInfo propertyInfo in type.GetProperties())
            {
                FieldIndexAttribute attribute = propertyInfo.GetCustomAttribute<FieldIndexAttribute>();
                if (attribute == null)
                {
                    continue;
                }

                object fieldValue = value.Substring(attribute.Index, attribute.Length).Trim();
                Type fieldType = typeof(string);

                if (propertyInfo.CanWrite && 
                    FunctionBase.TryConvert(fieldType, propertyInfo.PropertyType, ref fieldValue))
                {
                    propertyInfo.SetValue(instance, fieldValue);
                }
            }

            return instance;
        }
    }
}