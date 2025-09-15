using ServiceGateway.Library.Global;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Plugins.CustomerAppGateway.Models
{
    public class RestrictionsHistoryData
    {
        public string MonthYear => GetMonthYear(DateTime);
        public long DateTime { get; set; }
        public bool Status { get; set; }
        public string Channel { get; set; }
        public string Marker { get; set; }

        private string GetMonthYear(long dateTime)
        {
            DateTime date = FunctionBase.GetDate(dateTime.ToString());
            return string.Format("Tháng {0} năm {1}", date.Month.ToString("00"), date.Year);
        } 
    }
}