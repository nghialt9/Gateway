using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;

namespace Plugins.CMSGateway.Models
{
    public class ECOMLimitParam
    {
        public string CustomerNumber { get; set; }
        public string AccountNumber { get; set; }
        public string LimitSumValue { get; set; }
        public string StartDate { get; set; }
        public int Action { get; set; }
        public DateTime DateStart => StartDate.ToDateTime(PatternEnum.DateUniversal);
    }
}