using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Models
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
        public string MobileNUmber { get; set; }
    }
    public class Address
    {
        public string AddressCity { get; set; }
        public string AddressRegion { get; set; }
        public string AddressStreet { get; set; }
        public string AddressHouse { get; set; }
        public string AddressFull { get; set; }

        public void GetFullAddress()
        {
            if (FunctionBase.IsNullOrWhiteSpace(AddressHouse) == false)
            {
                AddressFull = $"{AddressHouse} {AddressStreet}, {AddressRegion}, {AddressCity}";
            }
            else
            {
                AddressFull = $"{AddressStreet}, {AddressRegion}, {AddressCity}";
            }
        }
    }

}