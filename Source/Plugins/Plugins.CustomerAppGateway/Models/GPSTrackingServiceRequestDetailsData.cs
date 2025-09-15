using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingServiceRequestDetailsData
    {

        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "status")]
        public int Status { get; set; }

        [DataMember(Name = "isConfirmed")]
        public string IsConfirmed { get; set; }

        [DataMember(Name = "customerFullname")]
        public string CustomerFullname { get; set; }

        [DataMember(Name = "customerPID")]
        public string CustomerPID { get; set; }

        [DataMember(Name = "customerPhoneNumber")]
        public string CustomerPhoneNumber { get; set; }

        [DataMember(Name = "productName")]
        public string ProductName { get; set; }

        [DataMember(Name = "moneyRequest")]
        public int MoneyRequest { get; set; }

        [DataMember(Name = "address")]
        public string Address { get; set; }

        [DataMember(Name = "geometry")]
        public string GeometryObject { get; set; }

        [DataMember(Name = "note")]
        public string Note { get; set; }

        [DataMember(Name = "deviceToken")]
        public string DeviceToken { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime CreatedAt { get; set; }

        [DataMember(Name = "meetingTime")]
        public DateTime? MeetingTime { get; set; }

        [DataMember(Name = "reqReasonId")]
        public string ReqReasonId { get; set; }

        [DataMember(Name = "rating")]
        public int? Rating { get; set; }

        [DataMember(Name = "ratingReason")]
        public string RatingReason { get; set; }

        [DataMember(Name = "scanTime")]
        public DateTime? ScanTime { get; set; }

        [DataMember(Name = "exchContent")]
        public string ExchContent { get; set; }

        [DataMember(Name = "saleCode")]
        public string SaleCode { get; set; }

        [DataMember(Name = "saleAddress")]
        public string SaleAddress { get; set; }

        [DataMember(Name = "saleMeetingTime")]
        public DateTime? SaleMeetingTime { get; set; }

        [DataMember(Name = "saleNote")]
        public string SaleNote { get; set; }

        [DataMember(Name = "refId")]
        public string RefId { get; set; }

        [DataMember(Name = "sale")]
        public GPSTrackingServiceSale Sale { get; set; }

        [DataMember(Name = "reason")]
        public GPSTrackingServiceReason Reason { get; set; }     
    }

    [DataContract]
    public class GPSTrackingServiceSale
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "parentId")]
        public string ParentId { get; set; }

        [DataMember(Name = "fullName")]
        public string FullName { get; set; }

        [DataMember(Name = "password")]
        public string Password { get; set; }

        [DataMember(Name = "phoneNumber")]
        public string PhoneNumber { get; set; }

        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "avatar")]
        public string Avatar { get; set; }

        [DataMember(Name = "status")]
        public int Status { get; set; }

        [DataMember(Name = "code")]
        public string Code { get; set; }

        [DataMember(Name = "avgRating")]
        public float AvgRating { get; set; }

        [DataMember(Name = "isHavingReq")]
        public bool IsHavingReq { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime CreatedAt { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime UpdatedAt { get; set; }

    }

    [DataContract]
    public class GPSTrackingServiceReason
    {
        [DataMember(Name = "id")]
        public string Id { get; set; }

        [DataMember(Name = "parentId")]
        public string ParentId { get; set; }

        [DataMember(Name = "type")]
        public int Type { get; set; }

        [DataMember(Name = "content")]
        public string Content { get; set; }

        [DataMember(Name = "createdAt")]
        public DateTime? CreatedAt { get; set; }

        [DataMember(Name = "updatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
