using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class CredoLabScoringResponseData
    {
        public CredoLabScoringResponseData()
        {
            scores = new List<Scores>();
        }
        public string requestedDate { get; set; }
        public string requestor { get; set; }

        public DatasetInfo datasetInfo { get; set; }
        public List<Scores> scores { get; set; }
        public List<Fragments> fragments { get; set; }
    }

    public class DatasetInfo
    {
        public string referenceNumber { get; set; }
        public string uploadDate { get; set; }
        public int source { get; set; }
    }
    public class Scores
    {
        public string Code { get; set; }
        public double? Value { get; set; }
        public double? Probability { get; set; }
    }
    
    public class Fragments
    {
        public string Code { get; set; }
        public List<FragmentValue> Value { get; set; }
    }

    public class FragmentValue
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}