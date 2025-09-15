using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    public class CardDeliveryTrackingData
    {
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
        public string orderCode { get; set; }
        public string status { get; set; }
        public string statusName { get; set; }
        public string delayCode { get; set; }
        public string delayNote { get; set; }
        public string deliveryNotes { get; set; }
        public string deliveryDate { get; set; }
        public string receiverName { get; set; }
        public string mailerTypeID { get; set; }
        public string length { get; set; }
        public string width { get; set; }
        public string height { get; set; }
        public string realWeight { get; set; }
        public string calWeight { get; set; }
        public string weight { get; set; }
        public string price { get; set; }
        public string priceFR { get; set; }
        public string farRegionFeeAmount { get; set; }
        public string fuelFeeAmount { get; set; }
        public string vatAmount { get; set; }
        public string totalServiceCost { get; set; }
        public string estimateRoutes { get; set; }
        public string confirmImage { get; set; }
        public string ratingNote { get; set; }
        public string ratingValue { get; set; }
        public Statuses[] statuses { get; set; }
        public Trackings[] trackings { get; set; }

    }

    public class Statuses
    {
        public string time { get; set; }
        public string status { get; set; }
        public string statusName { get; set; }
        public string trackingName { get; set; }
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