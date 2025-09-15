using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class CustomerUpdateInfoQueryData
    {
        public string FullName { get; set; }
        public string Email{ get; set; }
        public string Birthday { get; set; }
        public string Gender { get; set; }
        public Address PermanentAddress { get; set; }
        public Address ResidentialAddress { get; set; }
        public Address OfficeAddress { get; set; }
        public string IDNumber { get; set; }
        public string IDIssueDate { get; set; }
        public string IDCityOfIssue { get; set; }
        public bool IsHasCard { get; set; }
        public List<DocumentData> Documents { get; set; } = new List<DocumentData>();
        public string TicketGUID { get; set; }
        public string Status { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class Address
    {
        public string AddressCity { get; set; }
        public string AddressRegion { get; set; }
        public string AddressStreet { get; set; }
        public string AddressHouse { get; set; }
        public string AddressFull { get; set; }
    }

}