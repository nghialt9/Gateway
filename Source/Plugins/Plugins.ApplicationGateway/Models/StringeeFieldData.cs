using System.Runtime.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class StringeeFieldData
    {
        [DataMember(Name = "field_value")]
        public string FieldValue { get; set; }

        [DataMember(Name = "field_key")]
        public string FieldKey { get; set; }

        public StringeeFieldData(string key, string value)
        {
            FieldKey = key + string.Empty;
            FieldValue = value + string.Empty;
        }
    }
}