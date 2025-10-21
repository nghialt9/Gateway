namespace Plugins.ScheduleGateway.Models
{
    public class AccountChangeData
    {
        public string UserId { get; set; }
        public string AccountNumber { get; set; }
        public long Version { get; set; }
        public string ChangeType { get; set; }
        public string UserStatus { get; set; }
        public decimal TotalCreditAmount { get; set; }
        public decimal AvailableCreditAmount { get; set; }
        public decimal UsedCreditAmount { get; set; }
        public decimal FreezeCreditAmount { get; set; }
        public decimal OverpaidBalanceAmount { get; set; }
        public string Currency { get; set; }
    }
}