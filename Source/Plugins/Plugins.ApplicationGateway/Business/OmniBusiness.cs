using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Models;

namespace Plugins.ApplicationGateway.Business
{
    public class OmniBusiness
    {
        public static ReloadMasterDataResponse ReloadMasterData(
            string requestID,
            string scope
            )
        {
            //Reload Application universities Cache Data 
            GeneralBusiness.ReloadUniversities();

            ReloadMasterDataResponse response = new OmniService(requestID).ReloadMasterData(scope);
            if (response != null)
            {
                return response;
            }
            return null;
        }
    }
}
