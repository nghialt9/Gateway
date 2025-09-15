using System;
using System.Runtime.Serialization;

using ServiceGateway.Model.Enum;

using ServiceStack.Web;

namespace ServiceGateway.Model.Models
{
    [DataContract(Namespace = "")]
    public sealed class RequestData
    {
        public string MerchantID { get; set; }
        public string MerchantName { get; set; }
        public string ChannelID { get; set; }
        public string ChannelName { get; set; }
        public string ProfileID { get; set; }
        public string ClientUserName { get; set; }
        public string SignMethod { get; set; }
        public string Signature { get; set; }
        public string ContentType { get; set; } = ContentEnum.JSON;

        [DataMember]
        public string RawRequestID { get; set; }

        public string LinkRequestID { get; set; }
        
        public object Session { get; set; }
        
        public IHttpFile[] Files { get; set; }


        private DateTime DateTimeExpire;

        public bool IsTimeout()
        {
            return DateTime.Now >= this.DateTimeExpire;
        }

        private IResponse Response;

        public void SetResponse(IResponse response)
        {
            this.Response = response;
        }

        public IResponse GetResponse()
        {
            return this.Response;
        }

        [DataMember]
        public string AccessToken { get; set; }

        [DataMember]
        public string CultureCode { get; set; }

        [DataMember]
        public string RequestID { get; set; }

        [DataMember]
        public string RequestDateTime { get; set; }

        [DataMember]
        public string Function { get; set; }

        [DataMember]
        public string Data { get; set; }

        public RequestData()
        {
            this.DateTimeExpire = DateTime.Now.AddSeconds(40);
        }

        public RequestData Clone()
        {
            RequestData requestInfo = new RequestData();
            requestInfo.MerchantID = MerchantID;
            requestInfo.MerchantName = MerchantName;
            requestInfo.ChannelID = ChannelID;
            requestInfo.ChannelName = ChannelName;
            requestInfo.ProfileID = ProfileID;
            requestInfo.ClientUserName = ClientUserName;
            requestInfo.SignMethod = string.Empty;
            requestInfo.Signature = string.Empty;
            requestInfo.ContentType = ContentType;
            requestInfo.RawRequestID = RawRequestID;

            requestInfo.RequestID = RequestID;
            requestInfo.RequestDateTime = RequestDateTime;
            requestInfo.Function = string.Empty;
            requestInfo.Data = string.Empty;

            requestInfo.DateTimeExpire = this.DateTimeExpire;

            return requestInfo;
        }
    }
}