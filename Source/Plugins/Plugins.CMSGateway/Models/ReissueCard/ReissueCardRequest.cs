using Plugins.CMSGateway.Enum;

namespace Plugins.CMSGateway.Models.ReissueCard
{
    public class ReissueCardRequest
    {
        public string CustomerNumber { get; set; }
        public long CardID { get; set; }
        public ReissueCardEnum Type { get; set; }
    }
}
