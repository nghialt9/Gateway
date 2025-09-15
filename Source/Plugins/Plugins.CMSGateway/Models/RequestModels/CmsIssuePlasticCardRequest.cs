using Plugins.CMSGateway.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;

namespace Plugins.CMSGateway.Models.RequestModels
{
    public class CmsIssuePlasticCardRequest
    {
        public string CardId { get; set; }
        public string MemNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string FullCardNumber { get; set; }
        public string AccountNumber { get; set; }
        public CmsIssuePlasticCardAddressRequest Address { get; set; }
    }

    public class CmsIssuePlasticCardAddressRequest
    {
   public string AddressType { get; set; }
        public string CityCode { get; set; }

        public string City
        {
            get
            {
                try
                {
                    string rs = GeneralBusiness.GetCity(CityCode).LocalName;
                    if (FunctionBase.IsNullOrWhiteSpace(rs))
                    {
                        return CityCode;
                    }
                    return rs;
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                    return CityCode;
                }
            }
        }

        public string DistrictCode { get; set; }

        public string District
        {
            get
            {
                try
                {
                    string rs = GeneralBusiness.GetDistrict(DistrictCode).LocalName;
                    if (FunctionBase.IsNullOrWhiteSpace(rs))
                    {
                        return DistrictCode;
                    }
                    return rs;
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                    return DistrictCode;
                }
            }
        }

        public string WardCode { get; set; }

        public string Ward
        {
            get
            {
                try
                {
                    string rs = GeneralBusiness.GetWard(WardCode).LocalName;
                    if (FunctionBase.IsNullOrWhiteSpace(rs))
                    {
                        return WardCode;
                    }
                    return rs;
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                    return WardCode;
                }
            }
        }

        public string House { get; set; }
    }
}
