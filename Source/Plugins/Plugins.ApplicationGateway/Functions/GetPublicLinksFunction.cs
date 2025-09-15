using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public class GetPublicLinksFunction : MasterFunction
    {
        protected GetPublicLinksRequest RequestContent;
        public override void Execute()
        {
            bool rs = ApplicationBusiness.GetPublicLinks(RequestContent);

            if (rs)
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Success;
                return;
            }

            ResponseCode = ResponseEnum.Error;
        }
    }
}
