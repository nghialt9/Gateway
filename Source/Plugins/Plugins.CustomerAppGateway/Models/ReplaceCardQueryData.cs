using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Models
{
    public class ReplaceCardQueryData
    {
        public string CardID { get; set; }
        public string CardHolderName{ get; set; }
        public string CardMask { get; set; }
        public string DateExpire { get; set; }
        public string CardStatus { get; set; }
        public string AccountStatus { get; set; }
        public string AccountNumber { get; set; }
        public string ReplaceFee { get; set; }
        public bool IsAllowReplace { get; set; }
        public int MemNumber { get; set; }
        public List<AddressData> Addresses { get; set; }

        public class AddressData
        {
            public string AddressType { get; set; }
            public string Street { get; set; }
            public string City { get; set; }
            public string Region { get; set; }
            public string Address { get; set; }
        }
    }
}