using System;
using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models;
using Plugins.PaymentGateway.Models.Disbursement;
using Plugins.PaymentGateway.Providers;
using Plugins.PaymentGateway.SOAPPaymentService;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Global;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Services
{
    public class PaymentService : SoapService
    {
        public static string ServiceURL = PluginSetting.Get(PluginSettingEnum.PaymentServiceURL);
            
        public PaymentService(string requestID) : base(requestID)
        {
            
        }
       
        public bool Payment(TransactionRequestData transaction, out string responseCode, out string description)
        {
            responseCode = ResponseEnum.BadRequest;
            description = string.Empty;

            string code = PartnerBusiness.GetPartnerKey(transaction.PaymentType, transaction.TerminalCode);
            if (PartnerBusiness.GetPartner(code, out PartnerData partner) == false)
            {
                return false;
            }

            CMSPaymentData cmsPaymentData = CacheBase.Receive<CMSPaymentData>(partner.Username);
            bool isPilot = cmsPaymentData != null
                           && (cmsPaymentData.PilotAccount.Contains(transaction.AccountNumber) || FunctionBase.IsNullOrWhiteSpace(cmsPaymentData.PilotAccount));

            int hour = DateTime.Now.Hour;

            if (cmsPaymentData != null && cmsPaymentData.IsDisable == false && isPilot && hour >= cmsPaymentData.HourStart  && hour < cmsPaymentData.HourEnd )
            {
                bool result = PaymentCMS(transaction, out responseCode, out description, cmsPaymentData);
                CMSBusiness.SyncBoToFe(RequestID, transaction.TransactionMessage, out responseCode, out description);
                return result;
            }

            return PaymentWebService(transaction, out responseCode, out description, partner);
        }

        private bool PaymentWebService(TransactionRequestData transaction, out string responseCode, out string description,
            PartnerData partner)
        {
            PaymentServiceSoapChannel client = CreateChannel<PaymentServiceSoapChannel>(ServiceURL);
            string datetimeRequest = DateTime.Now.ToString("dd/MM/yyyy hhmmss");

            PmntReq content = new PmntReq();
            content.ClientId = partner.Username;
            content.Checksum = CreateCheckSum(partner.Password, datetimeRequest).ToUpper();
            content.TimeRequest = datetimeRequest;
            content.AccCardNo = transaction.AccountNumber;
            content.Amount = transaction.TransactionAmount.ToString("#");
            content.CustName = string.Empty;
            content.TxnNo = transaction.IsDop ? transaction.BankTransactionNo : transaction.TransactionReference;
            content.Ccy = "VND";

            PaymentRequest request = new PaymentRequest();
            request.Body = new PaymentRequestBody();
            request.Body.pmntReq = content;

            // Log Request
            string xml = FunctionBase.SerializeToXML(content);
            LogTrace("Send to Payment Gateway", xml);

            responseCode = string.Empty;
            description = string.Empty;
            PaymentResponse response = client.Payment(request);
            if (response?.Body == null)
            {
                return false;
            }

            // Log Response
            xml = FunctionBase.SerializeToXML(response);
            LogTrace("Receive response from Payment Gateway", xml);

            responseCode = response.Body.PaymentResult.RespCode;
            description = response.Body.PaymentResult.RespDesc;
            return responseCode == "00";
        }

        private bool PaymentCMS(TransactionRequestData transaction, out string responseCode, out string description,
            CMSPaymentData cmsPaymentData)
        {
            PaymentData paymentData = ESBContext.QueryBalance(transaction.AccountNumber);
            long overpaidAmount = 0, amount = (long)transaction.TransactionTotalAmount;
            string payAccountNumber = transaction.AccountNumber;

            //Repayment 
            if (paymentData != null && string.IsNullOrWhiteSpace(paymentData.AccountFasmoNumber) == false)
            {
                payAccountNumber = paymentData.AccountFasmoNumber;
                overpaidAmount = (long)(transaction.TransactionTotalAmount - paymentData.FasmoTotalAmountDue);
                amount = overpaidAmount > 0 ? (long)paymentData.FasmoTotalAmountDue : (long)transaction.TransactionTotalAmount;
            }

            Recall:
            OperationRequest paymentRequest = new OperationRequest
            {
                AccountNumber = payAccountNumber,
                Amount = amount,
                Type = OperationTypeEnum.REPAYMENT,
                OriginatorRefnum = transaction.IsDop ? transaction.BankTransactionNo : transaction.TransactionReference,
                MerchantName = cmsPaymentData.MerchantName,
                MerchantId = cmsPaymentData.MerchantId,
                TerminalId = cmsPaymentData.TerminalId,
                OperType = "OPTP0028"
            };

            bool result = CMSBusiness.Payment(RequestID, paymentRequest, out responseCode, out description);

            if (result && overpaidAmount > 0)
            {
                payAccountNumber = transaction.AccountNumber;
                amount = overpaidAmount;
                overpaidAmount = 0;
                goto Recall;
            }

            return result;
        }

        private string CreateCheckSum(string password, string timeRequest)
        {
            return CryptographyBase.Hash($"{timeRequest}{password}");
        }
    }
}
