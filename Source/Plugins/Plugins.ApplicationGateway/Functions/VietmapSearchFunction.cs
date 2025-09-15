using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class VietmapSearchFunction : MasterFunction
    {
        public override void Execute()
        {
            string text = GetFieldValue(PluginFieldEnum.Text);

            if (string.IsNullOrWhiteSpace(text))
            {
                Description = "Must have value text";
                return;
            }
            bool result = VietmapBusiness.Search(
                text, RequestID, out ResponseCode, out VietmapSearchData responseData,
                out Description); 
            if (result)
            {
                Content = responseData;
                Description = ResponseEnum.GetDescription(ResponseCode);
            }
        }
    }
}