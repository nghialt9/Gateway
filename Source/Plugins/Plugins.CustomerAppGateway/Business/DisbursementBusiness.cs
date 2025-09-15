using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using ServiceStack.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;

namespace Plugins.CustomerAppGateway.Business
{
    public static class DisbursementBusiness
    {
        public static decimal DisbursementRuleAmount;

        static DisbursementBusiness()
        {
            DisbursementRuleAmount = PluginSetting.Get<decimal>(PluginSettingEnum.DisbursementRuleAmount);
        }
        public static bool GetDisbursementRequest(
            string RequestID,
            int UserId,
            string CifNumber,
            out CustomerDisbursementResponseData disbursementResponseData,
            out string Description)
        {
            disbursementResponseData = new CustomerDisbursementResponseData();
            Description = string.Empty;
            // Query loan application
            bool result = ApplicationBusiness.Query(
                RequestID,
                UserId,
                out Models.ApplicationData application);

            if (!result || application.Card == null) return false;

            OtherCreditInstitution creditInstitution = application.Card.CreditInstitution;
            ApplicationPersonalData personal = application.Personal;

            FinancialCompanyData financialCompanyData = GeneralBusiness.GetFinancialCompanyByName(creditInstitution?.CreditInstitutionName);
            if (financialCompanyData != null)
            {
                disbursementResponseData.Map(financialCompanyData);
                disbursementResponseData.BankCode = GeneralBusiness.GetNapasBankByShortName(financialCompanyData.BeneBankName).BankCode;
                disbursementResponseData.Term = application.LoanDuration;
                disbursementResponseData.CreditLimit = application.Card.RequestLimit;
                disbursementResponseData.OldIdentityNumber = personal.OldIdentityNumber;

                // Lấy số tiền giải ngân khi đã tạo hồ sơ giải ngân
                CustomerDisbursementData disbursementData = DisbursementContext.GetCurrentDisbursement(CifNumber);
                if (disbursementData != null)
                {
                    disbursementResponseData.RequestCreditAmount = disbursementData.RequestCreditAmount;
                }

                bool resultInquiry = CRMBusiness.GetBankAccount(
                    RequestID,
                    disbursementResponseData.AccountNumber,
                    disbursementResponseData.BankCode,
                    out LendinggwBVBInquiryData inquiry,
                    out _, out _);

                if (!resultInquiry)
                {
                    LogController.LogTrace(RequestID, "Lỗi call api inquiry BVB");
                    Description = "Số tài khoản không đúng, vui lòng kiểm tra lại";
                    return false;
                }
                disbursementResponseData.AccountName = inquiry.FullName;

                // {0}: Số hợp đồng
                // {1}: Họ và tên
                // {2}: Số ĐT
                // {3}: Số CMND/ CCCD
                disbursementResponseData.Description = string.Format(disbursementResponseData.Description,
                    creditInstitution.CreditContractNo,
                    creditInstitution.CustomerName,
                    personal.PhoneNumber,
                    personal.IdentityNumber);
                return true;
            }
            return false;
        }

        public static bool Save(
            string requestID,
            CustomerDisbursementRequestData request,
            out string code,
            out string message,
            out CustomerDisbursementData disbursementData)
        {
            code = string.Empty;
            message = string.Empty;
            disbursementData = null;


            if (request.IsCreateNew())
            {

                bool result = GetDisbursementRequest(
                    requestID,
                    request.UserID,
                    request.CIFNumber,
                    out CustomerDisbursementResponseData disbursementResponse,
                    out message);

                if (!result)
                {
                    return false;
                }

                disbursementResponse.ToCustomerDisbursementData(request);

                ValidationResult validationResult = request.Validate();
                if (validationResult != ValidationResult.Success)
                {
                    code = ResponseEnum.BadRequest;
                    message = validationResult.ErrorMessage;
                    return false;
                }

                disbursementData = request.CreateOrUpdateDisbursementData(null);
                bool hasProcessingDisbursement = DisbursementContext.HasProcessingDisbursement(request.CIFNumber);
                if (hasProcessingDisbursement)
                {
                    code = ResponseEnum.BadRequest;
                    message = "Bạn đang có một khoản vay FasMo chưa hoàn tất";
                    return false;
                }
            }
            else
            {
                disbursementData = DisbursementContext.GetByDisbursementId(request.DisbursementID);
                if (disbursementData == null)
                {
                    code = ResponseEnum.BadRequest;
                    message = "Không tìm thấy thông tin khoản vay";
                    return false;
                }

                ValidationResult reValidation = request.Validate(disbursementData);

                if (reValidation != ValidationResult.Success)
                {
                    code = ResponseEnum.BadRequest;
                    message = reValidation.ErrorMessage;
                    return false;
                }

                disbursementData = request.CreateOrUpdateDisbursementData(disbursementData);
            }

            bool isHandled = HandelStepFlow(requestID, disbursementData, request, out code, out message);

            if (isHandled && disbursementData.IsPreSignLink)
            {
                disbursementData.OverrideFaceAndDocUrl();
            }

            return isHandled;
        }

        public static bool HandelStepFlow(
            string requestID,
            CustomerDisbursementData disbursementData,
            CustomerDisbursementRequestData requestData,
            out string code,
            out string message)
        {
            code = string.Empty;
            message = string.Empty;

            if (disbursementData.Step == CustomerDisbursementStepEnum.Init)
            {
                if (requestData.IsCreateNew())
                {
                    DisbursementContext.InsertCustomerDisbursement(disbursementData);
                }
                else
                {
                    if (disbursementData.RequestCreditAmount != requestData.RequestCreditAmount)
                    {
                        bool isRemoved = RemoveEContract(
                            requestData.RequestID,
                            requestData.CIFNumber, "Disbursement Update",
                            out code,
                            out message);
                        if (!isRemoved)
                        {
                            message = $"Lỗi Remove EContract - Không thể cập nhật giải ngân - {message}";
                            return false;
                        }
                        disbursementData.RequestCreditAmount = requestData.RequestCreditAmount;
                    }
                    DisbursementContext.UpdateCustomerDisbursement(disbursementData);
                }

                bool isCreatedEContract = CreateEContract(disbursementData, requestData.RequestID,
                    out code,
                    out message,
                    out string eContractCode);

                if (isCreatedEContract)
                {
                    disbursementData.EContractCode = eContractCode;
                    DisbursementContext.UpdateCustomerDisbursement(disbursementData);

                    Thread.Sleep(5 * 1000);
                    bool resultEContract = EContractBusiness.QueryEContract(
                        requestID,
                        disbursementData.CIFNumber,
                        LoanTypeEnum.FASMO06_DISBURSEMENT,
                        out EContractData eContract,
                        out _);

                    if (resultEContract)
                    {
                        disbursementData.Contract = eContract;
                    }
                    DisbursementContext.UpdateCustomerDisbursement(disbursementData);
                }

                return isCreatedEContract;
            }

            if (disbursementData.Step == CustomerDisbursementStepEnum.Face)
            {
                EContractCustomerDeviceQueryData device = null;
                bool checkDevice = GetCustomerDevice(requestData.RequestID,
                      disbursementData.CIFNumber,
                      out code,
                      out message,
                      out device);

                if (checkDevice == false)
                {
                    code = ResponseEnum.NotAvailable;
                    message = "Lỗi kiểm tra thông tin thiết bị";
                    return false;
                }

                //bool isUpload = VerifyFile(disbursementData, out code, out message);
                //if (isUpload == false)
                //{
                //    return false;
                //}

                if (PreSignUrl(disbursementData, out string errorCode, out string signErrorMsg))
                {
                    disbursementData.IsPreSignLink = true;
                }

                if (device.DeviceId != requestData.DeviceID)
                {
                    disbursementData.IsDeviceChanged = true;
                    return true;
                }

                //bool checkBalance = CheckBalance(requestData.RequestID, out code, out message);

                //TODO : remove bypass CheckBalance
                //if (checkBalance == false)
                //{
                //    disbursementData.Status = CustomerDisbursementStatusEnum.Reject;
                //    disbursementData.ErrorCode = code;
                //    LogController.LogTrace(faceData.RequestID, $"DisbursementID {disbursementData.DisbursementID} ,check balance fail");
                //    DisbursementContext.UpdateCustomerDisbursement(disbursementData);
                //    disbursementData.ErrorMsg = $"Lỗi check số dư {message}";
                //    message = "Lỗi kết nối ngân hàng";
                //    return false;
                //}

                bool isCreateTicket = CreateOrUpdateCRMTicket(disbursementData,
                    requestData.RequestID,
                    disbursementData.CIFNumber,
                    out code,
                    out message,
                    out long ticketID,
                    out string ticketGUID);

                if (isCreateTicket == false)
                {
                    disbursementData.StepAPI = FunctionAPIEnum.CreateTicket;
                    disbursementData.ErrorCode = code;
                    disbursementData.ErrorMsg = message;
                    disbursementData.Status = CustomerDisbursementStatusEnum.Reject;
                    DisbursementContext.UpdateCustomerDisbursement(disbursementData);

                    LogController.LogTrace(requestData.RequestID, $"DisbursementID {disbursementData.DisbursementID} ,creation ticket fails");
                    return false;
                }

                disbursementData.StepAPI = FunctionAPIEnum.CreateTicket;
                disbursementData.TicketID = ticketID;
                disbursementData.TicketGUID = ticketGUID;
                disbursementData.ErrorCode = code;
                disbursementData.ErrorMsg = message;
                disbursementData.Status = CustomerDisbursementStatusEnum.Processing;
                DisbursementContext.UpdateCustomerDisbursement(disbursementData);

                message = "Yêu cầu của bạn đã được tiếp nhận và đang được xử lý";
                return true;
            }

            if (disbursementData.Step == CustomerDisbursementStepEnum.SignDisbursement)
            {
                disbursementData.Status = CustomerDisbursementStatusEnum.SignDisbursement;
                bool result = DisbursementContext.UpdateCustomerDisbursement(disbursementData);

                bool resultEContract = EContractBusiness.QueryEContract(
                    requestID,
                    disbursementData.CIFNumber,
                    LoanTypeEnum.FASMO06_DISBURSEMENT,
                    out EContractData eContract,
                    out _);
                if (!resultEContract)
                {
                    message = "Không thể thực hiện truy vấn eContract";
                    return false;
                }

                disbursementData.Contract = eContract;
                return result;
            }

            if (disbursementData.Step == CustomerDisbursementStepEnum.SignReject)
            {
                disbursementData.Status = CustomerDisbursementStatusEnum.SignReject;
                return DisbursementContext.UpdateCustomerDisbursement(disbursementData);
            }

            message = "Luồng xử lý chưa được định nghĩa";
            return false;
        }

        public static bool GetCustomerDevice(
         string requestID,
         string cifNumber,
         out string code,
         out string message,
         out EContractCustomerDeviceQueryData device)
        {
            code = string.Empty;
            message = string.Empty;
            device = null;

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractCustomerDeviceQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            code = responseInfo.ResponseCode;
            message = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                device = FunctionBase.Deserialize<EContractCustomerDeviceQueryData>(responseInfo.Data);
            }

            return result;
        }

        public static bool CreateOrUpdateCRMTicket(in CustomerDisbursementData disbursementData,
           string requestID,
           string cifNumber,
           out string code,
           out string message,
           out long tickedID,
           out string tickedGUID)
        {
            code = string.Empty;
            message = string.Empty;
            tickedID = 0;
            tickedGUID = "";

            List<TicketDocumentData> documents = new List<TicketDocumentData>()
            {
                new TicketDocumentData()
                {
                    DocumentURL = disbursementData.FaceUrl,
                    SortOrder = 1,
                    DocumentName = "HÌNH ẢNH KHÁCH HÀNG",
                    DocumentType =  DocumentTypeEnum.Avatar
                }
            };

            List<string> docUrl = disbursementData.GetDocUrl();
            if (docUrl.Any())
            {
                int index = 1;
                foreach (string d in docUrl)
                {
                    documents.Add(new TicketDocumentData()
                    {
                        DocumentURL = d,
                        SortOrder = ++index,
                        DocumentName = "THÔNG TIN CHỨNG TỪ GIẢI NGÂN",
                        DocumentType = DocumentTypeEnum.Disbursement
                    });
                }
            }

            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, disbursementData.CIFNumber);
            data.Add(PluginFieldEnum.Documents, documents);
            data.Add(PluginFieldEnum.TicketGUID, disbursementData.TicketGUID ?? "");
            //data.Add(PluginFieldEnum.TicketGUID, "");
            data.Add("IsHasEContract", true);

            //if (FunctionBase.IsNullOrWhiteSpace(disbursementData.TicketGUID))
            //{
            data.Add("ApplicationNumber", disbursementData.ApplicationNumber);
            data.Add("FullName", disbursementData.CustomerName);
            data.Add("IdentityNumber", disbursementData.IdentityNumber);
            data.Add("AccountNumber", disbursementData.AccountNumber);
            data.Add("AccountID", disbursementData.AccountID);
            data.Add("RequestAmount", disbursementData.RequestCreditAmount);
            data.Add("TenorNumber", disbursementData.Term);
            data.Add("BankCode", disbursementData.BankCode);
            data.Add("BankName", disbursementData.BankName);
            data.Add("BankAccountNumber", disbursementData.BankAccountNumber);
            data.Add("BankAccountName", disbursementData.BankAccountName);
            data.Add("Description", disbursementData.Description);
            data.Add("IsAuto", disbursementData.DisbursementType == CustomerDisbursementTypeEnum.Auto);
            data.Add("IsSkipToCRM", false);
            data.Add("TicketType", TicketTypeEnum.TicketTypeDisbursement);
            //}

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketDisbursementSave;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            code = responseInfo.ResponseCode;
            message = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                DisbursementTicketData ticket = FunctionBase.Deserialize<DisbursementTicketData>(responseInfo.Data);
                tickedID = ticket.TicketID;
                tickedGUID = ticket.TicketGUID;
            }

            return result;
        }

        public static bool PreSignUrl(in CustomerDisbursementData disbursementData,
         out string code,
         out string message)
        {
            try
            {
                code = string.Empty;
                message = string.Empty;

                bool isFaceSigned = AmazonBusiness.GetPreSignedUrl(disbursementData.FaceUrl, out string signedFaceUrl);
                if (isFaceSigned == false)
                {
                    code = ResponseEnum.BadRequest;
                    message = "Lỗi lấy link Ảnh chân dung";
                    return false;
                }

                disbursementData.SignedUrls.Add(signedFaceUrl);

                if (FunctionBase.IsNullOrWhiteSpace(disbursementData.DocUrl) == false)
                {
                    List<string> docUrls = disbursementData.GetDocUrl();
                    foreach (string url in docUrls)
                    {
                        bool isFileSigned = AmazonBusiness.GetPreSignedUrl(url, out string signedDocUrl);
                        if (isFileSigned == false)
                        {
                            disbursementData.SignedUrls.Clear();
                            code = ResponseEnum.BadRequest;
                            message = "Lỗi lấy link Hình ảnh chứng từ";
                            return false;
                        }
                        disbursementData.SignedUrls.Add(signedDocUrl);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                code = ResponseEnum.Error;
                message = "Lỗi lấy link hình ảnh / chứng từ";
                ex.Data.Add("DisbursementID", disbursementData.DisbursementID);
                LogController.LogError(ex);
                return false;
            }
        }

        #region EContract
        public static bool CreateEContract(in CustomerDisbursementData disbursementData,
           string requestID,
           out string code,
           out string message,
           out string eContractCode)
        {
            code = string.Empty;
            message = string.Empty;
            eContractCode = string.Empty;

            bool result = EContractBusiness.Forward(requestID,
                FunctionAPIEnum.DisbursementEContractCreate,
                new { CIFNumber = disbursementData.CIFNumber, DisbursementID = disbursementData.DisbursementID },
                out string response,
                out code,
                out message);

            if (result)
            {
                eContractCode = response;
            }

            return result;
        }

        public static bool SignEContract(in CustomerDisbursementData disbursementData,
          string requestID,
          JsonObject signContent,
          out string code,
          out string message)
        {
            code = string.Empty;
            message = string.Empty;

            bool result = EContractBusiness.Forward(
                requestID,
                FunctionAPIEnum.EContractSignRequest,
                signContent,
                out string responseContent,
                out code,
                out message);

            return result;
        }

        public static bool ConfimSignEContract(in CustomerDisbursementData disbursementData,
          string requestID,
          JsonObject signContent,
          out string code,
          out string message)
        {
            code = string.Empty;
            message = string.Empty;

            bool result = EContractBusiness.Forward(
               requestID,
               FunctionAPIEnum.EContractSignConfirm,
               signContent,
               out string responseContent,
               out code,
               out message);

            return result;
        }

        public static bool RemoveEContract(string requestID,
          string CIFNumber,
          string Reason,
          out string code,
          out string message)
        {
            bool result = EContractBusiness.Forward(
               requestID,
               FunctionAPIEnum.EContractRemove,
               new { CIFNumber, Reason, LoanType = LoanTypeEnum.FASMO06_DISBURSEMENT },
               out string responseContent,
               out code,
               out message);

            return result;
        }
        #endregion

    }
}
