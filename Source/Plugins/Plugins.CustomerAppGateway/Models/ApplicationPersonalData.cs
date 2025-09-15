namespace Plugins.CustomerAppGateway.Models
{
    public class ApplicationPersonalData
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public int BirthDay { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public bool IsVerifyEmail { get; set; }
        public string IdentityNumber { get; set; }
        public string OldIdentityNumber { get; set; }
        public int IssueDate { get; set; }
        public string IssuePlace { get; set; }
        public string MaritalStatus { get; set; }

        public ApplicationAddressData HomeAddress { get; set; }
        public ApplicationAddressData AlternativeAddress { get; set; }
        public int? ResidentTimeYear { get; set; }
        public int? ResidentTimeMonth { get; set; }
        public string ResidentHouseType { get; set; }
        public int? NumberOfDependents { get; set; }
        public string Education { get; set; }
        public string KhachHangVietCredit { get; set; }
        public string ClcCtvVietCredit { get; set; }
        public string BaoHiemTheVay { get; set; }
    }
}