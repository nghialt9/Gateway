namespace Plugins.CreditVerificationGateway.Models.DataModels.PCBService
{
    public class QueryPCBResponseData
    {
        public string Status { get; set; }
        public string ResultId { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
        public string XmlDataErrorRespone { get; set; }
        public PcbDataRtdmSummary PcbData { get; set; }
    }

    public class PcbDataRtdmSummary
    {
        public long RiEcCiReqOutputId { get; set; }
        public string XmlDataRespone { get; set; }
    }

}
