using System.Collections.Generic;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerTicketSaveFunction : MasterFunction
    {
        protected new TicketRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                RequestContent.Documents.Count == 0)
            {
                LogController.LogTrace(RequestID, "Missing Required Documents");
                return;
            }

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.CIFNumber != RequestContent.CIFNumber)
            {
                LogController.LogTrace(RequestID, "customerProfile is null");
                return;
            }

            string deviceID = RequestContent.DeviceID;

            List<DocumentData> documents = new List<DocumentData>();
            foreach (DocumentData document in RequestContent.Documents)
            {
                bool isEmpty = string.IsNullOrWhiteSpace(document.DocumentContent);
                bool isRequire = document.DocumentType == CRMDocumentTypeEnum.Customer ||
                    document.DocumentType == CRMDocumentTypeEnum.Contract && document.SortOrder < 3;

                if (isRequire && isEmpty)
                {
                    LogController.LogTrace(RequestID, "Missing Required Documents");
                    return;
                }

                if (isEmpty == false)
                {
                    documents.Add(document);
                }
            }

            bool result = UserAccountBusiness
                .CreateOrUpdateTicket(
                    RequestID,
                    deviceID,
                    RequestContent.Latitude,
                    RequestContent.Longitude,
                    RequestContent.IsMockLocation,
                    RequestContent.IsJailBroken,
                    customerProfile,
                    documents,
                    RequestContent.IsLivenessCheck,
                    RequestContent.LivenessCheckRequestID,
                    RequestContent.LivenessCheckType,
                    RequestContent.CurrentAddress,
                    out TicketData ticket,
                    out Description);

            if (result)
            {
                Content = ticket;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}