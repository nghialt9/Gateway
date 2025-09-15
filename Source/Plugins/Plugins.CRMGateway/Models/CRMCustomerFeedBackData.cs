using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    public class CRMCustomerFeedBackData
    {
        public CRMCustomerFeedBackData()
        {
            CustomerFeedbacks = new List<Feedback>();
        }

        public string Subject { get; set; } = "OB - Tái Cấp thẻ";
        public string FieldDetail { get; set; } = "OB - Liên hệ Tái cấp thẻ";
        public List<Feedback> CustomerFeedbacks { get; set; }
    }

    public class Feedback
    {
        public string AccountNumber { get; set; }

        public string CustomerFeedback { get; set; }
        
        public string Address { get; set; }
    }
}