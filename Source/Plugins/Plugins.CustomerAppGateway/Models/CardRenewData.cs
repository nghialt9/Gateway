using Plugins.CustomerAppGateway.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(PortalModuleTable.TableCardRenew)]
    public class CardRenewData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public string Status { get; set; }
        public string DataStatus { get; set; }
        public string CompareType { get; set; }
        public string Reason { get; set; }
        public string DraftCompareType { get; set; }
        public string DraftReason { get; set; }
        public bool IsDraft { get; set; }
        public string CustomerFeedBack { get; set; }
        public string CMSCheck { get; set; }
        public string RenewalResult { get; set; }
        public string CardStatusChangeResult { get; set; }
        public long SMSCheckTime { get; set; }
        public string ExtractedMonth { get; set; }
        public string IdentificationNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string FullName { get; set; }
        public string AccountNumber { get; set; }
        public string Gender { get; set; }
        public long Birthday { get; set; }
        public string MobileNumber { get; set; }
        public string CardTypeGroupName { get; set; }
        public string Region { get; set; }
        public string CardStatus { get; set; }
        public string POSName { get; set; }
        public long CardExpirDate { get; set; }
        public string CardDeliveryAddress { get; set; }
        public long ExtractedDate { get; set; }
        public string ReissueType { get; set; }
        public string Owner { get; set; }
        public bool IsCustomerServiceCheck { get; set; }
    }
}
