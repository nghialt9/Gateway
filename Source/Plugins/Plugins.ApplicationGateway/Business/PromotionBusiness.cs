using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Business
{
    public static class PromotionBusiness
    {
        public static bool GetTicketPromotion(string accountNumber, string campaignName, out TicketPromotionResponse response)
        {
            TicketPromotionResponse result =
                ODSContext.GetGetTicketPromotion(accountNumber, campaignName);
            response = result;
            return true;
        }
    }
}
