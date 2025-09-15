using System;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class SavisEFormSignResponseData : SavisResponseData<EFormSignData>
    {
    }

    [Serializable]
    public class EFormSignData
    {
        public string DocumentCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string FilePreviewUrl { get; set; }
        public string[] ListImagePreview { get; set; }
    }
}