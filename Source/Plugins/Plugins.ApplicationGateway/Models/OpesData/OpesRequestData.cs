namespace Plugins.ApplicationGateway.Models.OpesData
{
    public class OpesRequestData
    {
        public string TransactionId { get; set; }

        public string CustAddress { get; set; }
        /// <summary>
        /// DD/MM/YYYY
        /// </summary>
        public string CustDob { get; set; }
        public string CustEmail { get; set; }
        /// <summary>
        /// M of F
        /// </summary>
        public string CustGender { get; set; }
        public string CustID { get; set; }
        public string CustName { get; set; }
        public string CustPhone { get; set; }
        public string AgreementNo { get; set; }
        /// <summary>
        /// DD/MM/YYYY
        /// </summary>
        public string InsStartDate { get; set; }
        /// <summary>
        /// DD/MM/YYYY
        /// </summary>
        public string InsEndDate { get; set; }

        public string InsRate { get; set; }
        public int LoanAmount { get; set; }
        public int InsPremium { get; set; }
    }
}