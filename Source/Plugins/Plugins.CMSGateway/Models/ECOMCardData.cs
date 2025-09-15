using System;

namespace Plugins.CMSGateway.Models
{
    public class ECOMCardData
    {
        public string CardID { get; set; }
        public string CardNumber{ get; set; }
        public int MemNumber { get; set; }

        public bool ATMStatus { get; set; }
        public bool POSStatus { get; set; }
        public bool EcomStatus { get; set; }

        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string CardStatus { get; set; }

        public string PlasticId { get; set; }
        public string CustomerId { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int Status { get; set; }

        public string ErrorCode { get; set; }
        public string ErrorDesc { get; set; }
    }
}