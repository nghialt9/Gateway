using System;
using System.Net;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.PaymentGateway.Enum.ConnectionEnum;

namespace Plugins.PaymentGateway.Services
{
    public class QRCashService : MasterService
    {
        public static APIGWConfigData ConfigData { get; set; }

        public QRCashService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;

            if (ConfigData.ExpireAt <= DateTime.Now)
            {
                GetToken();
            }
        }

        public bool GetToken()
        {
            string url = $"{ConfigData.ServiceUrl}/connect/token";

            string content = $"client_id={ConfigData.ClientId}&client_secret={ConfigData.ClientSecret}&grant_type=client_credentials";
            string response = Post(url, content, ContentEnum.FormUrlEncoded);
            bool result = HttpStatusCode == HttpStatusCode.OK;
            Dictionary<string, string> responseData =
                FunctionBase.Deserialize<Dictionary<string, string>>(response);

            if (result && responseData.ContainsKey("access_token"))
            {
                ConfigData.AccessToken = responseData["access_token"];
                int.TryParse(responseData["expires_in"], out int timeout);
                ConfigData.ExpireAt = DateTime.Now.AddSeconds(timeout);

                CacheBase.Update(ConnectionEnum.APIGWConfig, ConfigData);
            }
            else
            {
                LogController.LogTrace(RequestID, response);

                return false;
            }

            return true;
        }

        public bool ProcessQRCash(TransactionRequestData transaction, out string responseId, out string responseCode, out string responseMessage)
        {
            responseId = responseMessage = responseCode = string.Empty;
            string url = $"{ConfigData.ServiceUrl}/v1/napasqrcashservice/qrwithdrawalinquiry";
            Headers.Add(FieldEnum.Authorization, $"Bearer {ConfigData.AccessToken}");

            string amountEncypt = DopEncrypt(transaction.TransactionAmount.ToString(CultureInfo.InvariantCulture), ConfigData.SecretKey, ConfigData.IvKey);
            string cardNumbertEncypt = DopEncrypt(transaction.TransactionNo, ConfigData.SecretKey, ConfigData.IvKey);

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PaymentEnum.RequestId, RequestID);
            data.Add(PaymentEnum.RequestDateTime, FunctionBase.GetDate(transaction.PaymentDate.ToString()).ToString(CultureInfo.InvariantCulture));
            data.Add(PaymentEnum.TerminalId, transaction.TerminalCode);
            data.Add(PaymentEnum.Amount, amountEncypt);
            data.Add(PaymentEnum.CardNumber, cardNumbertEncypt);
            data.Add(PaymentEnum.ServiceCode, ConfigData.ServiceCode);
            data.Add(PaymentEnum.Currency, transaction.CurrencyCode);
            data.Add(PaymentEnum.ParticipantReceivingInstitutionId, transaction.BankCode);
            data.Add(PaymentEnum.ParticipantCardAcceptorId, transaction.BankTransactionNo);
            data.Add(PaymentEnum.ParticipantCardAcceptorName, transaction.TransactionMessage);
            data.Add(PaymentEnum.ParticipantCardAcceptorCity, transaction.AdditionalString1);
            data.Add(PaymentEnum.ParticipantCardAcceptorCountry, transaction.AdditionalString2);

            string content = FunctionBase.Serialize(data);
            Recall:
            string response = Post(url, content);
            bool result = HttpStatusCode == HttpStatusCode.OK;

            if (result)
            {
                Dictionary<string, string> responseData =
                    FunctionBase.Deserialize<Dictionary<string, string>>(response);
                responseId = responseData["ResponseId"];
                responseCode = responseData["ResponseCode"];
                responseMessage = responseData["ResponseMessage"];

                return FunctionBase.ConvertToBool(responseData["ResponseSuccess"]);
            }
           

            if (HttpStatusCode == HttpStatusCode.Unauthorized && GetToken())
            {
                goto Recall;
            }

            return false;
        }

        private string DopEncrypt(string data, string secretKey, string ivKey)
        {
            try
            {
                var (key, iv) = DopCreateSecret(secretKey, ivKey);
                using (var aesAlg = Aes.Create())
                {
                    aesAlg.Key = key;
                    aesAlg.IV = iv;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;
                    var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                    byte[] dataBytes = Encoding.UTF8.GetBytes(data);
                    byte[] encryptedBytes = encryptor.TransformFinalBlock(dataBytes, 0,
                        dataBytes.Length);
                    return Convert.ToBase64String(encryptedBytes);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return string.Empty;
            }
        }

        private string DopDecrypt(string encryptedData, string secretKey, string ivKey)
        {
            try
            {
                var (key, iv) = DopCreateSecret(secretKey, ivKey);
                using (var aesAlg = Aes.Create())
                {
                    aesAlg.Key = key;
                    aesAlg.IV = iv;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;
                    var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                    byte[] encryptedBytes = Convert.FromBase64String(encryptedData);
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0,
                        encryptedBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return string.Empty;
            }
        }

        private (byte[] key, byte[] iv) DopCreateSecret(string secretKey, string ivKey)
        {
            // Hash secretKey using SHA256
            using (var sha256 = SHA256.Create())
            {
                byte[] keyHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(secretKey));
                string keyHexStr = BitConverter.ToString(keyHash).Replace("-", "").ToLower();
                // Limit key to 32 characters
                string keyHexStrLimited = keyHexStr.Substring(0, 32);
                byte[] key = Encoding.UTF8.GetBytes(keyHexStrLimited);
                // Hash ivKey using MD5 and limit to 16 characters
                using (var md5 = MD5.Create())
                {
                    byte[] ivHash = md5.ComputeHash(Encoding.UTF8.GetBytes(ivKey));
                    string ivStr = BitConverter.ToString(ivHash).Replace("-",
                        "").ToLower().Substring(0, 16);
                    byte[] iv = Encoding.UTF8.GetBytes(ivStr);
                    return (key, iv);
                }
            }
        }
    }
}
