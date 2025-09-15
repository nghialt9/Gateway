using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaID2MobileData
    {
        public KalapaID2MobileData()
        {
            IDs = new List<ID2MobileResponseData>();
        }

        public List<ID2MobileResponseData> IDs { get; set; }
    }

    public class ID2MobileResponseData
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public string DOB { get; set; }
        public string ActiveDate { get; set; }
    }
}