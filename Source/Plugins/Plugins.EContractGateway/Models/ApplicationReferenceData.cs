using System;

namespace Plugins.EContractGateway.Models
{
    [Serializable]
    public class ApplicationReferenceData
    {
        public string Code { get; set; }
        public string Relationship { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
    }
}