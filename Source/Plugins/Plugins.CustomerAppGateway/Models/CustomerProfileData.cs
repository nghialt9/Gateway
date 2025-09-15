using ServiceStack.Text;

namespace Plugins.CustomerAppGateway.Models
{
    [RuntimeSerializable]
    public class CustomerProfileData
    {
        public int UserID { get; set; }
        public long AccountID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string CIFNumber { get; set; }
        public string AccountNumber { get; set; }
        public string IdentityNumber { get; set; }
        public string PhoneNumber { get; set; }

        public bool IsHasLoanApplication { get; set; }
        public bool IsHasEContract { get; set; }
        public bool IsHasFasmo { get; set; }
    }
}