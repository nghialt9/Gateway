using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.CustomerAppGateway.Models
{
    [Table(GeneralTable.TableUniversity)]
    public class UniversityData : CacheData
    {
        [Key]
        public int UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string TaxCode { get; set; }
        public string PhoneNumber { get; set; }
        public string WebsiteLogin { get; set; }
        public decimal Limit { get; set; }
        public bool IsRPALink { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Ward { get; set; }
        public string Address { get; set; }
        public bool IsDisable { get; set; }

        private void BindData()
        {
            if (GeneralBusiness.CityDatas == null)
            {
                GeneralBusiness.LoadNewCityDatas();
            }

            LocationCityData city = GeneralBusiness.FindCityData(City); ;
            _localCityCode = city?.CityCode;

            LocationDistrictData district = GeneralBusiness.FindDistrict(city, District);
            _localDistrictCode = district?.DistrictCode;

            _isSync = true;
        }

        private bool _isSync = false;
        private string _localCityCode;
        private string _localDistrictCode;

        [NotMapped]
        public string CityCode
        {
            get
            {
                if (_isSync == false)
                {
                    BindData();
                }

                return _localCityCode;
            }
        }

        [NotMapped]
        public string DistrictCode
        {
            get
            {
                if (_isSync == false)
                {
                    BindData();
                }

                return _localDistrictCode;
            }
        }
    }
}
