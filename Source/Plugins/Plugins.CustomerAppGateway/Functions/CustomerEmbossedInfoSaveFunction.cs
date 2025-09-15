using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerEmbossedInfoSaveFunction : MasterFunction
    {
        protected new CustomerEmbossedInfoRequestData RequestContent;
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            if (RequestContent.Documents.Count == 0)
            {
                Description = "Vui lòng chụp hình mặt trước thẻ!";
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

            bool result = CustomerServiceBusiness.CreateEmbossedInfo(
                RequestID,
                RequestContent,
                documents,
                customerProfile.CIFNumber,
                out ResponseCode,
                out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}