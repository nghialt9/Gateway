using System;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class SavisEContractSignResponseData : SavisResponseData<EContractSignData>
    {
    }

    public class EContractSignData
    {
        public string JWT { get; set; }
        public string RequestID { get; set; }
        public string SADRequestID { get; set; }
    }
}