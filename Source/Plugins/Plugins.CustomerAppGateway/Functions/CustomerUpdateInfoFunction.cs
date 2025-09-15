using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerUpdateInfoFunction : MasterFunction
    {
        protected new CustomerUpdateInfoRequestData RequestContent;
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            List<DocumentData> documents = new List<DocumentData>();
            foreach (DocumentData document in RequestContent.Documents)
            {
                bool isEmpty = string.IsNullOrWhiteSpace(document.DocumentContent) && string.IsNullOrWhiteSpace(document.DocumentURL);

                if (isEmpty == false)
                {
                    documents.Add(document);
                }
            }

            bool result = CustomerServiceBusiness.UpdateCustomerInfo(
                RequestID,
                RequestContent,
                documents,
                customerProfile.CIFNumber,
                customerProfile.AccountNumber,
                out object outcome,
                out ResponseCode,
                out Description);
            if (result)
            {
                Content = outcome;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}