using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    public class GetPublicLinksRequest
    {
        public List<ApplicationDocumentRequestData> DocumentInfo { get; set; } = new List<ApplicationDocumentRequestData>();
    }
}
