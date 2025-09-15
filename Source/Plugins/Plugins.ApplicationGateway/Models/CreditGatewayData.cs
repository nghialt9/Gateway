using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableCreditGateway)]
    public class CreditGatewayData
    {
        [Key]
        public Guid Id { get; set; }

        public string PhoneNumber { get; set; }

        public string IdentityCardNumber { get; set; }

        public string PCBWorstStatus3 { get; set; }

        public string PCBWorstStatus6 { get; set; }

        public string PCBWorstStatus12 { get; set; }

        public string PCBWorstStatus24 { get; set; }

        public bool PCBResult { get; set; }

        public DateTime PCBDateTimeCreateFirst { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
