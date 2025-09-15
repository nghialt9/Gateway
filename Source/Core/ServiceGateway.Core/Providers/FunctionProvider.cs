using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class FunctionProvider : DataProvider
    {
        public List<FunctionData> QueryListFunctions(string applicationGUID, string functionID)
        {
            int.TryParse(functionID, out int id);
            Connector.AddParameter(ApplicationTable.ApplicationGUID, SqlDbType.VarChar, applicationGUID);
            Connector.AddParameter(FunctionTable.FunctionID, SqlDbType.Int, id);
            Connector.ExecuteProcedure<FunctionData, List<FunctionData>>(
                "dbo.Function_SP_QueryListFunctions",
                out List<FunctionData> result);
            return result;
        }
    }
}