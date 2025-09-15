using System;
using System.Collections.Generic;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CustomerReloadCacheBusiness
    {
        public static void Reload(string data, out string responseCode, out string description)
        {
            if (data.ToLower().Contains("universities"))
            {
                GeneralBusiness.ReloadUniversities();
                responseCode = ResponseEnum.Success;
                description = "Reload Universities Cache Data thành công";
                return;
            }

            responseCode = ResponseEnum.BadRequest;
            description = "Data không hợp lệ.";

        }
    }
}