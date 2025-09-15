using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPromotionCreateFunction : MasterFunction
    {
        protected new PromotionRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null
                || string.IsNullOrEmpty(RequestContent.CIFNumber)
                || string.IsNullOrEmpty(RequestContent.AccountNumber)
                )
            {
                return;
            }

            bool result = CardBusiness.CreatePromotion(
                RequestID,
                RequestContent);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
