namespace Plugins.EContractGateway.Models
{
    public class SavisEContractDeleteRequestData : SavisBaseRequestData
    {
        public string DocumentCode { get; set; }
        public string Reason { get; set; }
    }
}