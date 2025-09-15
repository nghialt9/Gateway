using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using Plugins.CustomerAppGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceGateway.Log.Controllers;

namespace Plugins.CustomerAppGateway.Business
{
    public class RenewCardBusiness
    {
        private static readonly byte[] TemplateInsurance;
        private static readonly byte[] TemplateInsuranceFinal;
        static RenewCardBusiness()
        {
            string applicationPath = ApplicationSetting.Get(SettingEnum.ApplicationPath);
            string templateFile = $"{applicationPath}Resources/Plugins.CustomerAppGateway/" +
                                      PluginSetting.Get(PluginSettingEnum.TemplateInsurance);
            TemplateInsurance = FunctionBase.ReadAllBytes(templateFile);

            string templateFinalFile = $"{applicationPath}Resources/Plugins.CustomerAppGateway/" +
                                      PluginSetting.Get(PluginSettingEnum.TemplateInsuranceFinal);
            TemplateInsuranceFinal = FunctionBase.ReadAllBytes(templateFinalFile);

        }
        public static bool CheckCardRenew(string accountNumber)
        {
            return PortalModuleContext.CheckCardRenew(accountNumber);
        }
        public static bool CreateInsuranceContract(string requestId, string phoneNumber, string accountNumber, string cifNumber, string otp, out string responseCode, out string responseMessage)
        {
            try
            {
                bool cardRes = QueryRenewCard(requestId, phoneNumber, out RenewCardResponse card, out responseCode, out responseMessage);
                bool checkRenewCard = CheckCardRenew(accountNumber);

                if (!checkRenewCard || !cardRes
                    || card == null || card.ReissueReason != RenewCardEnum.RenewCard
                    || card.CardStatus != CardStatusEnum.PersonificationWaiting)
                {
                    return false;
                }

                int day = DateTime.Now.Day;
                int month = DateTime.Now.Month;
                int year = DateTime.Now.Year;
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("FullName", card.FullName);
                parameters.Add("IdentityNumber", card.IdentityNumber);
                parameters.Add("Birthday", card.DateOfBirth);
                parameters.Add("PhoneNumber", phoneNumber);
                parameters.Add("PermanentAddress", card.PermanentAddress);
                parameters.Add("CreatedAt", $"Ngày {day} tháng {month} năm {year}");
                byte[] template = new byte[0];

                string boxCheckChar = Convert.ToChar(254).ToString();
                Dictionary<string, string> symbols = new Dictionary<string, string>();
                symbols.Add("BoxCheck", boxCheckChar);

                GetInsuranceContractData(card.IdentityNumber, out InsuranceContractData resInsurance);

                if (resInsurance != null)
                {
                    if (!string.IsNullOrEmpty(otp) && !resInsurance.IsSigned)
                    {
                        template = TemplateInsuranceFinal;
                        parameters.Add("OTP", $"OTP: {otp}");
                    }
                    else
                    {
                        return true;
                    }
                }

                if (resInsurance == null)
                {
                    template = TemplateInsurance;
                }

                bool printContent = FunctionBase.GetPrintContent(template, parameters, symbols, out byte[] filePdf, out byte[] fileJpeg);
                if (!printContent)
                {
                    responseCode = ResponseEnum.BadRequest;
                    responseMessage = "không thể chuyển sang file pdf";
                    return false;
                }

                bool uploadFile = UploadFile(requestId, filePdf, resInsurance, out string pdfPathUse, out string pdfPathUpload, out responseCode, out responseMessage);
                if (uploadFile)
                {
                    InsuranceContractData reqInsurance = new InsuranceContractData();
                    if (resInsurance != null)
                    {
                        reqInsurance.PdfPath = pdfPathUse;
                        reqInsurance.PdfPathUpload = pdfPathUpload;
                        PortalModuleContext.UpdateInsuranceContractData(reqInsurance.PdfPath, card.IdentityNumber);

                        bool changeStatus = ChangeCardStatus(requestId, card.CardId.ToString(), CardStatusEnum.NotActivate, card.MemNumber.ToString());
                        if (!changeStatus)
                        {
                            responseCode = ResponseEnum.Accepted;
                            responseMessage = "Yêu cầu đang được xử lý";
                        }
                        // update data về đúng luồng
                        PortalModuleContext.UpdateCardRenewData(accountNumber);
                        DateTime now = DateTime.Now.Date;
                        DateTime duration = DateTime.Parse(PluginSetting.Get(PluginSettingEnum.Duration));
                        if (now < duration || now == duration)
                        {

                            PromotionRequestData promotionRequest = new PromotionRequestData();
                            promotionRequest.AccountNumber = accountNumber;
                            promotionRequest.CIFNumber = cifNumber;
                            promotionRequest.StartDate = now.ToString(PatternEnum.DateUniversal);
                            promotionRequest.EndDate = now.AddDays(30).ToString(PatternEnum.DateUniversal);
                            promotionRequest.ModId = PluginSetting.Get(PluginSettingEnum.ModId);
                            bool promotion = CreatePromotion(requestId, promotionRequest, out responseCode, out responseMessage);
                            if (!promotion)
                            {
                                responseCode = ResponseEnum.Accepted;
                                responseMessage = "Yêu cầu đang được xử lý";
                            }
                        }
                    }
                    else
                    {
                        reqInsurance.CustomerName = card.FullName;
                        reqInsurance.IdentityNumber = card.IdentityNumber;
                        reqInsurance.PhoneNumber = phoneNumber;
                        reqInsurance.PermanentAddress = card.PermanentAddress;
                        reqInsurance.PdfPath = pdfPathUse;
                        reqInsurance.PdfPathUpload = pdfPathUpload;
                        reqInsurance.IsSigned = false;
                        reqInsurance.CreatedAt = DateTime.Now;
                        reqInsurance.DateOfBirth = card.DateOfBirth;
                        PortalModuleContext.SaveInsuranceContractData(reqInsurance);
                    }

                    return true;
                }

                return false;

            }
            catch (Exception ex)
            {
                responseCode = ResponseEnum.BadRequest;
                responseMessage = ex.Message;
                return false;
            }

        }

        public static bool UploadFile(
            string requestID, byte[] pdfFile, InsuranceContractData insuranceData, out string linkUsePdf, out string pdfPathUpload, out string responseCode, out string responseMessage)
        {
            responseMessage = string.Empty;
            pdfPathUpload = string.Empty;
            linkUsePdf = string.Empty;
            if (pdfFile.Length > 0 && pdfFile != null)
            {
                if (insuranceData != null && string.IsNullOrEmpty(insuranceData.PdfPath))
                {
                    pdfPathUpload = insuranceData.PdfPathUpload;
                    linkUsePdf = insuranceData.PdfPath;
                    string result = new CommonService(requestID).UploadFileToLink(pdfPathUpload, pdfFile);
                    if (!string.IsNullOrEmpty(result))
                    {
                        S3UploadData linkUpload = GetLinkUpload(requestID, LinkUploadEnum.FileExtension).S3UploadData.FirstOrDefault();
                        if (linkUpload != null)
                        {
                            linkUsePdf = linkUpload.UseLink;
                            pdfPathUpload = linkUpload.UploadLink;
                            new CommonService(requestID).UploadFileToLink(pdfPathUpload, pdfFile);
                        }
                    }
                }
                else
                {
                    S3UploadData linkUpload = GetLinkUpload(requestID, LinkUploadEnum.FileExtension).S3UploadData.FirstOrDefault();
                    if (linkUpload != null)
                    {
                        linkUsePdf = linkUpload.UseLink;
                        pdfPathUpload = linkUpload.UploadLink;
                        new CommonService(requestID).UploadFileToLink(pdfPathUpload, pdfFile);
                    }
                }

                responseCode = ResponseEnum.Success;
            }
            else
            {
                responseCode = ResponseEnum.BadRequest;
                responseMessage = "Không tìm thấy file";
            }

            return true;
        }

        public static bool GetInsuranceContractData(string identityNumber, out InsuranceContractData data)
        {
            data = null;
            try
            {
                data = PortalModuleContext.GetInsuranceContractData(identityNumber);
                return data != null;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        //Link upload
        public static S3UploadResponseData GetLinkUpload(string requestID, string extension = null)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.ExpireMinutes, LinkUploadEnum.ExpireMinutes);
            data.Add(PluginFieldEnum.TotalLink, LinkUploadEnum.TotalLink);
            data.Add(PluginFieldEnum.FileExtension, extension);
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.GetLinkUpload;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            S3UploadResponseData result = new S3UploadResponseData();
            if (responseInfo.ResponseCode == ResponseEnum.Success)
            {
                result = FunctionBase.Deserialize<S3UploadResponseData>(responseInfo.Data);
            }
            return result;
        }

        public static bool ChangeCardStatus(
            string requestID,
            string cardID,
            string cardStatus,
            string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.CardStatus, cardStatus);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSChangeCardStatus;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool QueryRenewCard(
            string requestID,
            string phoneNumber,
            out RenewCardResponse card,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.PhoneNumber, phoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSRenewCardQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            card = result ? FunctionBase.Deserialize<RenewCardResponse>(responseInfo.Data) : null;
            return result;
        }

        public static bool CreatePromotion(
            string requestID,
            PromotionRequestData request,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, request.AccountNumber);
            data.Add(PluginFieldEnum.CIFNumber, request.CIFNumber);
            data.Add(PluginFieldEnum.StartDate, request.StartDate);
            data.Add(PluginFieldEnum.EndDate, request.EndDate);
            data.Add(PluginFieldEnum.ModId, request.ModId);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSPromotionCreate;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            return result;
        }

        public static bool InitialInsurance(string requestID, InsuranceContractData insuranceContractData, out string message)
        {
            message = string.Empty;
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CustAddress, insuranceContractData.PermanentAddress);
            data.Add(PluginFieldEnum.CustDob, insuranceContractData.DateOfBirth);
            data.Add(PluginFieldEnum.CustID, insuranceContractData.IdentityNumber);
            data.Add(PluginFieldEnum.CustName, insuranceContractData.CustomerName);
            data.Add(PluginFieldEnum.CustPhone, insuranceContractData.PhoneNumber);
            data.Add(PluginFieldEnum.AgreementNo, insuranceContractData.AgreementNo);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.ApplicationInsuranceInitial;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;

            message = result ? FunctionBase.Deserialize<InsuranceResponseData>(responseInfo.Data).Content.ProposalUrl : responseInfo.Description;

            return result;
        }
    }
}
