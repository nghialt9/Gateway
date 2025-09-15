using System;
using System.Runtime.Serialization;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Model.Models
{
    [DataContract(Namespace = "")]
    public sealed class ResponseData
    {
        public string UserName { get; set; }


        [DataMember]
        public string RequestID { get; set; }

        [DataMember]
        public string Function { get; set; }

        [DataMember]
        public string ResponseCode { get; set; }

        [DataMember]
        public string ResponseDateTime { get; set; } = DateTime.Now.ToString(PatternEnum.DateTime);

        [DataMember]
        public string Data { get; set; }

        [DataMember]
        public string Description { get; set; }
    }
}