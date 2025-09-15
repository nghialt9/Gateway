using System;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using Plugins.EContractGateway.Providers;
using Plugins.EContractGateway.Services;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ServiceGateway.Core.Business;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Models;
using ApplicationData = Plugins.EContractGateway.Models.ApplicationData;

namespace Plugins.EContractGateway.Business
{
    public static class EContractBusiness
    {
        public static readonly InsensitiveList ListCardTypeExceptions;

        public static readonly InsensitiveList ListBranches;
        public static readonly InsensitiveList ListSources;
        public static readonly InsensitiveList ListJunkEmails;
        public static readonly string[] ListOrderReferences;

        public static readonly string NotificationTemplate;
        public static readonly int EContractTimeDelay;

        public static readonly InsensitiveList ListCardNonInsurances;
        public static readonly InsensitiveList ListCardFasmo06s;

        static EContractBusiness()
        {
            ListCardTypeExceptions = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardTypeExceptions);
            ListBranches = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListEContractBranches);
            ListSources = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListEContractSources);
            ListJunkEmails = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListJunkEmails);
            ListOrderReferences = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListOrderReferences).ToArray();

            NotificationTemplate = PluginSetting.Get(PluginSettingEnum.NotificationTemplate);

            ListCardNonInsurances = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardNonInsurances);
            ListCardFasmo06s = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ListCardFasmo06s);
            EContractTimeDelay = PluginSetting.Get<int>(PluginSettingEnum.EContractTimeDelay);
        }


        #region EContract

        public static bool IsApplyEContract(string sourceCode, string branchCode, string cardTypeException)
        {
            return (ListCardTypeExceptions.Contains(cardTypeException) == false) &&
                   (ListSources.Count == 0 || ListSources.Contains(sourceCode)) &&
                   (ListBranches.Count == 0 || ListBranches.Contains(branchCode));
        }

        /// <summary>
        ///     Create EContract
        /// </summary>
        public static bool CreateEContract(
            string requestID,
            string cifNumber,
            string cardType,
            string accountNumber,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            // Deduplicate Created
            EContractData eContract = QueryEContract(cifNumber);
            if (eContract != null)
            {
                // Customer already has created e-contract on Savis
                return true;
            }
            ApplicationData application = null;
            if (CardTypeEnum.Fasmo06Loans.Contains(cardType))
            {
                application = ApplicationBusiness.QueryApplicationFasmo(cifNumber);

                LoanApplicationData loanApplication = LoanApplicationContext.QueryLoanApplication(application.ApplicationNumber);
                application.Term = loanApplication?.LoanDuration ?? 0;
                application.OldIdentityNumber = loanApplication?.OldIdentityNumber ?? string.Empty;

            }
            else
            {
                application = ApplicationBusiness.QueryApplication(cifNumber, accountNumber);
            }
            if (application == null)
            {
                responseMessage = "Loan Application not found.";
                return false;
            }

            if (IsApplyEContract(application.SourceType, application.BranchCode, application.CardTypeCode) == false)
            {
                responseMessage = $"Invalid Source {application.SourceType} or Branch {application.BranchCode} or Card type exception {application.CardTypeCode}.";
                return false;
            }

            string[] exceptListCardType = ListCardFasmo06s.Concat(ListCardNonInsurances).ToArray();

            if (!FunctionBase.IsInArray(application.CardTypeCode, exceptListCardType))
            {
                // Thêm công ty bảo hiểm vào eContract
                if (!FunctionBase.IsNullOrWhiteSpace(application?.RegionCode ?? ""))
                {
                    // Convert 1->01, 10->10, 100->100
                    string newRegionCode = application.RegionCode.PadLeft(2, '0');
                    newRegionCode = $"DVS{newRegionCode}";
                    SaleRegionData saleRegion = GeneralContext.GetByRegionCode(newRegionCode);
                    application.InsuranceCompany = saleRegion?.CompanyName ?? "";
                    application.InsuranceCompanyCode = saleRegion?.CompanyCode ?? "";
                }
            }

            // Insert database
            ApplicationContractData contract = application.ToContract();

            if (InsertEContract(contract, out eContract) == false)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "Insert database failure.";
                return false;
            }

            bool result = new SavisService(requestID)
                .CreateEContract(contract, out SavisEContractCreateResponseData response);

            if (result == false)
            {
                //wait before API queryEContract
                Thread.Sleep(EContractTimeDelay);
                bool resultQuery = GetEContract(requestID, cifNumber, null, out EContractResultData responseQuery, out responseCode, out responseMessage);
                if (resultQuery == false)
                {
                    eContract.IsDelete = true;
                    UpdateEContract(eContract);
                    return false;
                }
            }

            // Update database
            SavisDocumentResponse document = response.Data.ListDocument.FirstOrDefault();
            long signExpireDateTime = document?.SignExpireDateTime ?? 0;

            eContract.EContractStatus = DocumentStatusEnum.Processing;
            eContract.EContractStatusName = document?.EContractStatusName;
            eContract.EContractBatch3rdID = response.Data.DocumentBatch3rdId;
            eContract.EContractBatchCode = response.Data.DocumentBatchCode;
            eContract.EContractCode = document?.DocumentCode;
            eContract.Step = StepEnum.EContractInProcess;
            eContract.State = document?.State;
            eContract.SignExpireDateTime = signExpireDateTime;
            CreateAsyncTask(
                requestID, "Update EContract",
                () => UpdateEContract(eContract, ActionEnum.Create, requestID, response));

            if (application.IsEmbossedCard)
            {
                CreateAsyncTask(
                    requestID, "Send Notification",
                    () => SendNotify(requestID, application.PhoneNumber, application.EmbossingName));
            }

            return true;
        }

        /// <summary>
        ///     Get EContract
        /// </summary>
        public static bool GetEContract(
            string requestID,
            string cifNumber,
            string loanType,
            out EContractResultData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            responseContent = null;
            responseCode = ResponseEnum.NotFound;
            responseMessage = string.Empty;

            // Query database
            CustomerData customer = QueryCustomer(cifNumber, loanType);
            if (customer?.EContract == null)
            {
                return false;
            }

            List<string> documentTypeCodes = new List<string>();

            if (LoanTypeEnum.FASMO06_DISBURSEMENT == customer.EContract.LoanType)
            {
                documentTypeCodes.Add(DocumentTypeCodeEnum.DISBURSEMENT);
            }
            else if (LoanTypeEnum.FASMO06 == customer.EContract.LoanType)
            {
                documentTypeCodes.Add(DocumentTypeCodeEnum.FASMO06);
            }
            /*
            bool result = new SavisService(requestID)
                .QueryEContract(cifNumber, documentTypeCodes, out SavisEContractQueryResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }
            */
            string[] loanTypes = new string[] { LoanTypeEnum.FASMO06, LoanTypeEnum.FASMO06_DISBURSEMENT };
            if (FunctionBase.IsInArray(customer?.EContract.LoanType, loanTypes))
            {
                CustomerDisbursementData disbursement = DisbursementBusiness.GetByEContractCode(customer?.EContract.EContractCode);
                if (customer?.EContract.LoanType == LoanTypeEnum.FASMO06_DISBURSEMENT &&
                    disbursement == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    return false;
                }
                //responseContent = BuildEContract(customer, response.Data, disbursement);

                // Query thời gian cho vay
                LoanApplicationData loanApplication = LoanApplicationContext.QueryLoanApplication(customer.ApplicationNumber);
                int? loanDuration = loanApplication?.LoanDuration ?? 0;
                responseContent.CardEffectiveTime = $"{loanDuration} tháng";

            }
            else
            {
                // Rebuild model
                responseContent = BuildEContract(customer, null);
                //responseContent = BuildEContract(customer, response.Data);
            }

            // Update response to database
            EContractData eContract = customer.EContract;
            CreateAsyncTask(
                requestID, "Update eContract",
                () => UpdateEContract(eContract));

            return true;
        }

        /// <summary>
        ///     Build EContract result
        /// </summary>
        private static EContractResultData BuildEContract(
            CustomerData customer,
            EContractQueryData response)
        {
            string cifNumber = customer.CIFNumber;
            EContractData eContract = customer.EContract;

            EContractResultData result = new EContractResultData();
            result.CIFNumber = cifNumber;
            result.AccountNumber = customer.AccountNumber;
            //result.MapMetaValue(response.ListMetaData);
            result.CustomerDevice = customer.Device;
            result.LoanType = eContract.LoanType;

            EFormResultData eFormResult = BuildEForm(customer.EForm);
            result.EFormCode = eFormResult.EFormCode;
            result.EFormStatus = eFormResult.EFormStatus;
            result.EFormFilePreview = eFormResult.EFormFilePreview;
            result.EFormImagePreview = eFormResult.EFormImagePreview;

            if (customer.EForm != null && customer.EForm.EFormStatus == DocumentStatusEnum.Processing)
            {
                CreateAsyncTask(FunctionBase.GetGUID(), "Update EForm File",
                    () =>
                    {
                        int i = 0;
                        while (true)
                        {
                            bool resultEForm = new SavisService(FunctionBase.GetGUID())
                                .CreateEForm(customer.EForm.CIFNumber, out SavisEFormCreateResponseData responseEFrom);

                            if (resultEForm)
                            {
                                customer.EForm.EFormStatus = responseEFrom.Data.DocumentStatus;
                                EContractContext.UpdateEForm(customer.EForm);
                                break;
                            }

                            Thread.Sleep(1000);
                            if (i++ >= 30)
                            {
                                break;
                            }
                        }
                    });
            }

            result.EContractCode = customer.EContract.EContractCode;//response.DocumentCode;
            result.EContractStatus = customer.EContract.EContractStatus;// response.DocumentStatus;
            result.EContractStatusName = customer.EContract.EContractStatusName; //response.DocumentStatusName;
            result.FileUrl = customer.EContract.FileUrl;//response.FilePreviewUrl;
            result.State = customer.EContract.State;// response.State;
            result.SignExpireAtDate = customer.EContract.SignExpireAtDate.ToString();// response.SignExpireAtDate;
            result.LastReason = result.EContractStatus == DocumentStatusEnum.Cancel && //response.DocumentStatus == DocumentStatusEnum.Cancel &&
                                result.State == DocumentStateEnum.WaitForCustomerSign //response.State == DocumentStateEnum.WaitForCustomerSign
                ? result.LastReason //response.LastReasonReject
                : null;

            int step = StepEnum.GetStep(result.EContractStatus, result.State);
            result.Step = step;

            // Hard last reason if expire
            if (StepEnum.IsExpireStep(
                result.EContractStatus, result.State, result.SignExpireAtDateTime,
                out int? expireStep, out string _))
            {
                result.Step = expireStep;
            }

            // Get next step from current exist step
            result.NextStep = customer.IsSignEForm ? StepEnum.EContractRequestSign : StepEnum.EFormCreate;

            // Receive below state mean already pass waiting notify result case
            if (result.State == DocumentStateEnum.WaitForAppraisal ||
                result.State == DocumentStateEnum.WaitForCompanySign ||
                result.EContractStatus == DocumentStatusEnum.Done)
            {
                result.NextStep = step.GetNextStep();
            }

            // Customer submit confirm otp, but waiting notify result
            if (customer.IsSignEContract &&
                result.State == DocumentStateEnum.WaitForCustomerSign)
            {
                result.NextStep = StepEnum.EContractProcessSign;
            }
            /*
            // Convert URL and Pre-signed URL
            ConvertUrl(
                eContract.FileUrl, eContract.ListImagePreviewUrl,
                eContract.EContractFilePreview, eContract.EContractImagePreview,
                response.FilePreviewUrl, response.ListImagePreview,
                cifNumber, "EContract",
                out string filePreview,
                out string imagePreview);
            */
            result.EContractFilePreview = AmazonBusiness.GetPreSignedUrl(eContract.EContractFilePreview); //AmazonBusiness.GetPreSignedUrl(filePreview);
            result.EContractImagePreview = AmazonBusiness.GetPreSignedUrl(eContract.EContractImagePreview); //AmazonBusiness.GetPreSignedUrl(imagePreview);

            // Update response data
            eContract.Step = step;
            eContract.EContractCode = result.EContractCode;
            eContract.EContractStatus = result.EContractStatus;
            eContract.EContractStatusName = result.EContractStatusName;
            eContract.FileUrl = result.FileUrl;
            eContract.ListImagePreviewUrl = eContract.ListImagePreviewUrl;// FunctionBase.Serialize(response.ListImagePreview);
            //eContract.EContractFilePreview = filePreview;
            //eContract.EContractImagePreview = imagePreview;
            eContract.State = result.State;
            eContract.SignExpireDateTime = result.SignExpireDateTime;
            eContract.LastReason = eContract.LastReason; //response.LastReasonReject;
            eContract.IsFinish = eContract.EContractStatus == DocumentStatusEnum.Done;

            return result;
        }

        /// <summary>
        ///     Build EContract result
        /// </summary>
        private static EContractResultData BuildEContract(
            CustomerData customer,
            EContractQueryData response,
            CustomerDisbursementData disbursementData)
        {
            string cifNumber = customer.CIFNumber;
            EContractData eContract = customer.EContract;

            EContractResultData result = new EContractResultData();
            result.CIFNumber = cifNumber;
            result.AccountNumber = customer.AccountNumber;
            result.MapMetaValue(response.ListMetaData);
            result.CustomerDevice = customer.Device;
            result.LoanType = eContract.LoanType;

            EFormResultData eFormResult = BuildEForm(customer.EForm);
            result.EFormCode = eFormResult.EFormCode;
            result.EFormStatus = eFormResult.EFormStatus;
            result.EFormFilePreview = eFormResult.EFormFilePreview;
            result.EFormImagePreview = eFormResult.EFormImagePreview;

            if (customer.EForm != null && customer.EForm.EFormStatus == DocumentStatusEnum.Processing)
            {
                CreateAsyncTask(FunctionBase.GetGUID(), "Update EForm File",
                    () =>
                    {
                        int i = 0;
                        while (true)
                        {
                            bool resultEForm = new SavisService(FunctionBase.GetGUID())
                                .CreateEForm(customer.EForm.CIFNumber, out SavisEFormCreateResponseData responseEFrom);

                            if (resultEForm)
                            {
                                customer.EForm.EFormStatus = responseEFrom.Data.DocumentStatus;
                                EContractContext.UpdateEForm(customer.EForm);
                                break;
                            }

                            Thread.Sleep(1000);
                            if (i++ >= 30)
                            {
                                break;
                            }
                        }
                    });
            }

            result.EContractCode = response.DocumentCode;
            result.EContractStatus = response.DocumentStatus;
            result.EContractStatusName = response.DocumentStatusName;
            result.FileUrl = response.FilePreviewUrl;
            result.State = response.State;
            result.SignExpireAtDate = response.SignExpireAtDate;
            result.LastReason = response.DocumentStatus == DocumentStatusEnum.Cancel &&
                                response.State == DocumentStateEnum.WaitForCustomerSign
                ? response.LastReasonReject
                : null;

            int step = StepEnum.GetStep(result.EContractStatus, result.State);
            result.Step = step;

            // Hard last reason if expire
            if (StepEnum.IsExpireStep(
                result.EContractStatus, result.State, result.SignExpireAtDateTime,
                out int? expireStep, out string _))
            {
                result.Step = expireStep;
            }

            // Get next step from current exist step
            result.NextStep = customer.IsSignEForm ? StepEnum.EContractRequestSign : StepEnum.EFormCreate;

            // Receive below state mean already pass waiting notify result case
            if (result.State == DocumentStateEnum.WaitForAppraisal ||
                result.State == DocumentStateEnum.WaitForCompanySign ||
                result.EContractStatus == DocumentStatusEnum.Done)
            {
                result.NextStep = step.GetNextStep();
            }

            // Customer submit confirm otp, but waiting notify result
            if (customer.IsSignEContractDisbursement &&
                result.State == DocumentStateEnum.WaitForCustomerSign)
            {
                result.NextStep = StepEnum.EContractProcessSign;
            }

            // Convert URL and Pre-signed URL
            string filename = $"EContract_" + FunctionBase.GetCurrentDateTime();
            ConvertUrl(
                eContract.FileUrl, eContract.ListImagePreviewUrl,
                eContract.EContractFilePreview, eContract.EContractImagePreview,
                response.FilePreviewUrl, response.ListImagePreview,
                cifNumber, filename,
                out string filePreview,
                out string imagePreview);

            result.EContractFilePreview = AmazonBusiness.GetPreSignedUrl(filePreview);
            result.EContractImagePreview = AmazonBusiness.GetPreSignedUrl(imagePreview);

            // Disbursement
            if (disbursementData != null)
            {
                switch (disbursementData.Status)
                {
                    case DisbursementStatusEnum.Init:
                        result.NextStep = StepEnum.EFormCreate;
                        break;
                    case DisbursementStatusEnum.SignRejected:
                        result.NextStep = StepEnum.EContractInProcess;
                        break;
                    case DisbursementStatusEnum.SendBack:
                        result.NextStep = StepEnum.CardActive;
                        break;
                }
                result.RequestCreditAmount = disbursementData.RequestCreditAmount;
                result.DisbursementID = disbursementData.DisbursementID;
            }

            // Update response data
            eContract.Step = step;
            eContract.EContractCode = result.EContractCode;
            eContract.EContractStatus = result.EContractStatus;
            eContract.EContractStatusName = result.EContractStatusName;
            eContract.FileUrl = result.FileUrl;
            eContract.ListImagePreviewUrl = FunctionBase.Serialize(response.ListImagePreview);
            eContract.EContractFilePreview = filePreview;
            eContract.EContractImagePreview = imagePreview;
            eContract.State = result.State;
            eContract.SignExpireDateTime = result.SignExpireDateTime;
            eContract.LastReason = response.LastReasonReject;
            eContract.IsFinish = eContract.EContractStatus == DocumentStatusEnum.Done;

            return result;
        }


        public static bool RemoveEContract(
            string requestID,
            string cifNumber,
            string loanType,
            string reason,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(cifNumber, loanType);
            EContractData eContract = customer?.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            // Call EContract system
            bool result = new SavisService(requestID)
                .DeleteEContract(eContract.EContractCode, reason, out SavisEContractDeleteResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Update result
            if (loanType == LoanTypeEnum.FASMO06_DISBURSEMENT)
            {
                customer.IsSignEContractDisbursement = false;
            }
            else
            {
                customer.IsSignEContract = false;
            }
            UpdateCustomer(customer);

            eContract.IsDelete = true;
            eContract.LastReason = reason;
            UpdateEContract(eContract, ActionEnum.Delete, requestID, response);
            return true;
        }

        /// <summary>
        ///     Delete eContract
        /// </summary>
        public static bool DeleteEContract(
            string requestID,
            string cifNumber,
            string reason,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(cifNumber);
            EContractData eContract = customer?.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            // Check Card Status
            bool result = CMSBusiness.QueryCustomer(
                requestID, customer.CIFNumber,
                out CMSCustomerData card,
                out _, out _);

            if (result)
            {
                responseMessage = "Khách hàng đã ký econtract.";
                return false;
            }

            // nếu step == 0, update = 1 & call create EContract
            if (eContract.Step == 0 && eContract.IsDelete == false)
            {
                eContract.IsDelete = true;
                UpdateEContract(eContract);
            }
            else
            {
                // Call EContract system
                result = new SavisService(requestID)
                    .DeleteEContract(eContract.EContractCode, reason, out SavisEContractDeleteResponseData response);
                if (result == false)
                {
                    responseMessage = response?.Message;
                    return false;
                }

                // Update result
                customer.IsSignEContract = false;
                UpdateCustomer(customer);

                eContract.IsDelete = true;
                eContract.LastReason = reason;
                UpdateEContract(eContract, ActionEnum.Delete, requestID, response);

                // Reset CRM ticket
                CreateAsyncTask(requestID, "Reset CRM Ticket",
                    () => CRMBusiness.ResetTicket(requestID, cifNumber));
            }

            // Create new EContact
            return CreateEContract(requestID, cifNumber, null, customer.AccountNumber, out responseCode, out responseMessage);
        }

        /// <summary>
        ///     Reject Sign eContract
        /// </summary>
        public static bool RejectSignEContract(
            EContractSignRejectRequestData requestContent,
            out string responseCode,
            out string responseMessage)
        {
            string requestID = requestContent.RequestID;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            EContractData eContract = QueryEContract(requestContent.CIFNumber, requestContent.LoanType);
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            requestContent.EContractCode = eContract.EContractCode;

            bool result = new SavisService(requestID)
                .RejectSignEContract(requestContent, out SavisEContractSignRejectResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Update result
            eContract.LastReason = requestContent.Reason;
            eContract.EContractStatus = DocumentStatusEnum.Cancel;
            eContract.State = DocumentStateEnum.WaitForCustomerSign;
            eContract.Step = StepEnum.EContractRejectSign;
            CreateAsyncTask(
                requestContent.RequestID, "Update EContract",
                () => UpdateEContract(eContract, ActionEnum.SignReject, requestID, response));

            return true;
        }

        /// <summary>
        ///     Sign eContract
        /// </summary>
        public static bool RequestSignEContract(
            string requestID,
            EContractSignRequestData requestContent,
            out EContractResultData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            responseContent = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(requestContent.CIFNumber, requestContent.LoanType);
            EContractData eContract = customer.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            if (customer.IsSignEForm == false)
            {
                responseMessage = eContract.Step.GetStepDescription();
                return false;
            }

            CustomerDeviceData eSignDevice = customer.Device;
            if (IsInvalidDevice(requestContent.DeviceInfo, requestContent.Location, eSignDevice))
            {
                responseMessage = "Thiết bị ký hợp đồng không hợp lệ.";
                return false;
            }

            // Request to sign a contract
            requestContent.EContractCode = eContract.EContractCode;
            bool result = new SavisService(requestID)
                .RequestSignEContract(requestContent, out SavisEContractSignResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Only insert cache redis device and request otp on SUCCESS
            InsertDeviceToCache(customer, requestContent, response.Data);

            // Response
            responseContent = new EContractResultData();
            responseContent.IsSuccess = true;
            responseContent.EContractCode = eContract.EContractCode;
            responseContent.NextStep = StepEnum.EContractConfirmSign; // Get next step from current exist step

            // Update EContract
            eContract.State = DocumentStateEnum.WaitForCustomerSign;
            eContract.SignatureURL = requestContent.SignatureURL;
            CreateAsyncTask(requestID, "Update EContract",
                () => UpdateEContract(eContract, ActionEnum.SignRequest, requestID, response));

            return true;
        }

        /// <summary>
        ///     Confirm Sign EContract
        /// </summary>
        public static bool ConfirmSignEContract(
            EContractSignConfirmData requestContent,
            out EContractResultData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            string requestID = requestContent.RequestID;
            responseContent = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(requestContent.CIFNumber, requestContent.LoanType);
            EContractData eContract = customer.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            CustomerDeviceData device = customer.Device;
            if (device == null)
            {
                responseMessage = "Thiết bị ký hợp đồng không hợp lệ.";
                return false;
            }

            DeviceCacheData signDevice = GetDeviceFromCache(customer.PhoneNumber);
            if (signDevice == null)
            {
                responseMessage = "Không tìm thấy thông tin thiết bị ký.";
                return false;
            }

            requestContent.DeviceID = signDevice.DeviceId;
            requestContent.PartnerRequestID = signDevice.PartnerRequestId;
            requestContent.SadRequestID = signDevice.SadRequestId;
            requestContent.JWT = signDevice.JWT;

            bool result = new SavisService(requestID)
                .ConfirmSignEContract(
                    customer,
                    requestContent,
                    out SavisEContractSignConfirmResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            //check nếu là onmi thì call api update
            LoanApplicationData loanApplication = LoanApplicationContext.QueryLoanApplication(customer.ApplicationNumber);
            int? source = loanApplication?.Source;
            if (source.HasValue)
            {
                CreateAsyncTask(requestID, "CMS Create Account",
                    () =>
                    {
                        //call create cms
                        if (source.Value == LoanApplicationEnum.VAPP)
                        {
                            new VCASService(requestID).CMSCreate(requestContent.CIFNumber, customer.ApplicationNumber);
                        }
                        else
                        {
                            Dictionary<string, string> data = new Dictionary<string, string>();
                            data.Add(PluginFieldEnum.ApplicationNumber, customer.ApplicationNumber);
                            data.Add(PluginFieldEnum.Source, source.Value.ToString());
                            data.Add(PluginFieldEnum.PreviousSource, loanApplication.PreviousSource.ToString());

                            RequestData requestInfo = new RequestData();
                            requestInfo.Function = FunctionAPIEnum.ApplicationCMSCreate;
                            requestInfo.Data = FunctionBase.Serialize(data);

                            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                            LogController.LogTrace(requestID, $"ApplicationCMSCreate: {responseInfo.Data}");
                        }

                    });

                if (source.Value == LoanApplicationEnum.SourceVnpay)
                {
                    EContractUpdateData requestUpdate = new EContractUpdateData();
                    requestUpdate.CIFNumber = requestContent.CIFNumber;
                    requestUpdate.Status = ActionEnum.Approve;
                    requestUpdate.Reason = PluginFieldEnum.TinApp;
                    requestUpdate.RequestID = requestID;
                    bool updateStatus = UpdateEContractStatus(requestUpdate, out responseCode, out responseMessage);
                    if (!updateStatus)
                    {
                        return false;
                    }
                }

            }

            // Response to Client
            responseContent = new EContractResultData();
            responseContent.IsSuccess = true;
            responseContent.EContractCode = eContract.EContractCode;

            // Update result
            customer.IsSignEContract = true;
            if (LoanTypeEnum.FASMO06_DISBURSEMENT == requestContent.LoanType)
            {
                customer.IsSignEContractDisbursement = true;
            }
            eContract.State = DocumentStateEnum.WaitForCustomerSign;
            CreateAsyncTask(requestID, "Update EContract",
                () =>
                {
                    UpdateCustomer(customer);
                    UpdateEContract(eContract, ActionEnum.SignConfirm, requestID, response);
                });

            return true;
        }

        /// <summary>
        ///     Renew OTP
        /// </summary>
        /// <returns></returns>
        public static bool RenewOTP(
            string requestID,
            string cifNumber,
            string loanType,
            out EContractResultData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            responseContent = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(cifNumber, loanType);
            EContractData eContract = customer.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            CustomerDeviceData device = customer.Device;
            if (device == null)
            {
                responseMessage = "Thiết bị ký hợp đồng không hợp lệ";
                return false;
            }

            DeviceCacheData signDevice = GetDeviceFromCache(customer.PhoneNumber);
            if (signDevice == null)
            {
                responseMessage = "Không tìm thấy thông tin thiết bị ký.";
                return false;
            }

            bool result = new SavisService(requestID)
                .RenewOTP(signDevice.PartnerRequestId, out SavisEContractRenewOTPResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            responseContent = new EContractResultData();
            responseContent.IsSuccess = true;
            responseContent.EContractCode = eContract.EContractCode;

            return true;
        }

        /// <summary>
        ///     Update EContract Status
        /// </summary>
        public static bool UpdateEContractStatus(
            EContractUpdateData requestContent,
            out string responseCode,
            out string responseMessage)
        {
            string requestID = requestContent.RequestID;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            string cifNumber = requestContent.CIFNumber;
            string action = requestContent.Status;
            string reason = requestContent.Reason;

            CustomerData customer = QueryCustomer(cifNumber);
            EContractData eContract = customer.EContract;
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            if (requestContent.Reason != PluginFieldEnum.TinApp && eContract.Step != StepEnum.EContractCompleteSign)
            {
                responseMessage = "Trạng thái hợp đồng không hợp lệ.";
                return false;
            }

            bool result;
            SavisBaseResponseData response;
            SavisService service = new SavisService(requestID);
            switch (action)
            {
                case ActionEnum.Reject:
                    result = service.RejectEContract(eContract.EContractCode, reason, out response);
                    break;

                default:
                    result = service.ApproveEContract(eContract.EContractCode, out response);
                    break;
            }

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Update EContract
            switch (action)
            {
                case ActionEnum.Approve:
                    eContract.EContractStatus = DocumentStatusEnum.Processing;
                    eContract.Status = ActionEnum.Approve;
                    eContract.State = DocumentStateEnum.WaitForCompanySign;
                    eContract.Step = StepEnum.VCApprove;
                    break;

                default:
                    eContract.EContractStatus = DocumentStatusEnum.Cancel;
                    eContract.Status = ActionEnum.Reject;
                    eContract.State = DocumentStateEnum.WaitForAppraisal;
                    eContract.Step = StepEnum.VCReject;
                    eContract.LastReason = reason;
                    break;
            }
            CreateAsyncTask(requestID, "Update EContract",
                () => UpdateEContract(eContract, action, requestID, response));

            return true;
        }


        public static EContractData QueryEContract(string cifNumber, string loanType = "")
        {
            return EContractContext.QueryEContract(cifNumber, loanType);
        }

        /// <summary>
        ///     Insert draft eContract before call create
        /// </summary>
        private static bool InsertEContract(
            ApplicationContractData contract,
            out EContractData eContract)
        {
            CustomerData customer = new CustomerData();
            customer.CIFNumber = contract.CIFNumber.ToString();
            customer.AccountNumber = contract.AccountNumber;
            customer.SaleConsultant = contract.SaleName;
            customer.ApplicationNumber = contract.ApplicationNumber;
            customer.FullName = contract.FullName;
            customer.Email = contract.Email;
            customer.PhoneNumber = contract.PhoneNumber;
            customer.IdentityNumber = contract.IdentityNumber;
            customer.CardMark = contract.CardMark;
            customer.CardType = contract.CardTypeCode;
            EContractContext.InsertOrUpdateCustomer(customer);

            eContract = new EContractData();
            eContract.CIFNumber = contract.CIFNumber.ToString();
            eContract.AccountNumber = contract.AccountNumber;
            eContract.Step = StepEnum.Draft;
            eContract.WorkFlowCode = contract.WorkFlowCode;
            eContract.State = DocumentStateEnum.WaitForCustomerSign;
            eContract.EContractStatus = DocumentStatusEnum.Draft;
            eContract.EContractName = contract.DocumentName;
            eContract.EContractTypeCode = contract.DocumentTypeCode;
            eContract.DateTimeCreate = FunctionBase.GetDateTimeModify();
            eContract.LoanType = contract.LoanType;
            eContract.InsuranceCompanyCode = contract.InsuranceCompanyCode;
            return EContractContext.InsertEContract(eContract);
        }

        private static void UpdateEContract(
            EContractData eContract,
            string action,
            string requestID,
            SavisBaseResponseData response)
        {
            EContractDetailData record = new EContractDetailData();
            record.Action = action;
            record.RequestID = requestID;
            record.Reason = eContract.LastReason;
            record.State = eContract.State;
            record.EContractStatus = eContract.EContractStatus;
            record.EContractStatusName = eContract.EContractStatusName;
            record.EContractName = eContract.EContractName;
            record.EContractCode = eContract.EContractCode;
            record.SignatureURL = eContract.SignatureURL;
            record.EContract3rdID = eContract.EContractBatch3rdID;
            record.SignExpireDateTime = eContract.SignExpireDateTime;
            record.TraceID = response.TraceId;
            record.StatusCode = response.Code;
            record.Description = response.Message;

            eContract.Records.Add(record);
            EContractContext.UpdateEContract(eContract);
        }

        private static void UpdateEContract(EContractData eContract)
        {
            EContractContext.UpdateEContract(eContract);
        }

        #endregion

        #region EForm

        /// <summary>
        ///     Create EForm
        /// </summary>
        public static bool CreateEForm(
            string requestID,
            string cifNumber,
            string loanType,
            out EFormResultData data,
            out string responseCode,
            out string responseMessage)
        {
            data = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            // Query database first
            CustomerData customer = QueryCustomer(cifNumber, loanType);
            if (customer?.EContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            // Customer only create eForm once, not insert again
            if (customer.EForm != null)
            {
                data = BuildEForm(customer.EForm);
                return true;
            }

            // Call API Create EForm
            bool result = new SavisService(requestID)
                .CreateEForm(cifNumber, out SavisEFormCreateResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Insert draft e-form
            if (InsertEForm(cifNumber, loanType, out EFormData eForm) == false)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "Lỗi hệ thống.";
                return false;
            }

            // Response to client
            data = BuildEForm(eForm, response.Data);

            // Update result
            CreateAsyncTask(requestID, "Update EForm",
                () => UpdateEForm(eForm, ActionEnum.Create, requestID, response));

            return true;
        }

        private static void GetEForm(string requestID, EFormData eForm)
        {
            bool result = new SavisService(requestID)
                .CreateEForm(eForm.CIFNumber, out SavisEFormCreateResponseData response);

            if (result == false)
            {
                return;
            }

            // Update result
            BuildEForm(eForm, response.Data);
            EContractContext.UpdateEForm(eForm);
        }

        private static EFormResultData BuildEForm(EFormData eForm)
        {
            EFormResultData result = new EFormResultData();

            if (eForm != null)
            {
                result.EFormCode = eForm.EFormCode;
                result.EFormType = eForm.EFormType;
                result.EFormStatus = eForm.EFormStatus;
                result.EFormFilePreview = AmazonBusiness.GetPreSignedUrl(eForm.EFormFilePreview);
                result.EFormImagePreview = AmazonBusiness.GetPreSignedUrl(eForm.EFormImagePreview);
            }

            return result;
        }

        private static EFormResultData BuildEForm(
            EFormData eForm,
            EFormCreateData response)
        {
            // Covert file to private S3
            ConvertUrl(
                eForm.FileUrl, eForm.ListImagePreviewUrl,
                eForm.EFormFilePreview, eForm.EFormImagePreview,
                response.FilePreviewUrl, response.ListImagePreview,
                eForm.CIFNumber, "EForm",
                out string filePreviewUrl, out string imagePreviewUrl);

            eForm.EFormFilePreview = filePreviewUrl;
            eForm.EFormImagePreview = imagePreviewUrl;
            eForm.FileUrl = response.FilePreviewUrl;
            eForm.ListImagePreviewUrl = FunctionBase.Serialize(response.ListImagePreview);

            eForm.EFormType = response.EFormType;
            eForm.EFormCode = response.DocumentCode;
            eForm.EFormStatus = response.DocumentStatus;
            eForm.Consent = response.Consent;

            return BuildEForm(eForm);
        }

        ///// <summary>
        /////     Sign EForm
        ///// </summary>
        public static bool SignEForm(
            EFormSignRequestData requestContent,
            out EFormSignResponseData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            responseContent = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            CustomerData customer = QueryCustomer(requestContent.CIFNumber, requestContent.LoanType);
            if (customer?.EForm == null)
            {
                return false;
            }

            EFormData eForm = customer.EForm;
            SavisEFormSignResponseData response;
            if (eForm.EFormStatus == DocumentStatusEnum.Done)
            {
                response = new SavisEFormSignResponseData();
                responseMessage = "Khách hàng đã ký EForm.";
                goto End;
            }

            requestContent.EFormCode = eForm.EFormCode;
            bool result = new SavisService(requestContent.RequestID)
                .SignEForm(requestContent, out response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            End:
            // Response to Client
            responseContent = new EFormSignResponseData();
            responseContent.NextStep = StepEnum.EContractRequestSign;

            // Update result
            customer.IsSignEForm = true;
            if (LoanTypeEnum.FASMO06_DISBURSEMENT == requestContent.LoanType)
            {
                customer.IsSignEFormDisbursement = true;
            }
            eForm.EFormStatus = DocumentStatusEnum.Done;
            CreateAsyncTask(requestContent.RequestID, "Update EForm Signed",
                () => UpdateEFormSign(customer, requestContent, response));

            // Update new file preview and image preview cause it SAVIS async render file after sign
            CreateAsyncTask(requestContent.RequestID, "Update EForm File",
                () =>
                {
                    Thread.Sleep(5000);
                    GetEForm(requestContent.RequestID, eForm);
                });

            return true;
        }


        private static EFormData QueryEForm(string cifNumber)
        {
            return EContractContext.QueryEForm(cifNumber);
        }

        /// <summary>
        ///     Insert draft EForm
        /// </summary>
        private static bool InsertEForm(
            string cifNumber,
            string loanType,
            out EFormData eForm)
        {
            eForm = new EFormData();
            eForm.CIFNumber = cifNumber;
            // eForm.LoanType = loanType;
            eForm.EFormStatus = DocumentStatusEnum.Draft;
            eForm.DateTimeCreate = FunctionBase.GetDateTimeModify();

            return EContractContext.InsertEForm(eForm);
        }

        ///// <summary>
        /////     Update eForm create response
        ///// </summary>
        private static void UpdateEForm(
            EFormData eForm,
            string action,
            string requestID,
            SavisBaseResponseData response)
        {
            EFormDetailData record = new EFormDetailData();

            record.RequestID = requestID;
            record.Action = action;
            record.EFormType = eForm.EFormType;
            record.EFormCode = eForm.EFormCode;
            record.EFormStatus = eForm.EFormStatus;
            record.EFormUrl = eForm.FileUrl;
            record.TraceID = response.TraceId;
            record.StatusCode = response.Code;
            record.Description = response.Message;

            eForm.Records.Add(record);
            EContractContext.UpdateEForm(eForm);
        }

        private static void UpdateEFormSign(
            CustomerData customer,
            EFormSignRequestData request,
            SavisEFormSignResponseData response)
        {
            // Insert Device
            InsertDevice(customer.CIFNumber, request.DeviceInfo, request.Location, response);

            // Update Customer
            EContractContext.InsertOrUpdateCustomer(customer);

            // Update EForm
            UpdateEForm(customer.EForm, ActionEnum.SignConfirm, request.RequestID, response);
        }
        #endregion

        #region Customer

        public static CustomerData QueryCustomer(string cifNumber, string loanType = "")
        {
            try
            {
                return EContractContext.QueryCustomer(cifNumber, loanType);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }

        public static void UpdateCustomer(CustomerData customer)
        {
            EContractContext.InsertOrUpdateCustomer(customer);
        }

        #endregion

        #region Device

        /// <summary>
        ///     Update Device
        /// </summary>
        public static bool UpdateDevice(
            DeviceUpdateData requestContent,
            out EContractResultData responseContent,
            out string responseCode,
            out string responseMessage)
        {
            string requestID = requestContent.RequestID;
            responseContent = null;
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;

            EContractData eContract = QueryEContract(requestContent.CIFNumber);
            if (eContract == null)
            {
                responseMessage = "Không tìm thấy thông tin hợp đồng.";
                return false;
            }

            bool result = new SavisService(requestID)
                .UpdateDevice(requestContent, out SavisDeviceUpdateResponseData response);

            if (result == false)
            {
                responseMessage = response?.Message;
                return false;
            }

            // Response to Client
            responseContent = new EContractResultData();
            responseContent.IsSuccess = true;
            responseContent.EContractCode = eContract.EContractCode;
            responseContent.NextStep = StepEnum.EContractRequestSign; // Get next step from current exist step

            // Update result
            CreateAsyncTask(requestID, "Update Device",
                () => InsertDevice(
                    requestContent.CIFNumber,
                    requestContent.DeviceInfo,
                    requestContent.Location,
                    response));

            return true;
        }

        /// <summary>
        ///     Insert new device
        /// </summary>
        private static void InsertDevice(
            string cifNumber,
            DeviceData device,
            LocationData location,
            SavisBaseResponseData response)
        {
            long now = FunctionBase.GetDateTimeModify();

            CustomerDeviceData signDevice = new CustomerDeviceData();
            signDevice.CIFNumber = cifNumber;
            signDevice.TraceID = response.TraceId;
            signDevice.DeviceId = device.DeviceId;
            signDevice.DeviceName = device.DeviceName;
            signDevice.DeviceType = device.DeviceType;
            signDevice.AppType = device.AppType;
            signDevice.AppVersion = device.AppVersion;
            signDevice.AppName = device.AppName;
            signDevice.AppCodeName = device.AppCodeName;
            signDevice.Language = device.Language;
            signDevice.Latitude = location.Latitude;
            signDevice.Longitude = location.Longitude;
            signDevice.GeoLocation = location.GeoLocation;
            signDevice.DateTimeModify = now;
            signDevice.DateTimeCreate = now;

            EContractContext.InsertDevice(signDevice);
        }

        private static bool IsInvalidDevice(
            DeviceData currentDevice,
            LocationData location,
            CustomerDeviceData eSignDevice)
        {
            return currentDevice == null ||
                   location == null ||
                   eSignDevice == null ||
                   currentDevice.DeviceId != eSignDevice.DeviceId;
        }

        private static void InsertDeviceToCache(
            CustomerData customer,
            EContractSignRequestData request,
            EContractSignData response)
        {
            DeviceCacheData device = new DeviceCacheData();
            device.RequestID = request.RequestID;
            device.CIFNumber = request.CIFNumber;
            device.PhoneNumber = customer.PhoneNumber;
            device.AppCodeName = request.DeviceInfo.AppCodeName;
            device.AppName = request.DeviceInfo.AppName;
            device.AppVersion = request.DeviceInfo.AppVersion;
            device.DeviceId = request.DeviceInfo.DeviceId;
            device.DeviceName = request.DeviceInfo.DeviceName;

            device.PartnerRequestId = response.RequestID;
            device.SadRequestId = response.SADRequestID;
            device.JWT = response.JWT;

            CacheBase.Remove<DeviceCacheData>(device.PhoneNumber);
            CacheBase.Insert(device.PhoneNumber, device);
        }

        private static DeviceCacheData GetDeviceFromCache(string phoneNumber)
        {
            return CacheBase.Receive<DeviceCacheData>(phoneNumber);
        }

        #endregion

        /// <summary>
        ///     Run isolate task
        /// </summary>
        public static void CreateAsyncTask(
            string requestID,
            string functionName,
            ThreadStart thread)
        {
            // Async update DB
            TaskData registerTask = new TaskData(requestID, functionName, thread);
            TaskController.Enqueue(registerTask);
        }

        public static void ConvertUrl(
            string oldUrl,
            string oldImages,
            string oldFilePreview,
            string oldImagePreview,
            string newUrl,
            string[] images,
            string cifNumber,
            string fileName,
            out string filePreviewUrl,
            out string imagePreviewUrl)
        {
            filePreviewUrl = oldFilePreview;
            imagePreviewUrl = oldImagePreview;

            // PDF File
            oldUrl = oldUrl?.Split('?')[0];
            string rawUrl = newUrl.Split('?')[0];
            if (oldUrl != rawUrl ||
                string.IsNullOrWhiteSpace(filePreviewUrl))
            {
                filePreviewUrl = AmazonBusiness.ConvertFile(cifNumber, fileName, newUrl);
            }

            // Image Files
            if (images.Length == 0)
            {
                return;
            }

            List<string> listOldImages = new List<string>();
            if (string.IsNullOrWhiteSpace(oldImages) == false)
            {
                listOldImages = FunctionBase.Deserialize<List<string>>(oldImages);
            }

            oldUrl = listOldImages.FirstOrDefault()?.Split('?')[0];
            rawUrl = images[0].Split('?')[0];
            if (oldUrl != rawUrl ||
                string.IsNullOrWhiteSpace(imagePreviewUrl))
            {
                imagePreviewUrl = AmazonBusiness.MergeFiles(cifNumber, fileName, images);
            }
        }

        public static void SendNotify(string requestID, string phoneNumber, string embossName)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("FullName", embossName);

            string content = NotificationTemplate;
            foreach (KeyValuePair<string, string> pair in data)
            {
                content = content.Replace($"@{pair.Key}", pair.Value);
            }

            NotificationBusiness.SendNotification(requestID, phoneNumber, content);
        }

        //public static bool EContractSummaryQuery(
        //    string requestID,
        //    string cifNumber,
        //    out EContractSummaryData data,
        //    out string statusCode,
        //    out string message)
        //{
        //    data = null;
        //    statusCode = ResponseEnum.NotFound;
        //    message = string.Empty;

        //    data = new EContractSummaryData();
        //    CustomerData customer = CustomerQuery(cifNumber);
        //    data.IsEFormSigned = customer?.IsSignEForm ?? false;

        //    EContractData eContract = customer?.LatestActiveEContract;
        //    if (eContract != null)
        //    {
        //        data.IsContractOnline = true;
        //        data.IsContractSigned = eContract.Step == StepEnum.EContractCompleteSign;
        //        data.EContractCode = eContract.EContractCode;
        //        return true;
        //    }

        //    ApplicationContractData customerInfo = CustomerInfoQueryByCIF(requestID, cifNumber);
        //    data.IsContractOnline = IsApplyEContractCustomer(customerInfo);
        //    return true;
        //}

        ///// <summary>
        /////     OTP request to update device
        ///// </summary>
        ///// <param name="requestID"></param>
        ///// <param name="rawRequestID"></param>
        ///// <param name="cifNumber"></param>
        ///// <param name="accountNumber"></param>
        ///// <param name="tokenCode"></param>
        ///// <param name="statusCode"></param>
        ///// <param name="message"></param>
        ///// <returns></returns>
        //public static bool DeviceUpdateRequestOTP(
        //    string requestID,
        //    string rawRequestID,
        //    string cifNumber,
        //    string accountNumber,
        //    out DeviceUpdateRequestOTPResultData data,
        //    out string statusCode,
        //    out string message)
        //{
        //    data = null;
        //    statusCode = ResponseEnum.NotFound;

        //    CustomerData customer = CustomerQuery(cifNumber);
        //    EContractData eContract = customer?.LatestActiveEContract;
        //    if (eContract == null)
        //    {
        //        message = "Hợp đồng khách hàng không tồn tại";
        //        return false;
        //    }

        //    if (FunctionBase.IsInvalidPhoneNumber(customer.PhoneNumber))
        //    {
        //        message = "Số điện thoại khách hàng không hợp lệ!";
        //        return false;
        //    }

        //    bool result = OTPBusiness.SendOTP(
        //        requestID,
        //        rawRequestID,
        //        accountNumber,
        //        OTPActionEnum.DeviceUpdate,
        //        out string tokenCode,
        //        out _,
        //        out message);
        //    data = new DeviceUpdateRequestOTPResultData();
        //    data.TokenCode = tokenCode;
        //    data.NextStep = StepEnum.DeviceUpdate; // Get next step from current exist step
        //    return result;
        //}

        ///// <summary>
        /////     Update eContract
        ///// </summary>
        ///// <param name="customer"></param>
        ///// <returns></returns>
        //private static bool CustomerDataUpdate(CustomerData customer)
        //{
        //    return EContractContext.CustomerDataUpdate(customer);
        //}

        ///// <summary>
        /////     Get eContract or eForm Url
        ///// </summary>
        ///// <param name="requestID"></param>
        ///// <param name="cifNumber"></param>
        ///// <param name="documentType"></param>
        ///// <param name="data"></param>
        ///// <param name="statusCode"></param>
        ///// <param name="message"></param>
        ///// <returns></returns>
        //public static bool DocumentQuery(
        //    string requestID,
        //    string cifNumber,
        //    string documentType,
        //    out DocumentUrlData data,
        //    out string statusCode,
        //    out string message)
        //{
        //    data = null;
        //    statusCode = ResponseEnum.NotFound;

        //    CustomerData customer = CustomerQuery(cifNumber);
        //    EContractData eContract = customer?.LatestActiveEContract;
        //    if (string.IsNullOrWhiteSpace(eContract?.EContractCode))
        //    {
        //        message = "Khách hàng không có thông tin hợp hợp đồng";
        //        return false;
        //    }

        //    EFormData eForm = customer?.LatestEForm;
        //    if (string.IsNullOrWhiteSpace(eForm?.EFormCode))
        //    {
        //        message = "Khách hàng không có thông tin hợp eForm";
        //        return false;
        //    }

        //    string documentCode = documentType == DocumentTypeEnum.EContract
        //        ? eContract.EContractCode
        //        : eForm.EFormCode;

        //    DocumentUrlQueryRequestData request = new DocumentUrlQueryRequestData();
        //    request.RequestID = requestID;
        //    request.DocumentCode = documentCode;
        //    bool isSuccess = EContractService
        //        .CreateInstance(requestID)
        //        .DocumentQueryInfo(request,
        //            out string responseBody,
        //            out statusCode,
        //            out DocumentUrlQueryResponseData response);

        //    if (isSuccess == false || response.Data == null)
        //    {
        //        message = response?.Message ?? responseBody;
        //        return false;
        //    }

        //    bool status = statusCode == ResponseEnum.Success;
        //    data = response.Data;
        //    message = response.Message;
        //    string fileUrl = data.FileUrl;
        //    switch (documentType)
        //    {
        //        case DocumentTypeEnum.EContract:
        //            eContract.EContractStatus = data.DocumentStatus;
        //            eContract.FileUrl = fileUrl;
        //            eContract.EContractFilePreview = AmazonBusiness.GetFileConvertUrl(cifNumber, "eContract", fileUrl);
        //            break;
        //        case DocumentTypeEnum.EForm:
        //            eForm.EFormStatus = data.DocumentStatus;
        //            eForm.FileUrl = fileUrl;
        //            eForm.EFormFilePreview = AmazonBusiness.GetFileConvertUrl(cifNumber, "eForm", fileUrl);
        //            break;
        //    }

        //    // Update result
        //    CreateAsyncTask(requestID, "Query Document Url",
        //        () => CustomerDataUpdate(customer));
        //    return status;
        //}

        ///// <summary>
        /////     Insert device id to cache
        ///// </summary>
        ///// <param name="signRequestData"></param>
        //private static bool InsertRequestSignCache(SignRequestCacheData signRequestData)
        //{
        //    LogController.LogTrace(signRequestData.RequestID, "Insert Sign Request to Cache");
        //    return CacheBase.Insert(signRequestData.PhoneNumber, signRequestData);
        //}

        ///// <summary>
        /////     Extend cache time live RequestSign
        ///// </summary>
        ///// <param name="signRequestData"></param>
        ///// <returns></returns>
        //private static bool ExpandTTLSignRequestCache(SignRequestCacheData signRequestData)
        //{
        //    LogController.LogTrace(signRequestData.RequestID, "Expand Time Live Sign request to Cache");
        //    SignRequestCacheData value =
        //        GetSignRequestCache(signRequestData.RequestID, signRequestData.PhoneNumber);
        //    return value != null && InsertRequestSignCache(value);
        //}

        ///// <summary>
        /////     Get request sign cache
        ///// </summary>
        ///// <param name="requestID"></param>
        ///// <param name="phoneNumber"></param>
        ///// <returns></returns>
        //private static SignRequestCacheData GetSignRequestCache(string requestID, string phoneNumber)
        //{
        //    LogController.LogTrace(requestID, "Get Sign request from Cache");
        //    return CacheBase.Receive<SignRequestCacheData>(phoneNumber);
        //}

        #region Disbursement
        /// <summary>
        ///     Create Disbursement EContract
        /// </summary>
        public static bool CreateDisbursementEContract(
            string requestID,
            int disbursementID,
            string cifNumber,
            out string eContractID,
            out string applicationNumber,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = ResponseEnum.BadRequest;
            responseMessage = string.Empty;
            eContractID = string.Empty;
            applicationNumber = string.Empty;

            CustomerDisbursementData disbursementData = DisbursementBusiness.GetByDisbursementId(disbursementID);
            if (disbursementData == null)
            {
                responseMessage = "Không tìm thấy yêu cầu vay Fasmo";
                return false;
            }

            // Deduplicate Created
            EContractData eContract = QueryEContractForDisbursement(cifNumber);
            if (eContract != null)
            {
                // Customer already has created e-contract on Savis
                eContractID = eContract.EContractCode;
                return true;
            }

            ApplicationData application = ApplicationBusiness.QueryApplicationFasmo(cifNumber);
            if (application == null)
            {
                responseMessage = "Disbursement not found.";
                return false;
            }

            // Insert database
            DisbursementContractData contract = application.ToDisbursementContract(disbursementData);
            applicationNumber = contract.ApplicationNumber;

            if (InsertEContract(contract, out eContract) == false)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "Insert database failure.";
                return false;
            }

            bool result = new SavisService(requestID)
                .CreateDisbursementEContract(contract, out SavisEContractCreateResponseData response);

            if (result == false)
            {
                eContract.IsDelete = true;
                UpdateEContract(eContract);
                responseMessage = response?.Message;
                return false;
            }

            // Update database
            SavisDocumentResponse document = response.Data.ListDocument.FirstOrDefault();
            long signExpireDateTime = document?.SignExpireDateTime ?? 0;

            eContract.EContractStatus = DocumentStatusEnum.Processing;
            eContract.EContractStatusName = document?.EContractStatusName;
            eContract.EContractBatch3rdID = response.Data.DocumentBatch3rdId;
            eContract.EContractBatchCode = response.Data.DocumentBatchCode;
            eContract.EContractCode = document?.DocumentCode;
            eContract.Step = StepEnum.EContractInProcess;
            eContract.State = document?.State;
            eContract.SignExpireDateTime = signExpireDateTime;

            eContractID = eContract.EContractCode ?? "";

            CreateAsyncTask(
                requestID, "Update EContract",
                () => UpdateEContract(eContract, ActionEnum.Create, requestID, response));

            return true;
        }

        private static bool InsertEContract(
            DisbursementContractData contract,
            out EContractData eContract)
        {
            eContract = new EContractData();
            eContract.CIFNumber = contract.CIFNumber.ToString();
            eContract.AccountNumber = contract.AccountNumber;
            eContract.Step = StepEnum.Draft;
            eContract.State = DocumentStateEnum.WaitForCustomerSign;
            eContract.EContractStatus = DocumentStatusEnum.Draft;
            eContract.EContractName = contract.DocumentName;
            eContract.EContractTypeCode = contract.DocumentTypeCode;
            eContract.DateTimeCreate = FunctionBase.GetDateTimeModify();
            eContract.WorkFlowCode = WorkflowCodeEnum.Disbursement;
            eContract.LoanType = LoanTypeEnum.FASMO06_DISBURSEMENT;
            return EContractContext.InsertEContract(eContract);
        }

        public static EContractData QueryEContractForDisbursement(string cifNumber)
        {
            return EContractContext.QueryEContractForDisbursement(cifNumber, WorkflowCodeEnum.Disbursement);
        }

        public static bool GetCustomerDevice(
           string requestID,
           string cifNumber,
           string loanType,
           out CustomerDeviceData responseContent,
           out string responseCode,
           out string responseMessage)
        {
            responseContent = null;
            responseCode = ResponseEnum.NotFound;
            responseMessage = string.Empty;

            // Query database
            CustomerData customer = QueryCustomer(cifNumber, loanType);
            if (customer?.Device == null)
            {
                responseMessage = "Không tìm thấy thông tin thiết bị";
                return false;
            }
            responseContent = customer.Device;
            return true;
        }
        #endregion
    }
}