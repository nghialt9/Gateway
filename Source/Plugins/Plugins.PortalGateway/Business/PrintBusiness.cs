using Plugins.PortalGateway.Models;
using Plugins.PortalGateway.Providers;

using ServiceGateway.Library.Global;

namespace Plugins.PortalGateway.Business
{
    public static class PrintBusiness
    {
        public static bool Print(PrintData printInfo)
        {
            printInfo.DateTimeCreate = FunctionBase.GetDateTimeModify();
            return PortalContext.Print(printInfo);
        }
    }
}