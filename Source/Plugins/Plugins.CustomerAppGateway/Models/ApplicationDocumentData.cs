using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class ApplicationDocumentData
    {
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }

        /// <summary>
        ///     URL/Base64
        /// </summary>
        public List<string> DocumentContent { get; set; }
        public List<string> DocumentPublic { get; set; }
        public List<string> DocumentPreview { get; set; }
        public List<string> DocumentResize { get; set; }

    }
}