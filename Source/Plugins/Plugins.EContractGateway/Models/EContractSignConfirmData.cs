namespace Plugins.EContractGateway.Models
{
    public class EContractSignConfirmData
    {
        public string CIFNumber { get; set; }
        public string OTP { get; set; }

        public string RequestID { get; set; }
        public string DeviceID { get; set; }
        public string PartnerRequestID { get; set; }
        public string SadRequestID { get; set; }
        public string JWT { get; set; }
        public string LoanType { get; set; }
    }
}