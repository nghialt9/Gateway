using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaScoreData
    {
        public KalapaScoreData()
        {
            SInfos = new List<DataInfo>();
        }

        public List<DataInfo> SInfos { get; set; }
    }

    public class DataInfo
    {
        public int Score { get; set; }
        public string Name { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool PriorityGroup { get; set; }
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }
        public string Size { get; set; }
        public double? Percentile { get; set; }
        public double? TotalPercentile { get; set; }
    }
}