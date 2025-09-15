using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    public class CardDeliveryTrackingData
    {
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
        public string orderCode { get; set; }
        public string status { get; set; }
        public string statusName { get; set; }
        public string fullName { get; set; }
        public string ratingNote { get; set; }
        public string ratingValue { get; set; }
        public Trackings[] trackings { get; set; }

    }

    public class Trackings
    {
        public string statusID { get; set; }
        public string statusName { get; set; }
        public string postOfficeID { get; set; }
        public string postOfficeName { get; set; }
        public string provinceID { get; set; }
        public string provinceName { get; set; }
        public string dateChange { get; set; }
        public string notes { get; set; }
    }
}