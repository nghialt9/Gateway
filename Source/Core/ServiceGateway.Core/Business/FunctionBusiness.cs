using System.Collections.Generic;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    internal static class FunctionBusiness
    {
        public static List<FunctionData> QueryListFunctions(string applicationGUID, string functionID)
        {
            return new FunctionProvider().QueryListFunctions(applicationGUID, functionID);
        }
    }
}