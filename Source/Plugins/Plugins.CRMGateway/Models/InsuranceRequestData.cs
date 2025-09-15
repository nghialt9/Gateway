namespace Plugins.CRMGateway.Models
{
    public class InsuranceRequestData
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Birthday { get; set; }
        public string IdentityCardNumber { get; set; }
        public string IdentityCardIssuedAt { get; set; }
        public string IdentityCardIssuedDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string RegisteredAddressCity { get; set; }
        public string RegisteredAddressDistrict { get; set; }
        public string RegisteredAddressStreet { get; set; }
        public string ResidentialAddressCity { get; set; }
        public string ResidentialAddressDistrict { get; set; }
        public string ResidentialAddressStreet { get; set; }
        public string CLC { get; set; }
        public string OTPType { get; set; }
        public string ConfirmDate { get; set; }

    }
}
