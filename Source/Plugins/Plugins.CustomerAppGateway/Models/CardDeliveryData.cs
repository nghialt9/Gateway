using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.CustomerAppGateway.Tables;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(CardDeliveryTable.TableCardDelivery)]
    public class CardDeliveryData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public string FullName { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public string ExternalCode { get; set; }

        public string Status { get; set; }

        public string FileName { get; set; }

        public string RatingValue { get; set; }

        public string RatingNote { get; set; }

        public string Ward { get; set; }

        public string District { get; set; }

        public string Province { get; set; }

        public string Note { get; set; }

        public string Mailman { get; set; }

        public DateTime ? CreatedAt { get; set; }

        public DateTime ? UpdatedAt { get; set; }
    }

    public class CardDeliveryResponse
    {
        public string FullName { get; set; }

        public string ExternalCode { get; set; }

        public string Status { get; set; }

        public string StatusDetail { get; set; }

        public string RatingValue { get; set; }

        public string RatingNote { get; set; }

        public string Mailman { get; set; }
        public string StatusOther { get; set; }
        public long Id { get; set; }
        public string StatusTicket { get; set; }
        public string UpdatedTime { get; set; }
    }
}