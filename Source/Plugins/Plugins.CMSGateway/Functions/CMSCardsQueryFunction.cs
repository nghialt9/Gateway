using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Functions
{
    public class CMSCardsQueryFunction : MasterFunction
    {
        //lay tu ham CMSCustomerQuery
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            
            List<CustomerData> customers = null;
            if (string.IsNullOrEmpty(cifNumber))
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }
            else
            {
                customers = CustomerBusiness.GetListCustomerByCIFNumber(cifNumber);
            }

            if (customers == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }

            ResponseCode = ResponseEnum.Success;
            Content = customers;
        }
    }
}
