namespace Plugins.ApplicationGateway.Models.OpesData
{
    public class OpesBaseResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }

    public class OpesResponseData : OpesBaseResponse
    {
        public OpesContent Content { get; set; }
    }

    public class OpesContent
    {
        public string PolNo { get; set; }
        public int PolSumId { get; set; }
        public int PolFee { get; set; }
        public int PolAmount { get; set; }
        public string PolEffectiveDate { get; set; }
        public string PolExprieDate { get; set; }
        public int PolTotalFee { get; set; }
        public string PolCertUrl { get; set; }
        public string PolProgCode { get; set; }
        public string PolPkgCode { get; set; }
        //Init
        public string TransactionId { get; set; }
        public string CustID { get; set; }
        public string ProposalNo { get; set; }
        /// <summary>
        /// Link request sign
        /// </summary>
        public string ProposalUrl { get; set; }
    }
}