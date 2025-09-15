using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    class ApplicationMGMF0IntroduceUserFunction : MasterFunction
    {
        protected new MGMF0IntroducedUserData RequestContent;
        public override void Execute()
        {
            bool result = MGM2Business.MemberIntroduce(
                RequestID,
                RequestContent,
                out ResponseCode,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
