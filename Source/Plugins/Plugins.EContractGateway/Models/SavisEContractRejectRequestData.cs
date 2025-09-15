namespace Plugins.EContractGateway.Models
{
    public class SavisEContractRejectRequestData : SavisBaseRequestData
    {
        public string DocumentCode { get; set; }
        public string Reason { get; set; }
    }
}