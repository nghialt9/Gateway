using System.Collections.Generic;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Providers;

namespace ServiceGateway.Core.Business
{
    internal static class FieldBusiness
    {
        public static List<FieldData> QueryListFields(string functionID)
        {
            return new FieldProvider().QueryListFields(functionID);
        }
    }
}