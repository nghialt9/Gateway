using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerEmbossedInfoRequestData
    {
        public string AccountNumber { get; set; }

        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();

        public string DeviceID { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }

        public string CurrentAddress { get; set; }
    }
}