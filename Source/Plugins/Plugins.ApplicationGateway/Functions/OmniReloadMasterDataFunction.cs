using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class OmniReloadMasterDataFunction : MasterFunction
    {
        public override void Execute()
        {
            string scope = GetFieldValue(PluginFieldEnum.Scope);
            ReloadMasterDataResponse result = OmniBusiness.ReloadMasterData(RequestID, scope);

            if (result != null)
            {
                Content = result;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }
        }
    }
}
