using System;

namespace ServiceGateway.Test.Models
{
    public class PaymentData
    {
        public long Account_ID { get; set; }
        public string Account_Number { get; set; }
        public int Aging_Period { get; set; }
        public DateTime Invoice_Date { get; set; }
        public DateTime Due_Date { get; set; }
        public float Min_Amount_Due { get; set; }
        public float Total_Amount_Due { get; set; }
        public float Available_Balance { get; set; }
        public bool Is_MAD_Paid { get; set; }
    }
}
