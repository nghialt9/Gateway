using System;
using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;

namespace ServiceGateway.Core.Extension
{
    public class SQLParameters
    {
        private readonly HashSet<string> Keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public List<SQLData> Items = new List<SQLData>();


        public void Add(string name, object value, SqlDbType type = SqlDbType.VarChar)
        {
            // Empty or Duplicated => Exit
            if (string.IsNullOrWhiteSpace(name) || Keys.Add(name) == false)
            {
                return;
            }

            Items.Add(new SQLData(name, value, type));
        }
    }
}