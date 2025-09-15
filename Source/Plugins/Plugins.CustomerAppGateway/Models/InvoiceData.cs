namespace Plugins.CustomerAppGateway.Models
{
    public class InvoiceData
    {
        public int InvoiceID { get; set; }
        public string InvoiceDate { get; set; }
        public decimal MinAmountDue { get; set; }
        public decimal TotalAmountDue { get; set; }
    }
}