using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Models
{
    public class KBankExportData
    {
        public string SourcePlatform { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }

        public string LocalBirthDay;
        public string BirthDay
        {
            get => FunctionBase.FormatDate(LocalBirthDay);
            set => LocalBirthDay = value;
        }

        public string LocalIssueDate;
        public string IssueDate
        {
            get => FunctionBase.FormatDate(LocalIssueDate);
            set => LocalIssueDate = value;
        }

        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Street { get; set; }
        public string WardName { get; set; }
        public string DistrictName { get; set; }
        public string CityName { get; set; }
        public string ApplicationNumber { get; set; }
        public string AccountNumber { get; set; }
        public decimal RequestLimit { get; set; }
        public decimal ApproveLimit { get; set; }

        private string LocalResponseCode;

        public string ResponseCode
        {
            get => LocalResponseCode == "200" ? "Success" : "Failure";
            set => LocalResponseCode = value;
        }

        public string ResponseDescription { get; set; }
    }
}