namespace Plugins.CustomerAppGateway.Models
{
    public class ApplicationCompanyData
    {
        public string CompanyName { get; set; }
        public string CompanyType { get; set; }
        public string PhoneNumber { get; set; }
        public string JobTitle { get; set; }
        public long NetSalary { get; set; }
        public int SalaryDay { get; set; } = 1;
        public decimal OtherIncome { get; set; }

        /// <summary>Gets or sets number of years in job at current company.</summary>
        /// <value>The total years in job.</value>
        public int YearInJob { get; set; }
        public int MonthInJob { get; set; }

        /// <summary>Gets or sets number of years of work.</summary>
        /// <value>The total years of work.</value>
        public int YearInProfession { get; set; }
        public int MonthInProfession { get; set; }

        public ApplicationAddressData CompanyAddress { get; set; }
        public string LabourContractType { get; set; }
        public string IncomeType { get; set; }
        public string SalaryType { get; set; }
        public string Department { get; set; }
        public double? Bonus { get; set; }
        public string Industry { get; set; }
    }
}