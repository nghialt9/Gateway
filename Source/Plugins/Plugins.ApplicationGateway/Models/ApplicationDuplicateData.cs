using System;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationDuplicateData
    {
        public string ApplicationNumber { get; set; }
        public string StageName { get; set; }
        public string SubStageName { get; set; }
        public DateTime StageDateTime { get; set; }
        public string DecisionCode { get; set; }
        public string AccountStatus { get; set; }
        public DateTime? AccountCloseDate { get; set; }
    }
}