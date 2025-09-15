using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSInstalmentLoanCreateFunction : MasterFunction
    {
        protected new InstalmentLoansRequestData RequestContent;
        public override void Execute()
        {
            bool result = InstalmentBusiness.CMSInstalmentLoanCreate(RequestID, RequestContent, out Description, out ResponseCode);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
