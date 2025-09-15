using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models.DebtConversion;
using Plugins.PaymentGateway.Services;
using ServiceGateway.Core.Functions;
using ServiceGateway.Core.Global;
using ServiceGateway.Model.Enum;
using System.Linq;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentDebtConversionFunction : MasterFunction
    {
        protected new DebtConversionRequest RequestContent;
        public override void Execute()
        {
            DebtConversionConfig config = CacheBase.Receive<DebtConversionConfig>(CacheKeyNameEnum.DebtConversionConfig);
            if (config == null || config.IsDisabled)
            {
                ResponseCode = ResponseEnum.Locked;
                return;
            }

            DebtConversionService.Config = config;

            if (RequestContent.Ids == null || !RequestContent.Ids.Any())
            {
                Description = "Vui lòng nhập đủ thông tin";
                return;
            }

            bool result = DebtConversionBusiness.ConvertPrincipalDebt(RequestID, RequestContent, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
