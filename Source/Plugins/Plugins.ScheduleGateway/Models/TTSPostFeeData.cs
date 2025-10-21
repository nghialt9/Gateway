namespace Plugins.ScheduleGateway.Models
{
    public class TTSPostFeeData
    {
        public string AccountNumber { get; set; }
        public int FeeAmount { get; set; }
        public string RequestId { get; set; }
        public string SubRequestId { get; set; }
        public string UserId { get; set; }
        public byte Tenor { get; set; }
        public int TotalAmount { get; set; }
        public int AmountCaptured { get; set; }
        public int AmountRefunded { get; set; }
    }
}
