using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Business
{
    public static class InstalmentBusiness
    {
        private static string InstalmentCMSFolder = PluginSetting.Get(PluginSettingEnum.InstalmentCMSFolder);
        private static string InstalmentCMSHost = PluginSetting.Get(PluginSettingEnum.InstalmentCMSHost);
        private static string InstalmentCMSUsername = PluginSetting.Get(PluginSettingEnum.InstalmentCMSUsername);
        private static string InstalmentCMSPassword = PluginSetting.Get(PluginSettingEnum.InstalmentCMSPassword);
        private static int InstalmentCMSPort = PluginSetting.Get<int>(PluginSettingEnum.InstalmentCMSPort);
        private static string PostInstalmentFileContent = PluginSetting.Get(PluginSettingEnum.PostInstalmentFileContent);
        private static string PostInstalmentFeeFileContent = PluginSetting.Get(PluginSettingEnum.PostInstalmentFeeFileContent);
        private static string InstalmentFolderStorage = PluginSetting.Get(PluginSettingEnum.PostInstalmentFolderStorage);
        public static bool GetCMSInstalmentLoanDetail(string requestId, string instalmentLoanId, string accountNumber, out InstalmentLoanDetail response, out string responseMessage)
        {
            response = null;
            responseMessage = string.Empty;
            try
            {
                response = TransactionContext.GetCMSInstalmentLoanDetailData(instalmentLoanId, accountNumber);
                if (response == null)
                {
                    LogController.LogTrace(requestId, "GetCMSInstalmentLoanDetailData return null");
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

        public static bool GetCMSInstalmentLoanList(
            string requestId,
            string accountNumber,
            string cardId,
            string instalmentStatus,
            string fromDate,
            string toDate,
            out InstalmentLoanListData responseData,
            out string responseMessage)
        {
            responseData = null;
            responseMessage = string.Empty;
            try
            {
                responseData = TransactionContext.GetCMSInstalmentLoanListData(accountNumber, cardId, instalmentStatus, fromDate, toDate);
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

        public static bool VerifyDigitalCardProductId(
            string requestId,
            string productIds,
            out List<DigitalProductId> responseData,
            out string responseMessage)
        {
            responseData = null;
            responseMessage = string.Empty;
            try
            {
                responseData = TransactionContext.VerifyDigitalCardProductId(productIds);
                if (responseData == null)
                {
                    LogController.LogTrace(requestId, "VerifyDigitalCardProductId return null");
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

        public static bool GetCMSInstalmentLoanStatus(string requestId, string listTransactionRef, string accountNumber, out List<InstalmentLoanStatus> responseData, out string responseMessage)
        {
            responseData = null;
            responseMessage = string.Empty;
            try
            {
                responseData = TransactionContext.GetInstalmentLoanStatus(accountNumber, listTransactionRef, InstalmentCodeEnum.OperationTypeDPP);
                if (responseData == null)
                {
                    LogController.LogTrace(requestId, "GetCMSInstalmentLoanStatus return null");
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

        public static bool CMSInstalmentLoanCreate(string requestId, InstalmentLoansRequestData requestData, out string responseMessage, out string responseCode)
        {
            responseMessage = responseCode = string.Empty;
            InstalmentLoanData instalmentLoan = null;
            try
            {
                if (requestData.IsRetry == false && IsInValidData(requestData, out responseMessage, out responseCode))
                {
                    return false;
                }

                if (PaymentContext.CMSInstalmentLoanQuery(requestData, out List<InstalmentLoanData> instalmentLoans) && requestData.IsRetry == false)
                {
                    if (instalmentLoans.Any(i => i.TransactionRef == requestData.TransactionRef))
                    {
                        responseCode = InstalmentCodeEnum.DupTransactionRef;
                        responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                        return false;
                    }

                    if (requestData.TransactionInfo != null && instalmentLoans.Any(i => i.InstalmentLoanDetails.Any(d => requestData.TransactionInfo.Any(t => t.TransactionId == d.TransactionId))))
                    {
                        responseCode = InstalmentCodeEnum.DupTransactionId;
                        responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                        return false;
                    }

                    if (requestData.InvoiceInfo != null && instalmentLoans.Any(i => i.InvoiceID == requestData.InvoiceInfo.InvoiceID))
                    {
                        responseCode = InstalmentCodeEnum.DupInvoiceID;
                        responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                        return false;
                    }
                }

                if (requestData.IsRetry == false && PaymentContext.CMSInstalmentLoanCreate(requestData, out instalmentLoan, out responseMessage) == false)
                {
                    return false;
                }

                if (requestData.IsRetry)
                {
                    instalmentLoan =
                        instalmentLoans.FirstOrDefault(i => i.TransactionRef == requestData.TransactionRef);
                }

                return CMSInstalmentLoanCreateCDA(requestId, instalmentLoan, out responseMessage);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool CMSInstalmentLoanCreateCDA(string requestId, InstalmentLoanData instalmentLoan, out string responseMessage)
        {
            responseMessage = string.Empty;
            bool result = false;
            string operId = string.Empty;
            try
            {
                List<InstalmentLoanDetailData> details = instalmentLoan.InstalmentLoanDetails?.ToList();
                if (details != null && details.Count > 0 && details.Any(i => i.IsCDA == false))
                {
                    foreach (InstalmentLoanDetailData instalmentLoanDetail in details.Where(i => i.IsCDA == false))
                    {
                        //check CDA transaction
                        List<InstalmentLoanStatus> responseData = TransactionContext.GetInstalmentLoanStatus(instalmentLoan.AccountNumber,
                            instalmentLoanDetail.TransactionId, InstalmentCodeEnum.OperationTypeCDA);

                        if (responseData == null || responseData.Any(i => i.IsSuccess) == false)
                        {
                            OperationRequest request = new OperationRequest
                            {
                                AccountNumber = instalmentLoan.AccountNumber,
                                Amount = (long)instalmentLoanDetail.TransactionAmount,
                                OriginatorRefnum = instalmentLoanDetail.TransactionId,
                                Type = OperationTypeEnum.CDA_TRAN
                            };

                            result = new CMSSoapService(requestId).OperationRequest(request, out operId);
                        }

                        if (result || responseData != null && responseData.Any(i => i.IsSuccess))
                        {
                            result = PaymentContext.CMSInstalmentLoanUpdate(instalmentLoanDetail.InstalmentDetailId, false,
                                operId);
                        }

                        if (result)
                        {
                            instalmentLoanDetail.IsCDA = true;
                        }
                    }

                    //check all transaction CDA =  true
                    result = details.Any(i => i.IsCDA == false) == false;
                }
                else if(instalmentLoan.InvoiceID != 0)
                {
                    //check CDA invoice
                    List<InstalmentLoanStatus> responseData = TransactionContext.GetInstalmentLoanStatus(instalmentLoan.AccountNumber,
                        instalmentLoan.InvoiceID.ToString(), InstalmentCodeEnum.OperationTypeCDA);

                    if (responseData == null || responseData.Any(i => i.IsSuccess) == false)
                    {
                        OperationRequest request = new OperationRequest
                        {
                            AccountNumber = instalmentLoan.AccountNumber,
                            Amount = instalmentLoan.Amount,
                            OriginatorRefnum = instalmentLoan.InvoiceID.ToString(),
                            Type = OperationTypeEnum.CDA_INVOICE
                        };

                        result = new CMSSoapService(requestId).OperationRequest(request, out operId);
                    }
                }

                if (result)
                {
                    result = PaymentContext.CMSInstalmentLoanUpdate(instalmentLoan.InstalmentId, true, operId,
                        TransactionStatusEnum.Active);
                    if (result && instalmentLoan.IsCreateFile == false)
                    {
                        //check DPP
                        List<InstalmentLoanStatus> responseData = TransactionContext.GetInstalmentLoanStatus(instalmentLoan.AccountNumber,
                            instalmentLoan.InvoiceID.ToString(), InstalmentCodeEnum.OperationTypeDPP);

                        if (responseData == null || responseData.Any(i => i.IsSuccess) == false)
                        {
                            result = CreateBatchFile(instalmentLoan, false, out string filePath);
                            if (FunctionBase.IsNullOrWhiteSpace(filePath) == false && File.Exists(filePath))
                            {
                                result = PaymentContext.CMSInstalmentLoanUpdate(instalmentLoan.InstalmentId, true, operId,
                                    TransactionStatusEnum.Active, false, true, filePath);
                            }
                        }

                        if (result)
                        {
                            result = PaymentContext.CMSInstalmentLoanUpdate(instalmentLoan.InstalmentId, true, operId,
                                TransactionStatusEnum.Active, true);
                        }

                        if (result && instalmentLoan.Fee > 0)
                        {
                            CreateBatchFile(instalmentLoan, true, out _);
                        }
                    }
                    else
                    {
                        responseMessage = instalmentLoan.IsCreateFile ? "InstalmentLoan file Existed" : "CMSInstalmentLoanUpdate fail";
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static bool IsInValidData(InstalmentLoansRequestData requestData, out string responseMessage, out string responseCode)
        {
            responseMessage = string.Empty;
            responseCode = ResponseEnum.BadRequest;
            if (requestData.TransactionRef.Length != 24
            || requestData.TransactionRef.StartsWith($"{DateTime.Now:yyMMdd}") == false)
            {
                responseCode = InstalmentCodeEnum.InvalidTransactionRef;
                responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                return true;
            }

            if (FunctionBase.HasAnyZeroOrNegative(
                requestData.Amount,
                requestData.Terms))
            {
                responseCode = InstalmentCodeEnum.InvalidAmountTerms;
                responseMessage = string.Format(InstalmentCodeEnum.GetDescription(responseCode), "Amount or Terms");
                return true;
            }

            if (FunctionBase.IsInvalidDate(requestData.FirstInvoice, "ddMMyyyy"))
            {
                responseCode = InstalmentCodeEnum.InvalidFirstInvoice;
                responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                return true;
            }

            if (requestData.TransactionInfo != null && requestData.InvoiceInfo != null
                || requestData.TransactionInfo == null && requestData.InvoiceInfo == null)
            {
                responseCode = InstalmentCodeEnum.InvalidObject;
                responseMessage = string.Format(InstalmentCodeEnum.GetDescription(responseCode), "TransactionInfo or InvoiceInfo");
                return true;
            }

            if (requestData.TransactionInfo != null && requestData.TransactionInfo.Count > 0 && requestData.Amount != requestData.TransactionInfo.Sum(t => t.TransactionAmount))
            {
                responseCode = InstalmentCodeEnum.InvalidTransactionAmount;
                responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                return true;
            }

            if (requestData.InvoiceInfo != null)
            {
                if (requestData.InvoiceInfo.InvoiceID <= 0)
                {
                    responseCode = InstalmentCodeEnum.InvalidInvoiceID;
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return true;
                }

                if (requestData.Amount != requestData.InvoiceInfo.TotalAmountDue)
                {
                    responseCode = InstalmentCodeEnum.InvalidTotalAmountDue;
                    responseMessage = InstalmentCodeEnum.GetDescription(responseCode);
                    return true;
                }
            }

            if (FunctionBase.IsNullOrWhiteSpace(
                requestData.AccountNumber,
                requestData.CardNumber))
            {
                responseMessage = "AccountNumber or CardNumber is not empty";
                return true;
            }

            return false;
        }

        private static bool CreateBatchFile(InstalmentLoanData instalmentLoan, bool isFee, out string filePath)
        {
            filePath = string.Empty;
            try
            {
                DateTime now = DateTime.Now;
                string originatorRefnum = string.Empty, fileName = string.Empty;
                string xmlInstalment = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                                   "<clearing xmlns=\"http://bpc.ru/sv/SVXP/clearing\">\n";
                string strNow = now.ToString("yyyy-MM-ddTHH:mm:ss");
                if (isFee)
                {
                    originatorRefnum = $"DPP{now:yyyyMMddHHmmssffff}";
                    fileName = $"svxp_DPP_Reg_Fee_{instalmentLoan.AccountNumber}_{FunctionBase.GetRandomNumber(5).PadLeft(5, '0')}.xml";
                    xmlInstalment += "<file_type>FLTP1700</file_type>";
                    xmlInstalment += $"\n{string.Format(PostInstalmentFeeFileContent, strNow, instalmentLoan.Fee, originatorRefnum, instalmentLoan.AccountNumber)}";
                }
                else
                {
                    originatorRefnum = instalmentLoan.TransactionRef;
                    fileName = $"svxp_purchase_{instalmentLoan.AccountNumber}_{instalmentLoan.Amount}_{FunctionBase.GetRandomNumber(5).PadLeft(5, '0')}.xml";
                    xmlInstalment += "<file_type>FLTPENTR</file_type>\n";
                    xmlInstalment += "<inst_id>1001</inst_id>";
                    xmlInstalment += $"\n{string.Format(PostInstalmentFileContent, strNow, instalmentLoan.Amount, originatorRefnum, instalmentLoan.CardNumber, instalmentLoan.InterestRate, instalmentLoan.Terms, instalmentLoan.FirstInvoice)}";
                }

                string storeFolder = FunctionBase.ConvertToPathFormat(
                        InstalmentFolderStorage +
                        now.ToString(PatternEnum.YearMonth) + "/" +
                        now.ToString(PatternEnum.Date));

                FunctionBase.CreateFolder(storeFolder);
                storeFolder = FunctionBase.ConvertToPathFormat(storeFolder);

                xmlInstalment += "\n</clearing>";
                filePath = $"{storeFolder}{fileName}";
                File.WriteAllText(filePath, xmlInstalment);
                UploadFile($"{storeFolder}{fileName}", fileName);

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError($"CreateBatchFile isFee is {isFee} for accountNumber {instalmentLoan.AccountNumber} by Batch Fail: {ex}");
                return false;
            }
        }

        private static bool UploadFile(string filePath, string fileName)
        {
            CMSService service = new CMSService(InstalmentCMSHost, InstalmentCMSUsername, InstalmentCMSPassword, InstalmentCMSPort);
            return service.UploadFile(filePath, fileName, InstalmentCMSFolder);
        }
    }
}
