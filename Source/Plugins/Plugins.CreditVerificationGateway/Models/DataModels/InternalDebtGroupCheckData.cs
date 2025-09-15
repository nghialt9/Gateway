namespace Plugins.CreditVerificationGateway.Models.DataModels
{
    public class InternalDebtGroupCheckData
    {
        public string MaxDueDebt { get; set; }
        public string MaxOverDueDebt { get; set; }
        public string OverDueDate { get; set; }
        public string IdentifyCard { get; set; }
        public string OldIdentifyCard { get; set; }
        public string PhoneNumber { get; set; }
    }
}
