using Plugins.PortalGateway.Business;
using Plugins.PortalGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.PortalGateway.Functions
{
    public class PortalPrintFunction : MasterFunction
    {
        protected new PrintData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    //RequestContent.SerialNumber,
                    RequestContent.ComputerName,
                    RequestContent.UserName))
            {
                return;
            }

            bool result = PrintBusiness.Print(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}