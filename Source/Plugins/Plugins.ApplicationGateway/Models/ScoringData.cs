using System;

namespace Plugins.ApplicationGateway.Models
{
    public class ScoringData
    {
        public double AnnualGrossIncome { get; set; }
        public double AnnualNetIncome { get; set; }
        public double CardLimit { get; set; }
        public double GrossMonthlyIncome { get; set; }
        public double IncomeFromOtherSources { get; set; }
        public double RequestLimit { get; set; }
        public int NumberOfChildren { get; set; }
        public int NumberOfDependents { get; set; }
        public double YearsInJob { get; set; }
        public DateTime EmploymentFrom { get; set; }
        public string Age { get; set; }
        public string ApplicationID { get; set; }
        public string AddressType { get; set; }
        public string CardExpiry { get; set; }
        public string CardType { get; set; }
        public string City { get; set; }
        public string CompanyType { get; set; }
        public string EmployerStatus { get; set; }
        public string EmploymentLocation { get; set; }
        public string EmploymentStatus { get; set; }
        public string EmploymentType { get; set; }
        public string Industry { get; set; }
        public string MaritalStatus { get; set; }
        public string NatureOfBusiness { get; set; }
        public string OccupationType { get; set; }
        public string PCBResponseXML { get; set; }
        public string Product { get; set; }
        public string PromoCode { get; set; }
        public string ResidentType { get; set; }
        public string State { get; set; }
        public string SubIndustry { get; set; }
    }
}
