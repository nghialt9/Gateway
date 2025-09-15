using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

using ServiceGateway.Core.Models;

namespace Plugins.ApplicationGateway.Models
{
    [Table(GeneralTable.TablePartnerPayment)]
    public class PartnerPaymentData : CacheData
    {
        [Key]
        public string PartnerCode { get; set; }
        public string PartnerName { get; set; }
        public string PartnerURL { get; set; }
        public string MerchantCode { get; set; }
        public string MerchantKey { get; set; }
        public string IpnUrl { get; set; }
        public string LogoUrl { get; set; }
        public string PromotionText { get; set; }
        public string TerminalCodeApp { get; set; }
        public string TerminalCodeWeb { get; set; }
        public int MinAmount { get; set; }
        public int FeeAmount { get; set; }
        public int LimitTransactions { get; set; }
        public string Version { get; set; }
        public bool IsDisable { get; set; }
    }
}