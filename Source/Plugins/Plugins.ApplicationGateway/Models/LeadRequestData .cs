using ServiceStack.Text;

namespace Plugins.ApplicationGateway.Models
{
    public class LeadRequestData
    {
        public string LeadUniqueID { get; set; }
        public string ApplicationGUID { get; set; }

        public JsonObject LeadInfo { get; set; }
    }
}