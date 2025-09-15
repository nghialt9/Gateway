using System.Runtime.Serialization;

using Plugins.ApplicationGateway.Business;

namespace Plugins.ApplicationGateway.Models
{
    public class ApplicationAddressData
    {
        public string AddressType { get; set; }
        public string Street { get; set; } = string.Empty;
        public string WardCode { get; set; }
        public string DistrictCode { get; set; }
        public string CityCode { get; set; }
        public bool IsNewAddress { get; set; }

        [IgnoreDataMember]
        public object City
        {
            get
            {
                if (LocalCity == null && CityCode != null)
                {
                    if (IsNewAddress)
                    {
                        LocalCity = GeneralBusiness.GetNewCity(CityCode);
                    }
                    else
                    {
                        LocalCity = GeneralBusiness.GetCity(CityCode);
                    }
                }
                return LocalCity;
            }
        }
        private object LocalCity;

        [IgnoreDataMember]
        public DistrictData District
        {
            get
            {
                if (LocalDistrict == null && DistrictCode != null)
                {
                    LocalDistrict = GeneralBusiness.GetDistrict(DistrictCode);
                }
                return LocalDistrict;
            }
        }
        private DistrictData LocalDistrict;

        [IgnoreDataMember]
        public object Ward
        {
            get
            {
                if (LocalWard == null && WardCode != null)
                {
                    if (IsNewAddress)
                    {
                        LocalWard = GeneralBusiness.GetNewWard(WardCode);
                    }
                    else
                    {
                        LocalWard = GeneralBusiness.GetWard(WardCode);
                    }
                }
                return LocalWard;
            }
        }
        private object LocalWard;

        public string CityName
        {
            get
            {
                if (City is CityData city)
                {
                    return city.LocalName;
                }
                if (City is Cities cities)
                {
                    return cities.LocalName;
                }
                return null;
            }
        }

        public string DistrictName
        {
            get
            {
                return District != null ? District.LocalName : null;
            }
        }

        public string WardName
        {
            get
            {
                if (Ward is WardData ward)
                {
                    return ward.LocalName ?? WardCode;
                }
                if (Ward is NewWardData newWard)
                {
                    return newWard.WardName ?? WardCode;
                }
                return WardCode;
            }
        }
    }
}