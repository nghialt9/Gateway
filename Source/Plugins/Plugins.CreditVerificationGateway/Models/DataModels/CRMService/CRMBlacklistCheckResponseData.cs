using System;
using System.Collections.Generic;

namespace Plugins.CreditVerificationGateway.Models.DataModels.CRMService
{
    public class BlackListIndividual
    {
        public string id { get; set; }
        public DateTime DateRequest { get; set; }
        public string DepartmentRequest { get; set; }
        public string FullName { get; set; }
        public string IDCard { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string CriterionOfFraud { get; set; }
        public string Frauds { get; set; }
        public DateTime DateOfRecord { get; set; }
        public string Id { get; set; }
        public string Author { get; set; }
        public DateTime Created { get; set; }
        public string Editor { get; set; }
        public DateTime Modified { get; set; }
    }

    public class CRMBlacklistCheckResponseData
    {
        public int ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
        public List<BlackListIndividual> BlackListIndividuals { get; set; } = new List<BlackListIndividual>();
    }
}
