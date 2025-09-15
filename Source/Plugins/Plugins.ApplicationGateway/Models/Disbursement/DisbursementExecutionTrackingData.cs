namespace Plugins.ApplicationGateway.Models.Disbursement
{
    public class DisbursementExecutionTrackingData
    {
        public string RequestId { get; set; }
        public string CIFNumber { get; set; }
        public string BusinessStep { get; set; }
        public bool Succeed { get; set; }
        public string MoreInfo { get; set; }

        public DisbursementExecutionTrackingData Move(string BusinessStep, bool Succeed, string MoreInfo = null)
        {
            this.BusinessStep = BusinessStep;
            this.Succeed = Succeed;
            this.MoreInfo = MoreInfo;
            return this;
        }
    }
}
