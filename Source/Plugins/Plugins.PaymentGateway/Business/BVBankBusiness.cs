using System;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Business
{
    public static class BVBankBusiness
    {
        public static string ClientCode = PluginSetting.Get(PluginSettingEnum.BVBankClientCode);
        public static string PrivateKeyPath = PluginSetting.Get(PluginSettingEnum.BVBankPrivateKey);
        public static string PublicKeyPath = PluginSetting.Get(PluginSettingEnum.BVBankPublicKey);

        public static bool Inquiry(string requestID, InquiryRequestData requestData, out InquiryResponseData responseData, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;
            responseData = new InquiryResponseData();

            try
            {
                InquiryRequest request = new InquiryRequest
                {
                    Time = requestData.DateTimeRequest.ToDateTime(PatternEnum.DateTime),
                    ClientCode = ClientCode,
                    ClientUserID = $"{requestData.PartnerName}{requestData.AccountNumber}",
                    Data = requestData,
                };
                request.RequestID = request.GetRequestID();
                request.Signature = CryptographyBase.GenerateSignatureBit(request.ToRawDataString(), PrivateKeyPath);

                bool result = new BVBankService(requestID).Inquiry(request, out InquiryResponse response);

                if (result && FunctionBase.IsNullOrWhiteSpace(response.Sig) == false)
                {
                    bool isTrue = CryptographyBase.VerifySignatureBit(response.ToRawDataString(),
                        response.Sig, PublicKeyPath);

                    if (isTrue && response.Status == BVBankCodeEnum.ErrorCode1)
                    {
                        responseData = response.DataObject;
                        responseCode = ResponseEnum.Success;
                    }
                    else
                    {
                        responseCode = response.ErrorCode == BVBankCodeEnum.ErrorCode1 ? ResponseEnum.Error : response.ErrorCode;
                        description = BVBankCodeEnum.GetDescription(responseCode);
                    }

                    responseData.RefRequestId = request.RequestID;
                }

                return result;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }

        public static bool InquiryEscrow(string requestID, InquiryEscrowAccountRequestData requestData, out InquiryEscrowAccountResponseData responseData, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;
            responseData = new InquiryEscrowAccountResponseData();

            try
            {
                InquiryEscrowAccountRequest request = new InquiryEscrowAccountRequest
                {
                    Time = requestData.DateTimeRequest.ToDateTime(PatternEnum.DateTime),
                    ClientCode = ClientCode,
                    ClientUserID = $"{requestData.PartnerName}{requestData.AccountNumber}",
                    Data = requestData,
                };
                request.RequestID = request.GetRequestID();
                request.Signature = CryptographyBase.GenerateSignatureBit(request.ToRawDataString(), PrivateKeyPath);

                bool result = new BVBankService(requestID).InquiryEscrow(request, out InquiryEscrowAccountResponse response);

                if (result && FunctionBase.IsNullOrWhiteSpace(response.Sig) == false)
                {
                    bool isTrue = CryptographyBase.VerifySignatureBit(response.ToRawDataString(),
                        response.Sig, PublicKeyPath);

                    if (isTrue && response.Status == BVBankCodeEnum.ErrorCode1)
                    {
                        responseData = response.DataObject;
                        responseCode = ResponseEnum.Success;
                    }
                    else
                    {
                        responseCode = response.ErrorCode == BVBankCodeEnum.ErrorCode1 ? ResponseEnum.Error : response.ErrorCode;
                        description = BVBankCodeEnum.GetDescription(responseCode);
                    }
                }

                return result;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }

        public static bool FundTranfer(string requestID, FundTransferRequestData requestData, out FundTransferResponseData responseData, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;
            responseData = new FundTransferResponseData();

            try
            {
                FundTransferRequest request = new FundTransferRequest
                {
                    Time = requestData.DateTimeRequest.ToDateTime(PatternEnum.DateTime),
                    ClientCode = ClientCode,
                    ClientUserID = $"{requestData.PartnerName}{requestData.AccountNumber}",
                    Data = requestData,
                };
                request.RequestID = request.GetRequestID();
                request.Signature = CryptographyBase.GenerateSignatureBit(request.ToRawDataString(), PrivateKeyPath);

                bool result = new BVBankService(requestID).FundTranfer(request, out FundTransferResponse response);

                if (result && FunctionBase.IsNullOrWhiteSpace(response.Sig) == false)
                {
                    bool isTrue = CryptographyBase.VerifySignatureBit(response.ToRawDataString(),
                        response.Sig, PublicKeyPath);

                    if (isTrue && response.Status == BVBankCodeEnum.ErrorCode1)
                    {
                        responseData = response.DataObject;
                        responseCode = ResponseEnum.Success;
                    }
                    else
                    {
                        responseCode = response.ErrorCode == BVBankCodeEnum.ErrorCode1 ? ResponseEnum.Error : response.ErrorCode;
                        description = BVBankCodeEnum.GetDescription(responseCode);
                    }

                    responseData.RefRequestId = request.RequestID;
                }

                return result;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }

        public static bool StatusQuery(string requestID, QueryStatusRequestData requestData, out QueryStatusResponseData responseData, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;
            responseData = new QueryStatusResponseData();

            try
            {
                QueryStatusRequest request = new QueryStatusRequest
                {
                    Time = requestData.DateTimeRequest.ToDateTime(PatternEnum.DateTime),
                    ClientCode = ClientCode,
                    ClientUserID = $"{requestData.PartnerName}{requestData.AccountNumber}",
                    Data = requestData,
                };
                request.RequestID = request.GetRequestID();
                request.Signature = CryptographyBase.GenerateSignatureBit(request.ToRawDataString(), PrivateKeyPath);

                bool result = new BVBankService(requestID).StatusQuery(request, out QueryStatusResponse response);

                if (result && FunctionBase.IsNullOrWhiteSpace(response.Sig) == false)
                {
                    bool isTrue = CryptographyBase.VerifySignatureBit(response.ToRawDataString(),
                        response.Sig, PublicKeyPath);

                    if (isTrue && response.Status == BVBankCodeEnum.ErrorCode1)
                    {
                        responseData = response.DataObject;
                        responseCode = ResponseEnum.Success;
                    }
                    else
                    {
                        responseCode = response.ErrorCode == BVBankCodeEnum.ErrorCode1 ? ResponseEnum.Error : response.ErrorCode;
                        description = BVBankCodeEnum.GetDescription(responseCode);
                    }
                }

                return result;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }
    }
}