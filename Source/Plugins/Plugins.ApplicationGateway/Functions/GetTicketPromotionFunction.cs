using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Functions
{
    public class GetTicketPromotionFunction : MasterFunction
    {
        protected new TicketPromotionRequest RequestContent;

        public override void Execute()
        {
            if (string.IsNullOrEmpty(RequestContent.AccountNumber))
            {
                Description = "Vui lòng nhập thông tin số tài khoản thẻ";
                return;
            }
            if (string.IsNullOrEmpty(RequestContent.CampaignName))
            {
                Description = "Vui lòng nhập thông tin tên chương trình";
                return;
            }
            TicketPromotionResponse response = new TicketPromotionResponse();
            bool result = PromotionBusiness.GetTicketPromotion(RequestContent.AccountNumber, RequestContent.CampaignName, out response);
            if (result)
            {
                if (response != null)
                {
                    Content = response;
                    ResponseCode = ResponseEnum.Success;
                }
                else
                {
                    ResponseCode = ResponseEnum.NotFound;
                }
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
            }
        }
    }
}
