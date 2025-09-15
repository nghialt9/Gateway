using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Plugins.EContractGateway.Tables;

namespace Plugins.EContractGateway.Models
{
    [Table(EContractTable.TableCustomers)]
    public class CustomerData
    {
        [NotMapped]
        public EContractData EContract { get; set; }

        [NotMapped]
        public EFormData EForm { get; set; }

        [NotMapped]
        public CustomerDeviceData Device => Devices.FirstOrDefault();

        [ForeignKey(nameof(CIFNumber))]
        public ICollection<CustomerDeviceData> Devices { get; set; }

        public CustomerData()
        {
            Devices = new List<CustomerDeviceData>();
        }

        [Key]
        public string CIFNumber { get; set; }

        public bool IsSignEForm { get; set; }
        public bool IsSignEContract { get; set; }
        public bool IsSignEFormDisbursement { get; set; }
        public bool IsSignEContractDisbursement { get; set; }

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