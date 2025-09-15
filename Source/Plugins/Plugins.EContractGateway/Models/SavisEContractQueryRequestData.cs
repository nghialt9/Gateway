using System.Collections.Generic;

namespace Plugins.EContractGateway.Models
{
    public class SavisEContractQueryRequestData : SavisBaseRequestData
    {
        public string UserConnectId { get; set; }
        public List<string> ListDocumentTypeCode { get; set; }
    }
}