using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Functions
{
    public class EContractDeviceUpdateFunction : MasterFunction
    {
        protected new DeviceUpdateData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null ||
                RequestContent.Location == null ||
                RequestContent.DeviceInfo == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.CIFNumber, 
                    RequestContent.DeviceInfo.DeviceId))
            {
                return;
            }

            RequestContent.RequestID = RequestID;

            bool result = EContractBusiness.UpdateDevice(
                RequestContent,
                out EContractResultData responseContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}