using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    public class MasterData
    {
        public object Cities { get; set; } = new List<object>();
        public object Universities { get; set; } = new List<object>();
        public object Districts { get; set; } = new List<object>();
        public object Wards { get; set; } = new List<object>();
        public object IssuePlaces { get; set; } = new List<object>();
        public object Designations { get; set; } = new List<object>();
        public object Relationships { get; set; } = new List<object>();
        public object Genders { get; set; } = new List<object>();
        public object CardTypes { get; set; } = new List<object>();
        public object DocumentTypes { get; set; } = new List<object>();
        public object DeliveryAddress { get; set; } = new List<object>();
        public object PaymentDays { get; set; } = new List<object>();
        public object CompanyType { get; set; } = new List<object>();
        public object LabourContractType { get; set; } = new List<object>();
        public object Education { get; set; } = new List<object>();
        public object MaritalStatus { get; set; } = new List<object>();
        public object HouseType { get; set; } = new List<object>();
        public object IncomeType { get; set; } = new List<object>();
        public object SourceIncome { get; set; } = new List<object>();
        public object Napas247Members { get; set; } = new List<object>();
        public object PaymentConfig { get; set; } = new List<object>();
        public object PurposeOfLoan { get; set; } = new List<object>();
        public object EmployeeLevel { get; set; } = new List<object>();
        public object NewCity { get; set; } = new List<object>();
        public object NewWard { get; set; } = new List<object>();

    }
}