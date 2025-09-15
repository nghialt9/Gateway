namespace ServiceGateway.Core.Models
{
    public class FieldData
    {
        public string FieldName { get; set; }
        public bool IsRequire { get; set; }
        public string DataType { get; set; }
        public string DefaultValue { get; set; }
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
    }
}