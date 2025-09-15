using System.Collections.Generic;
using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSVerifyDigitalProductIdFunction : MasterFunction
    {
        public override void Execute()
        {
            string productIds = GetFieldValue(RequestFieldEnum.ProductIds);

            bool result = InstalmentBusiness.VerifyDigitalCardProductId(
                RequestID,
                productIds,
                out List<DigitalProductId> responseData,
                out string responseMessage);

            if (result)
            {
                Content = responseData;
                ResponseCode = ResponseEnum.Success;
                return;
            }

            if (!FunctionBase.IsAllNullOrWhiteSpace(responseMessage))
            {
                Description = responseMessage;
            }

            ResponseCode = ResponseEnum.NotFound;
        }
    }
}
