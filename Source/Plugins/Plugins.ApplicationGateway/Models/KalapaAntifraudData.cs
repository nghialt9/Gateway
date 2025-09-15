using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class KalapaAntifraudData
    {
        public int NumOrg { get; set; }
        public double? Percentile { get; set; }
        public int SumPresCount1m { get; set; }
        public int SumPresCount3m { get; set; }    
        public int SumPresCount6m { get; set; }
        public int SumDebtCount3m { get; set; }
        public int SumDebtCount6m { get; set; }
        public SummaryData Summary { get; set; }
    }

    public class SummaryData
    {
        public PrescreeningData Prescreening { get; set; }
        public DebtCollectionData DebtCollection { get; set; }
    }

    public class PrescreeningData
    {
        public int Count1m { get; set; }
        public int Count3m { get; set; }
        public int Count6m { get; set; }
    }

    public class DebtCollectionData
    {
        public int Count3m { get; set; }
        public int Count6m { get; set; }
    }
}