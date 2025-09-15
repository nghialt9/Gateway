using Plugins.OTPGateway.Business;
using Plugins.OTPGateway.Enum;
using Plugins.OTPGateway.Enums;
using Plugins.OTPGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.OTPGateway.Functions
{
    public class OTPConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string actionCode = FunctionBase.GetCoalesceString(
                GetFieldValue(PluginFieldEnum.ActionCode),
                OTPActionEnum.Authenticate);
            string customerInfo = GetFieldValue(PluginFieldEnum.AccountNumber);
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);

            if (FunctionBase.IsNullOrWhiteSpace(
                customerInfo,
                tokenCode,
                otpNumber))
            {
                return;
            }

            bool isPhoneNumber = customerInfo.Length == 10;
            if (isPhoneNumber &&
                FunctionBase.IsInvalidPhoneNumber(customerInfo))
            {
                return;
            }

            bool isCustomerExist = CustomerBusiness.GetCustomer(RequestID, customerInfo, out CustomerData customer);
            OTPConfirmData otpData = new OTPConfirmData();
            otpData.RequestID = RequestID;
            otpData.RawRequestID = Request.RawRequestID;
            otpData.HashOTPNumber = otpNumber;
            otpData.ActionCode = actionCode;
            otpData.TokenCode = tokenCode;
            otpData.AuthenticationTypeCode = AuthenticationTypeEnum.ShortMessageService;

            if (isCustomerExist)
            {
                otpData.CIFNo = customer.CIFNumber.ToString();
                otpData.SourceAccount = customer.AccountNumber;
            }
            else if (OTPBusiness.IsNewCustomer(actionCode, customerInfo))
            {
                otpData.CIFNo = customerInfo;
                otpData.SourceAccount = customerInfo;
            }
            else
            {
                // Not Allow
                return;
            }

            bool result = OTPBusiness.ValidateOTP(otpData, out ResponseCode, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}