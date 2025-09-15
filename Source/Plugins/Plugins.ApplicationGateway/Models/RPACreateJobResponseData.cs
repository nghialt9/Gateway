using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class RPACreateJobResponseData
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string duaDate { get; set; }
        public string creationTime { get; set; }
        public string startTime { get; set; }

        public static implicit operator RPACreateJobResponseData(string v)
        {
            throw new NotImplementedException();
        }
    }
}