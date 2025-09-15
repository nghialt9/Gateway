using System.Collections.Generic;
using Newtonsoft.Json;
using Plugins.ApplicationGateway.Enum;

namespace Plugins.ApplicationGateway.Models
{
    public class CardInformationData
    {
        public CardInformationData()
        {
            CardData = new CardData();
        }
        public CardData CardData { get; set; }
        public List<CardDeliveryData> CardDeliverys { get; set; }
        public List<AddressData> AddressData { get; set; }
    }

    public class AddressData
    {
        public string AddressType { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Address { get; set; }
    }

    public class CardData
    {
        private short CardBlankType { get; set; }
        public string CardType => CardTypeEnum.GetDescription(CardBlankType.ToString());
        public string PhysicalCardStatus { get; set; }
        [JsonIgnore]
        public short MemNumber { get; set; }
    }

    public class RestrictionData
    {
        public bool ATMStatus { get; set; }
        public bool POSStatus { get; set; }
        public bool EcomStatus { get; set; }
    }
}
