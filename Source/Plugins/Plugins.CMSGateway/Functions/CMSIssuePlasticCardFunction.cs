using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSIssuePlasticCardFunction : MasterFunction
    {
        protected new CmsIssuePlasticCardRequest RequestContent;
        public override void Execute()
        {
            bool rs = PhysicsCardBusiness.CMSIssuePlasticCard(RequestID, RequestContent, out string responseMessage);

            ResponseCode = rs ? ResponseEnum.Success : ResponseEnum.Error;
            Description = responseMessage;
        }
    }
}