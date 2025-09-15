using System;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    public class ECOMData
    {
        public string CardID { get; set; }
        public int MemNumber { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public bool IsOn { get; set; }
        public string Maker { get; set; }
    }
}