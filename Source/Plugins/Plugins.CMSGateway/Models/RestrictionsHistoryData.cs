using System;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    public class RestrictionsHistoryData
    {
        public long DateTime { get; set; }
        public bool Status { get; set; }
        public string Channel { get; set; }
        public string Marker { get; set; }
    }
}