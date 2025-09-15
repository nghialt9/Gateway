using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.ReissueCard;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Functions
{
    public class CMSReissueCardFunction : MasterFunction
    {
        protected new ReissueCardRequest RequestContent;
        public override void Execute()
        {
            bool result = CardBusiness.ReissueCard(RequestID, RequestContent, out string reissueCardID);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = new Dictionary<string, object>
                {
                    { "ReissueCardID", reissueCardID }
                };
            }
        }
    }
}