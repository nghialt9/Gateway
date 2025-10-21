using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.ApplicationGateway.Functions
{
    /// <summary>
    /// Payment Gateway for App/Web
    /// </summary>
    public class ApplicationPaymentRequestFunction : MasterFunction
    {
        protected new PaymentRequestData RequestContent;

        public override void Execute()
        {
            if (FunctionBase.IsAllNullOrWhiteSpace(RequestContent.AccountNumber, RequestContent.IPAddress,
                RequestContent.ReturnUrl, RequestContent.TerminalCode)
                || FunctionBase.IsInArray((int)RequestContent.PaymentType,
                    (int)PaymentType.VNPAY,
                    (int)PaymentType.MOMO,
                    (int)PaymentType.EPAY,
                    (int)PaymentType.ZLPAYQR,
                    (int)PaymentType.ZLPAYWALLET) == false
                || RequestContent.Amount <= 0)
            {
                Description = RequestContent.Language.ToLower() == "vi" ? "Vui lòng nhập đầy đủ các trường bắt buộc" : "";
                return;
            }

            PaymentGatewayBusiness.Payment(RequestID, RequestContent, out PaymentResponseData responseData);
            Content = responseData;
            ResponseCode = responseData.ResponseCode;
            Description = responseData.Message;
        }
    }
}