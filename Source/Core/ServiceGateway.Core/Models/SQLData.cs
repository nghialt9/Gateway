using System.Data;

namespace ServiceGateway.Core.Models
{
    public class SQLData
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public SqlDbType Type { get; set; }


        public SQLData(string name, object value, SqlDbType type = SqlDbType.VarChar)
        {
            Name = name;
            Value = value;
            Type = type;
        }
    }
}