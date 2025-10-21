using Plugins.ApplicationGateway.Tables;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(EcontractTable.TableCustomers)]
    public class CustomerData
    {
        [NotMapped]
        public EContractData EContract { get; set; }
        [Key]
        public string CIFNumber { get; set; }

        // User info
        public string CardType { get; set; }
        public string AccountNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string IdentityNumber { get; set; }
    }
}
