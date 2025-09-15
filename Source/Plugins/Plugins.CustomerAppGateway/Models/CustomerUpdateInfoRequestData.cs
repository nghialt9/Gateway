using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerUpdateInfoRequestData
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public DateTime? DOB { get; set; }

        public string Sex { get; set; }

        public string PermanentAddress { get; set; }

        public string ResidentialAddress { get; set; }

        public string OfficeAddress { get; set; }

        public string IDCard { get; set; }

        public DateTime? IDCardCreatedDate { get; set; }

        public string IDCardPlace { get; set; }

        public bool IsLivenessCheck { get; set; }

        public string LivenessCheckRequestID { get; set; }

        public string LivenessCheckType { get; set; } = "PASSIVE";

        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();

        public string DeviceID { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }

        public string CurrentAddress { get; set; }

        public bool IsHasCard { get; set; }
        public string PhoneNumber { get; set; }
    }
}