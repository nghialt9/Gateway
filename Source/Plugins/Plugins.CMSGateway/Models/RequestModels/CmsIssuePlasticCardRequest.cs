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
        public string House { get; set; }
        public string DistrictCode { get; set; }

        public string AddressType { get; set; }
        public string CityCode { get; set; }

        public string City
        {
            get
            {
                return GetAddressPartName(CityCode, (code) => GeneralBusiness.GetNewCity(code).CityName);

            }
            set => CityCode = value;
        }


        public string District
        {
            get
            {
                try
                {
                    string rs = GeneralBusiness.GetDistrict(DistrictCode).LocalName;
                    if (FunctionBase.IsNullOrWhiteSpace(rs))
                    {
                        return "..";
                    }
                    return rs;
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                    return "..";
                }
            }
            set => DistrictCode = value;
        }

        public string WardCode { get; set; }
        public string Ward
        {
            get
            {

                return GetAddressPartName(WardCode, (code) => GeneralBusiness.GetNewWard(code).WardName);
            }
            set => WardCode = value;
        }

        private string GetAddressPartName(string codeToLookup, Func<string, string> getNameFunction)
        {
            if (string.IsNullOrWhiteSpace(codeToLookup))
            {
                return string.Empty;
            }

            try
            {
                string resultName = getNameFunction(codeToLookup);

                if (FunctionBase.IsNullOrWhiteSpace(resultName))
                {
                    return codeToLookup;
                }

                return resultName;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return codeToLookup;
            }
        }

    }
}