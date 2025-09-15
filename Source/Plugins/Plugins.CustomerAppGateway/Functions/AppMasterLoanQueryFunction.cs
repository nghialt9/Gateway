using Plugins.CustomerAppGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class AppMasterLoanQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            Content = MasterBusiness.GetMasterData();
            ResponseCode = ResponseEnum.Success;
        }
    }
}