using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaMobile2IDData
    {
        public KalapaMobile2IDData()
        {
            IDs = new List<Mobile2IDResponseData>();
        }

        public List<Mobile2IDResponseData> IDs { get; set; }
    }

    public class Mobile2IDResponseData
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Address { get; set; }
        public string DOB { get; set; }
    }
}