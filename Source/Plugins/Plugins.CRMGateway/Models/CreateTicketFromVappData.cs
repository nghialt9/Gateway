using System.Collections.Generic;

namespace Plugins.CRMGateway.Models
{
    public class CreateTicketFromVappData
    {
        public string AccountNumber { get; set; }
        public string CIFNumber { get; set; }
        public string Subject { get; set; }
        public string FieldDetail { get; set; }
        public string Desc { get; set; }
        public string PlasticType { get; set; }
        public string Documents { get; set; }
        public string CardReasonLiquidation { get; set; }
    }
}