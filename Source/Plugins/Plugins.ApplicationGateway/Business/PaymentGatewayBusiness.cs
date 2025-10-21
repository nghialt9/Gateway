using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ApplicationGateway.Business
{
    public class PaymentGatewayBusiness
    {
        private static PartnerPaymentData _momoData;
        private static PartnerPaymentData _vnPayData;
        private static PartnerPaymentData _zlPayData;

        public static bool Payment(string requestID, PaymentRequestData requestData, out PaymentResponseData responseData)
        {
            responseData = new PaymentResponseData();
            bool result;

            try
            {
                switch (requestData.PaymentType)
                {
                    case PaymentType.MOMO:
                        _momoData = GeneralBusiness.GetPartnerPayment(requestData.PaymentType.ToString());
                        result = RequestMomo(requestID, requestData, out responseData);
                        return result;

                    case PaymentType.VNPAY:
                        _vnPayData = GeneralBusiness.GetPartnerPayment(requestData.PaymentType.ToString());
                        result = RequestVNPay(requestID, requestData, out responseData);
                        return result;

                    case PaymentType.EPAY:
                        result = RequestEPay(requestID, requestData, out responseData);
                        return result;
                    case PaymentType.ZLPAYQR:
                    case PaymentType.ZLPAYWALLET:
                        _zlPayData = GeneralBusiness.GetPartnerPayment(requestData.PaymentType.ToString());
                        result = RequestZaloPay(requestID, requestData, out responseData);
                        return result;
                }

            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                responseData.Message = ResponseEnum.GetDescription(ResponseEnum.Error);
                return false;
            }

            return true;
        }

        private static bool RequestVNPay(string requestID, PaymentRequestData requestData, out PaymentResponseData responseData)
        {
            responseData = new PaymentResponseData
            {
                ResponseCode = ResponseEnum.Success
            };

            if (RequestRulePaymentGateway(requestID, requestData, out string responseCode, out string message) == false
                || responseCode != ResponseEnum.Success)
            {
                responseData.ResponseCode = responseCode;
                responseData.Message = message;
                return false;
            }

            responseData.PayUrl = _vnPayData.PartnerURL;
            Dictionary<string, string> requestDatas = new Dictionary<string, string>();
            requestDatas.Add(PaymentGatewayEnum.VNPAmount, $"{requestData.Amount}00");
            requestDatas.Add(PaymentGatewayEnum.VNPCommand, PaymentGatewayEnum.Command);
            requestDatas.Add(PaymentGatewayEnum.VNPCreateDate, requestData.CreateDate);
            requestDatas.Add(PaymentGatewayEnum.VNPCurrCode, PaymentGatewayEnum.CurrencyCode);
            requestDatas.Add(PaymentGatewayEnum.VNPIpAddr, requestData.IPAddress);
            requestDatas.Add(PaymentGatewayEnum.VNPLocale, PaymentGatewayEnum.Locale);
            requestDatas.Add(PaymentGatewayEnum.VNPOrderInfo, requestData.AccountNumber);
            requestDatas.Add(PaymentGatewayEnum.VNPOrderType, PaymentGatewayEnum.Other);
            requestDatas.Add(PaymentGatewayEnum.VNPReturnUrl, requestData.ReturnUrl);
            requestDatas.Add(PaymentGatewayEnum.VNPTmnCode, requestData.TerminalCode);
            requestDatas.Add(PaymentGatewayEnum.VNPTxnRef, requestData.TransactionReference);
            requestDatas.Add(PaymentGatewayEnum.VNPVersion, _vnPayData.Version);

            StringBuilder data = new StringBuilder();
            StringBuilder dataHash = new StringBuilder();
            foreach (KeyValuePair<string, string> kv in requestDatas)
            {
                if (FunctionBase.IsNullOrWhiteSpace(kv.Value) == false)
                {
                    data.Append(kv.Key + "=" + HttpUtility.UrlEncode(kv.Value) + "&");
                    dataHash.Append(kv.Key + "=" + kv.Value + "&");
                }
            }

            if (dataHash.Length > 0)
            {
                dataHash.Remove(dataHash.Length - 1, 1);
            }

            string queryString = data.ToString();
            string rawData = dataHash.ToString();
            responseData.PayUrl += "?" + queryString;
            string vnpSecureHash = CryptographyBase.Hash(_vnPayData.MerchantKey + rawData);
            responseData.PayUrl += $"{PaymentGatewayEnum.VNPSecureHash}={vnpSecureHash}";

            return true;
        }

        private static bool RequestEPay(
            string requestID,
            PaymentRequestData requestRequestData,
            out PaymentResponseData response)
        {
            response = new PaymentResponseData();
            bool result = new PaymentGatewayService(requestID).EpayWebPayment(requestRequestData, out string responseData);
            EPayResponseData ePayResponseData = FunctionBase.Deserialize<EPayResponseData>(responseData);
            response.PayUrl = ePayResponseData.Url;
            response.Message = ePayResponseData.Message;
            response.ResponseCode = ePayResponseData.ResponseCode == "00" ? ResponseEnum.Success : ePayResponseData.ResponseCode;

            return result;
        }
        
        private static bool RequestMomo(
            string requestID,
            PaymentRequestData requestRequestData,
            out PaymentResponseData response)
        {
            response = new PaymentResponseData();
            if (RequestRulePaymentGateway(requestID, requestRequestData, out string responseCode, out string message) == false
                || responseCode != ResponseEnum.Success)
            {
                response.ResponseCode = responseCode;
                response.Message = message;
                return false;
            }

            MomoPaymentRequestData data = new MomoPaymentRequestData();
            data.AccessKey = _momoData.Version;
            data.Amount = requestRequestData.Amount;
            data.IpnUrl = _momoData.IpnUrl;
            data.OrderId = requestRequestData.TransactionReference;
            data.OrderInfo = requestRequestData.AccountNumber;
            data.PartnerCode = _momoData.MerchantCode;
            data.RedirectUrl = requestRequestData.ReturnUrl;
            data.RequestId = requestRequestData.TransactionReference;
            data.ReferenceId = requestRequestData.AccountNumber;
            data.Signature = SignatureRequestMomo(data);

            bool result = new PaymentGatewayService(requestID).MomoPayment(_momoData.PartnerURL, data, out string responseData);
            response = FunctionBase.Deserialize<PaymentResponseData>(responseData);
            response.ResponseCode = response.ResultCode == 0 ? ResponseEnum.Success : ResponseEnum.BadRequest;

            return result && response.ResultCode == 0;
        }

        private static bool RequestZaloPay(
            string requestID,
            PaymentRequestData requestRequestData,
            out PaymentResponseData response)
        {
            response = new PaymentResponseData();
            DateTimeOffset now = DateTimeOffset.Now;
            requestRequestData.BankTranNo = requestRequestData.TransactionReference;
            requestRequestData.TransactionReference = requestRequestData.IsDop ? requestRequestData.InstRepayId :
                $"{now:yyMMddHHmmssfff}_{requestRequestData.AccountNumber}_{FunctionBase.GetRandomNumber(10)}";

            if (RequestRulePaymentGateway(requestID, requestRequestData, out string responseCode, out string message) == false
                || responseCode != ResponseEnum.Success)
            {
                response.ResponseCode = responseCode;
                response.Message = message;
                return false;
            }

            ZaloPaymentRequestData rq = new ZaloPaymentRequestData
            {
                AppId = _zlPayData.MerchantCode,
                AppTransId = requestRequestData.TransactionReference,
                AppUser = requestRequestData.AccountNumber,
                Amount = requestRequestData.Amount,
                TimesTamp = now.ToUnixTimeMilliseconds(),
                EmbedData = FunctionBase.Serialize(new { preferred_payment_method = new [] { requestRequestData.TerminalCode }, redirecturl = requestRequestData.ReturnUrl }),
                Item = "[]"
            };
            Dictionary<string, string> data = rq.ToDictionary();
            data.Add("mac", GenerateHmacSha256(_zlPayData.MerchantKey, rq.ToRawData()));
            data.Add("callback_url", _zlPayData.IpnUrl);

            bool result = new PaymentGatewayService(requestID).ZaloPayment(_zlPayData.PartnerURL, data, out string responseData);
            ZaloResponseData zaloResponseData = FunctionBase.Deserialize<ZaloResponseData>(responseData);
            response.PayUrl = zaloResponseData.Url;
            response.Message = zaloResponseData.Message;

            if (requestRequestData.PaymentType == PaymentType.ZLPAYQR && requestRequestData.IsDop && zaloResponseData.ResponseCode == "1")
            {
                Image bitmap = ImageBusiness.GetImageFromUrl(_zlPayData.LogoUrl);
                Bitmap icon = new Bitmap(bitmap);
                response.PayQRCode = ImageBusiness.ImageBase64Encode + ImageBusiness.GenerateQRCode(zaloResponseData.QRCode, 4, icon);
            }
           
            response.ResponseCode = zaloResponseData.ResponseCode == "1" ? ResponseEnum.Success : zaloResponseData.ResponseCode;

            return result && response.ResultCode == 0;
        }

        private static string SignatureRequestMomo(MomoPaymentRequestData req)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>
            {
                { "accessKey" , _momoData.Version },
                { "amount" , string.Empty + req.Amount },
                { "extraData" , req.ExtraData },
                { "ipnUrl" , _momoData.IpnUrl },
                { "orderId" , req.OrderId },
                { "orderInfo" , req.OrderInfo },
                { "partnerCode" , _momoData.MerchantCode },
                { "redirectUrl" , req.RedirectUrl },
                { "requestId" , req.RequestId },
                { "requestType" , req.RequestType }
            };

            string combineString = string.Empty;

            foreach (var item in dict)
            {
                combineString += $"{item.Key}={item.Value}&";
            }

            combineString = combineString.Remove(combineString.Length - 1, 1);
            return GenerateHmacSha256(_momoData.MerchantKey, combineString);
        }

        private static string GenerateHmacSha256(string key, string message)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(messageBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private static bool RequestRulePaymentGateway(
            string requestID,
            PaymentRequestData requestData,
            out string responseCode,
            out string description)
        {
            PaymentGatewayData content = new PaymentGatewayData
            {
                OrderInfo = requestData.AccountNumber,
                Amount = requestData.Amount,
                AccountNumber = requestData.AccountNumber,
                CreateDate = requestData.CreateDate,
                IPAddress = requestData.IPAddress,
                PaymentType = requestData.PaymentType,
                TransactionReference = requestData.TransactionReference,
                TerminalCode = requestData.TerminalCode,
                BankCode = requestData.BankCode,
                BankTranNo = requestData.BankTranNo,
                ReturnUrl = requestData.ReturnUrl,
                Version = _vnPayData?.Version ?? "",
                Language = requestData.Language
            };

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.PaymentRuleValidate;
            requestInfo.Data = FunctionBase.Serialize(content);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}