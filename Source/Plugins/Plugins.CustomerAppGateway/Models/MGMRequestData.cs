using System.Collections.Generic;

using ServiceGateway.Library.Extension;

namespace Plugins.CustomerAppGateway.Models
{
    public class MGMRequestData
    {
        public List<MGMLeadRequestData> Leads { get; set; }
        public MGMData MGM { get; set; }
    }
}