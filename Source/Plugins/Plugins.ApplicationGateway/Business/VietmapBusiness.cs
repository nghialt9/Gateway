using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Business
{
    public static class VietmapBusiness
    {
        public static bool Search(
            string text, string requestId, out string responseCode,
            out VietmapSearchData response,
            out string message)
        {
            message = string.Empty;
            response = new VietmapSearchData();
            VietmapService service = new VietmapService(requestId);
            bool result = service.Search(text, out responseCode, out VietmapSearchResponseData responseData);
            if (result && responseData.code.Equals("OK"))
            {
                if( responseData.data.features != null && responseData.data.features.Length > 0)
                {
                    response.Longitude = responseData.data.features[0].geometry.coordinates[0];
                    response.Latitude = responseData.data.features[0].geometry.coordinates[1];
                    responseCode = ResponseEnum.Success;
                }
            }
            else
            {
                message = responseData.message;
            }
            return result;
        }
    }
}