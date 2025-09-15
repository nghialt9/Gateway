using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationRPARequestFunction : MasterFunction
    {
        protected new ApplicationRPAData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }
            RequestContent.RPATransactionID = RequestID;

            RPABusiness.CreateApplicationRPA(
                RequestContent, out ResponseCode,
                out ESBTokenResponseData responseToken,
                //out RPACreateJobResponseData responseJob,
                out Description); 
        }
    }
}