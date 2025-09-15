using System;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class SavisEFormCreateResponseData : SavisResponseData<EFormCreateData>
    {
    }

    [Serializable]
    public class EFormCreateData
    {
        public string EFormType { get; set; }
        public string DocumentCode { get; set; }
        public string IdentifierDevice { get; set; }
        public string FilePreviewUrl { get; set; }
        public string[] ListImagePreview { get; set; }
        public int DocumentStatus { get; set; }
        public string Consent { get; set; }
    }
}