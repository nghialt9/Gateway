using System;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class VerifyChipResponseData
    {
        public VerifyChipResponseDetailData Result { get; set; } = new VerifyChipResponseDetailData();
        public string Signature { get; set; }
    }

    [Serializable]
    public class VerifyChipResponseDetailData
    {
        public int ExitCode { get; set; }
        public bool Result { get; set; }
        public string Message { get; set; }
        public string ActivityID { get; set; }
    }
}