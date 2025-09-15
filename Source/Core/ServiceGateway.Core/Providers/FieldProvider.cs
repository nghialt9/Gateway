using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class FieldProvider : DataProvider
    {
        public List<FieldData> QueryListFields(string functionID)
        {
            Connector.AddParameter(FunctionTable.FunctionID, SqlDbType.Int, int.Parse(functionID));
            Connector.ExecuteProcedure<FieldData, List<FieldData>>(
                "dbo.Field_SP_QueryListFields",
                out List<FieldData> result);
            return result;
        }
    }
}