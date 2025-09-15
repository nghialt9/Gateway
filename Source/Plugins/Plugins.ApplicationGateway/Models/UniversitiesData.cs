using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Tables;
using ServiceGateway.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableUniversity)]
    public class UniversitiesData : CacheData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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
            CityData city = GeneralBusiness.FindCity(City); ;
            _localCityCode = city?.CityCode;
            _localCityName = city?.LocalName;

            DistrictData district = GeneralBusiness.FindDistrict(District);
            _localDistrictCode = district?.DistrictCode;
            _localDistrictName = district?.LocalName;

            WardData ward = GeneralBusiness.GetWard(Ward);
            _localWardName = ward.LocalName;

            _isSync = true;
        }

        private bool _isSync = false;
        private string _localCityCode;
        private string _localDistrictCode;

        private string _localCityName;
        private string _localDistrictName;
        private string _localWardName;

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
        
        public string CityName
        {
            get
            {
                if (_isSync == false)
                {
                    BindData();
                }

                return _localCityName;
            }
        }
        
        public string DistrictName
        {
            get
            {
                if (_isSync == false)
                {
                    BindData();
                }

                return _localDistrictName;
            }
        }
        
        public string WardName
        {
            get
            {
                if (_isSync == false)
                {
                    BindData();
                }

                return _localWardName;
            }
        }
    }
}
