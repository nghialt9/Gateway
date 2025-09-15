
using Plugins.ApplicationGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class MasterDataQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            Content = ApplicationBusiness.GetMasterData();
            ResponseCode = ResponseEnum.Success;
        }
    }
}