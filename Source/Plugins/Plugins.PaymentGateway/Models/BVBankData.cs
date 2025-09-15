using System;
using System.Collections.Generic;
using System.Text.Json;
using ServiceGateway.Library.Global;

namespace Plugins.PaymentGateway.Models
{
    #region Common

    public class RequestMessageData
    {
        public JsonSerializerOptions JsonOption = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            //DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        //public string RequestID => GetRequestID();
        public string RequestID { get; set; }
        public string ClientCode { get; set; }
        /// <summary>
        /// Partner name + AccountNumber
        /// Timo22810209
        /// </summary>
        public string ClientUserID { get; set; }
        public DateTime Time { get; set; }
        public string Signature { get; set; }

        public virtual string ToRawDataString()
        {
            string strReturn = (!FunctionBase.IsNullOrWhiteSpace(RequestID) ? RequestID : "null")
                + "|" + (!FunctionBase.IsNullOrWhiteSpace(ClientCode) ? ClientCode : "null")
                + "|" + (!FunctionBase.IsNullOrWhiteSpace(ClientUserID) ? ClientUserID : "null")
                + "|" + (((DateTimeOffset)Time).ToUnixTimeMilliseconds());
            return strReturn;
        }

        public virtual Dictionary<string, string> ToDictionary()
        {
            var dict = new Dictionary<string, string>();
            dict.Add("requestID", RequestID);
            dict.Add("clientCode", ClientCode);
            dict.Add("clientUserID", ClientUserID);
            dict.Add("time", ((DateTimeOffset)Time).ToUnixTimeMilliseconds().ToString());
            dict.Add("signature", Signature);
            return dict;
        }

        public string GetRequestID()
        {
            return ClientCode.Substring(0, 4) + Time.ToString("yyMMdd") + FunctionBase.GetRandomNumber(6);
        }
    }

    public class ResponseMessageData
    {
        public string ResponseID { get; set; }
        public string Status { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string Sig { get; set; }

        public virtual string ToRawDataString()
        {
            string strReturn = (!FunctionBase.IsNullOrWhiteSpace(ResponseID) ? ResponseID : "null")
                + "|" + (!FunctionBase.IsNullOrWhiteSpace(Status) ? Status : "null")
                + "|" + (!FunctionBase.IsNullOrWhiteSpace(ErrorCode) ? ErrorCode : "null")
                + "|" + (!FunctionBase.IsNullOrWhiteSpace(ErrorMessage) ? ErrorMessage : "null");
            return strReturn;
        }
    }

    #endregion

    #region Inquiry

    public class InquiryRequestData
    {
        public string AccountNo { get; set; }
        public string CardNo { get; set; }
        /// <summary>
        /// BankCode BVBank Provider
        /// </summary>
        public string BankCode { get; set; }
        /// <summary>
        /// 0 other bank | 1 BVBank
        /// </summary>
        public string Onus { get; set; }
        public string Description { get; set; }
        /// <summary>
        /// Param to create ClientUserID
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// yyyyMMddHHmmss
        /// </summary>
        public string DateTimeRequest { get; set; }
        public string PartnerName { get; set; }
    }

    public class InquiryResponseData
    {
        public string FullName { get; set; }
        public string RefRequestId { get; set; }
    }

    public class InquiryRequest : RequestMessageData
    {
        
        public InquiryRequestData Data { get; set; }
        private string JsonData => JsonSerializer.Serialize(Data, JsonOption);

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{JsonData}";
        }

        public override Dictionary<string, string> ToDictionary()
        {
            Dictionary<string, string> dict = base.ToDictionary();
            dict.Add("data", JsonData);
            return dict;
        }
    }

    public class InquiryResponse : ResponseMessageData
    {
        public InquiryResponseData DataObject
        {
            get
            {
                return FunctionBase.IsNullOrWhiteSpace(Data) ? null : FunctionBase.Deserialize<InquiryResponseData>(Data);
            }
        }

        public string Data { get; set; }

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{(!FunctionBase.IsNullOrWhiteSpace(Data) ? Data : "null")}";
        }
    }

    #endregion

    #region FundTransfer

    public class FundTransferRequestData : InquiryRequestData
    {
        public string Amount { get; set; }

        /// <summary>
        /// B2B not use, use B2C
        /// </summary>
        public string FeeModel => "B2C";
        public string RefRequestId { get; set; }
    }

    public class FundTransferResponseData
    {
        public string SettleDate { get; set; }
        public string RefRequestId { get; set; }
    }

    public class FundTransferRequest : RequestMessageData
    {
        public FundTransferRequestData Data { get; set; }
        private string JsonData => JsonSerializer.Serialize(Data, JsonOption);
        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{JsonData}";
        }

        public override Dictionary<string, string> ToDictionary()
        {
            Dictionary<string, string> dict = base.ToDictionary();
            dict.Add("data", JsonData);
            return dict;
        }
    }

    public class FundTransferResponse : ResponseMessageData
    {
        public FundTransferResponseData DataObject
        {
            get
            {
                return FunctionBase.IsNullOrWhiteSpace(Data) ? null : FunctionBase.Deserialize<FundTransferResponseData>(Data);
            }
        }
        public string Data { get; set; }

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{(!FunctionBase.IsNullOrWhiteSpace(Data) ? Data : "null")}";
        }
    }

    #endregion

    #region InquiryEscrowAccount

    public class InquiryEscrowAccountRequestData
    {
        public string AccountNo { get; set; }
        /// <summary>
        /// Param to create ClientUserID
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// yyyyMMddHHmmss
        /// </summary>
        public string DateTimeRequest { get; set; }
        public string PartnerName { get; set; }
    }

    public class InquiryEscrowAccountResponseData
    {
        public decimal? Balance { get; set; }

        public DateTime? ResponseTime { get; set; }

        public string Description { get; set; }
    }

    public class InquiryEscrowAccountRequest : RequestMessageData
    {
        
        public InquiryEscrowAccountRequestData Data { get; set; }
        private string JsonData => JsonSerializer.Serialize(Data, JsonOption);
        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{JsonData}";
        }

        public override Dictionary<string, string> ToDictionary()
        {
            Dictionary<string, string> dict = base.ToDictionary();
            dict.Add("data", JsonData);
            return dict;
        }
    }

    public class InquiryEscrowAccountResponse : ResponseMessageData
    {
        public InquiryEscrowAccountResponseData DataObject
        {
            get
            {
                return FunctionBase.IsNullOrWhiteSpace(Data) ? null : FunctionBase.Deserialize<InquiryEscrowAccountResponseData>(Data);
            }
        }
        public string Data { get; set; }

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{(!FunctionBase.IsNullOrWhiteSpace(Data) ? Data : "null")}";
        }
    }

    #endregion

    #region QueryStatus

    public class QueryStatusRequestData
    {
        public string RefRequestID { get; set; }
        /// <summary>
        /// Param to create ClientUserID
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// yyyyMMddHHmmss
        /// </summary>
        public string DateTimeRequest { get; set; }
        public string PartnerName { get; set; }
    }

    public class QueryStatusResponseData
    {
        public string SettleDate { get; set; }
    }

    public class QueryStatusRequest : RequestMessageData
    {
        
        public QueryStatusRequestData Data { get; set; }
        private string JsonData => JsonSerializer.Serialize(Data, JsonOption);
        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{JsonData}";
        }

        public override Dictionary<string, string> ToDictionary()
        {
            Dictionary<string, string> dict = base.ToDictionary();
            dict.Add("data", JsonData);
            return dict;
        }
    }

    public class QueryStatusResponse : ResponseMessageData
    {
        public QueryStatusResponseData DataObject
        {
            get
            {
                return FunctionBase.IsNullOrWhiteSpace(Data) ? null : FunctionBase.Deserialize<QueryStatusResponseData>(Data);
            }
        }

        public string Data { get; set; }

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{(!FunctionBase.IsNullOrWhiteSpace(Data) ? Data : "null")}";
        }
    }

    #endregion

    #region UploadReconciliation

    public class UploadReconciliationRequestData
    {
        public int ProcessingDate { get; set; }
        /// <summary>
        /// Param to create ClientUserID
        /// </summary>
        public string AccountNumber { get; set; }
        /// <summary>
        /// yyyyMMddHHmmss
        /// </summary>
        public string DateTimeRequest { get; set; }
        public string PartnerName { get; set; }

    }

    public class UploadReconciliationResponseData
    {
        public string NoDataReturn { get; set; }
    }

    public class UploadReconciliationRequest : RequestMessageData
    {
        
        public UploadReconciliationRequestData Data { get; set; }
        private string JsonData => JsonSerializer.Serialize(Data, JsonOption);
        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{JsonData}";
        }

        public override Dictionary<string, string> ToDictionary()
        {
            Dictionary<string, string> dict = base.ToDictionary();
            dict.Add("data", JsonData);
            return dict;
        }
    }

    public class UploadReconciliationResponse : ResponseMessageData
    {
        public UploadReconciliationResponseData DataObject
        {
            get
            {
                return FunctionBase.IsNullOrWhiteSpace(Data) ? null : FunctionBase.Deserialize<UploadReconciliationResponseData>(Data);
            }
        }

        public string Data { get; set; }

        public override string ToRawDataString()
        {
            return $"{base.ToRawDataString()}|{(!FunctionBase.IsNullOrWhiteSpace(Data) ? Data : "null")}";
        }
    }

    #endregion
}