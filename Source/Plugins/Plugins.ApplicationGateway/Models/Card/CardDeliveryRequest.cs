using Plugins.ApplicationGateway.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;

namespace Plugins.ApplicationGateway.Models.RequestModels
{
    public class CardDeliveryRequest
    {
        public string CustomerNumber { get; set; }
        public string FullCardNumber { get; set; }
        public string ExtractedMonth { get; set; }
        public string CustomerFeedback { get; set; }
        public CmsIssuePlasticCardAddressRequest Address { get; set; }
        //public CmsIssuePlasticCardAddressRequest DeliveryAddress { get; set; }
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
                        throw new Exception("rs is null");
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
                        throw new Exception("rs is null");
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
                        throw new Exception("rs is null");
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