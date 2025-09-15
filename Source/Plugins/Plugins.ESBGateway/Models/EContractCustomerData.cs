using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ESBGateway.Models
{
    [Table("Customers")]
    public class EContractCustomerData
    {
        [Key]
        public string CIFNumber { get; set; }

        public bool IsSignEForm { get; set; }
        public bool IsSignEContract { get; set; }

        // User info
        public string CardType { get; set; }
        public string AccountNumber { get; set; }
        public string CardMark { get; set; }
        public string SaleConsultant { get; set; }
        public string ApplicationNumber { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string IdentityNumber { get; set; }
    }
}
