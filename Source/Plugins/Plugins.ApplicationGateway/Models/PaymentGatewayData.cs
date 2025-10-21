using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Plugins.ApplicationGateway.Enum;

namespace Plugins.ApplicationGateway.Models
{

    public class PaymentRequestData
    {
        public string AccountNumber { get; set; }
        public int Amount { get; set; }
        public PaymentType PaymentType { get; set; }
        public string IPAddress { get; set; }
        public string TransactionReference { get; set; }
        public string TerminalCode { get; set; }
        public string BankCode { get; set; }
        public string ReturnUrl { get; set; }
        public string CreateDate { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsMobile { get; set; }
        public string BankTranNo { get; set; }
        public string InstRepayId { get; set; }
        public string Language { get; set; }
        public bool IsDop => BankCode?.ToLower() == "dop";
    }

    public class PaymentResponseData
    {
        public string Message { get; set; }
        public string PayUrl { get; set; }
        public string PayQRCode { get; set; }
        [JsonIgnore]
        public string ResponseCode { get; set; }
        [JsonIgnore]
        public int ResultCode { get; set; }
    }

    [DataContract]
    public class EPayResponseData
    {
        [DataMember(Name = "message")]
        public string Message { get; set; }
        [DataMember(Name = "qr_url")]
        public string Url { get; set; }
        [DataMember(Name = "response_code")]
        public string ResponseCode { get; set; }
    }

    public class PaymentGatewayData : PaymentRequestData
    {
        public string Version { get; set; }
        public string OrderInfo { get; set; }
        public string Command => PaymentGatewayEnum.Command;
        public string Locale => PaymentGatewayEnum.Locale;
        public string CurrencyCode => PaymentGatewayEnum.CurrencyCode;
        public string OrderType => PaymentGatewayEnum.Other;
    }

    public class MomoPaymentRequestData
    {
        /// <summary>
        /// Momo provider
        /// </summary>
        public string AccessKey { get; set; }
        /// <summary>
        /// Momo provider
        /// </summary>
        public string PartnerCode { get; set; }
        public string RequestId { get; set; }
        public long Amount { get; set; }
        public string OrderId { get; set; }
        /// <summary>
        /// AccountNumber
        /// </summary>
        public string OrderInfo { get; set; }
        /// <summary>
        /// AppLink and WebLink
        /// </summary>
        public string RedirectUrl { get; set; }
        public string IpnUrl { get; set; }
        public string RequestType => PaymentGatewayEnum.RequestType;
        public string ExtraData => string.Empty;
        public string Lang => PaymentGatewayEnum.Lang;
        public string Signature { get; set; }
        /// <summary>
        /// AccountNumber
        /// </summary>
        public string ReferenceId { get; set; }
    }

    public class ZaloPaymentRequestData
    {
        public string AppId { get; set; }
        public string AppTransId { get; set; }
        public string AppUser { get; set; }
        public int Amount { get; set; }
        public long TimesTamp { get; set; }
        public string EmbedData { get; set; }
        public string Item { get; set; }

        public string ToRawData()
        {
            return $"{AppId}|{AppTransId}|{AppUser}|{Amount}|{TimesTamp}|{EmbedData}|{Item}";
        }

        public Dictionary<string, string> ToDictionary()
        {
            var dict = new Dictionary<string, string>();
            dict.Add("app_id", AppId);
            dict.Add("app_trans_id", AppTransId);
            dict.Add("app_user", AppUser);
            dict.Add("app_time", TimesTamp.ToString());
            dict.Add("embed_data", EmbedData);
            dict.Add("amount", Amount.ToString());
            dict.Add("description", $"Vietcredit - Thanh toán đơn hàng #{AppTransId}");
            dict.Add("item", Item);
            return dict;
        }
    }

    [DataContract]
    public class ZaloResponseData
    {
        [DataMember(Name = "sub_return_message")]
        public string Message { get; set; }
        [DataMember(Name = "order_url")]
        public string Url { get; set; }
        [DataMember(Name = "qr_code")]
        public string QRCode { get; set; }
        [DataMember(Name = "return_code")]
        public string ResponseCode { get; set; }
    }
}