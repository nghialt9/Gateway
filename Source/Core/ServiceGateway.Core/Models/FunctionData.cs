using System.Collections.Generic;

namespace ServiceGateway.Core.Models
{
    public class FunctionData : CacheData
    {
        public string FunctionID { get; set; }
        public string FunctionName { get; set; }
        public int DateBegin { get; set; }
        public int DateEnd { get; set; }
        public bool IsValidateSession { get; set; }
        public string CultureCode { get; set; }

        public List<FieldData> Fields { get; set; }
    }
}