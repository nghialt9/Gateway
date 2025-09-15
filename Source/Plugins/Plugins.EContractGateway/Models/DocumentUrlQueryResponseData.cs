using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class DocumentUrlQueryResponseData : ResponseResult<DocumentUrlData>
    {
    }

    [DataContract]
    public class DocumentUrlData
    {
        [DataMember] public string DocumentCode { get; set; }
        [DataMember] public string DocumentName { get; set; }
        [DataMember] public int DocumentStatus { get; set; }
        [DataMember] public string DocumentStatusDescription { get; set; }
        [DataMember] public string FileUrl { get; set; }
        public List<WorkFlowUser> WorkFlowUser { get; set; }
    }

    public class WorkFlowUser
    {
        public string UserConnectId { get; set; }
        public string UserEmail { get; set; }
        public string UserPhoneNumber { get; set; }
        public DateTime SignAtDate { get; set; }
    }
}