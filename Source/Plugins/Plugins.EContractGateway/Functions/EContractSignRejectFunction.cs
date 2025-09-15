using System.Collections.Generic;

using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractSignRejectFunction : MasterFunction
    {
        protected new EContractSignRejectRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                RequestContent.Location == null ||
                RequestContent.DeviceInfo == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.DeviceInfo.DeviceId,
                    RequestContent.CIFNumber,
                    RequestContent.Reason))
            {
                return;
            }

            RequestContent.RequestID = RequestID;

            bool result = EContractBusiness.RejectSignEContract(
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Dictionary<string, object> content = new Dictionary<string, object>();
                content.Add("IsSuccess", true);

                Content = content;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}