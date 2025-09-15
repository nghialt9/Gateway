using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    [DataContract]
    public class GPSTrackingRequestData
    {
        [DataMember]
        public string Id { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public int Status { get; set; }

        [DataMember]
        public bool HasCLC { get; set; }

        [DataMember]
        public string StatusMsg
        {
            get
            {
                switch (Status)
                {
                    case 0:
                        return "Tạo mới";
                    case 1:
                        return "Yêu cầu đang xử lý";
                    case 2:
                        return "Yêu cầu đã xử lý thành công";
                    case 3:
                        return "Thất bại";
                    case 4:
                        return "Đã hủy";
                    default:
                        return "Không rõ";
                }
            }
        }

        [DataMember]
        public string CustomerFullname { get; set; }

        [DataMember]
        public string CustomerPID { get; set; }

        [DataMember]
        public string CustomerPhoneNumber { get; set; }

        [DataMember]
        public string ReferralCode { get; set; }


        [DataMember]
        public long CreatedAt { get; set; }

        [DataMember]
        public string Address { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public int MoneyRequest { get; set; }


        [DataMember(Name = "Sale")]
        public GPSTrackingSaleData Sale { get; set; }

        [DataMember(Name = "Rating")]
        public GPSTrackingRatingData Rating { get; set; }

        [DataMember(Name = "Sales")]
        public List<GPSTrackingAssignSaleData> Sales { get; set; }
    }
}
