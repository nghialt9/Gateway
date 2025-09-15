using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationCreateFunction : MasterFunction
    {
        protected new ApplicationRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = ApplicationBusiness.CreateApplication(
                RequestContent, 
                out Description);

            if (result)
            {
                Dictionary<string, string> content = new Dictionary<string, string>();
                content.Add(nameof(ApplicationData.ApplicationGUID), RequestContent.ApplicationGUID);
                content.Add(nameof(ApplicationData.ApplicationNumber), RequestContent.ApplicationNumber);

                Content = content;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}