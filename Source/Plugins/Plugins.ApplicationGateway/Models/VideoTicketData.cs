using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableVideoTickets)]
    public class VideoTicketData
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TicketID { get; set; }
        
        public string RequestID { get; set; }
        public long DateTimeCreate { get; set; }
        public long DateTimeExpire { get; set; }
        public long DateTimeModify { get; set; }
        public string Remark { get; set; }

        #region CUSTOMER INFO
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }
        
        [Key, Column(Order = 1)]
        public string ApplicationNumber { get; set; }
        public string UserName { get; set; }
        public string UserToken { get; set; }
        public string UserLongitude { get; set; }
        public string UserLatitude { get; set; }
        public string UserAddress { get; set; }
        public bool? IsGoodFeedBack { get; set; }
        public bool? IsHasCall { get; set; }
        #endregion

        #region AGENT INFO
        public string AgentID { get; set; }
        public string AgentEmail { get; set; }
        public bool? AgentFeedBack { get; set; }
        public string AgentNote { get; set; }
        #endregion

        #region TICKET INFO
        public string Vendor { get; set; }
        
        [Key, Column(Order = 2)]
        public string TicketUniqueID { get; set; }
        public string TicketStatus { get; set; }
        public string TicketPreviousStatus { get; set; }
        public string Code { get; set; }
        public string Link { get; set; }
        #endregion

        #region CUSTOMER ACTION/VALIDATE
        public int FailCodeCount { get; set; }
        public int FailPhoneCount { get; set; }
        public int CountLinkClick { get; set; }
        public int? LostConnectCount { get; set; }
        public long DateTimeLinkFirstClick { get; set; }
        public long DateTimeLinkLastClick { get; set; }
        #endregion
    }
}