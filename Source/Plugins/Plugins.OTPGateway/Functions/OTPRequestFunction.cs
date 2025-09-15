using System.Collections.Generic;

using Plugins.OTPGateway.Business;
using Plugins.OTPGateway.Enums;
using Plugins.OTPGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.OTPGateway.Functions
{
    public class OTPRequestFunction : MasterFunction
    {
        public override void Execute()
        {
            string customerInfo = GetFieldValue(PluginFieldEnum.AccountNumber);
            string actionCode = FunctionBase.GetCoalesceString(
                GetFieldValue(PluginFieldEnum.ActionCode), 
                OTPActionEnum.Authenticate);
            string content = GetFieldValue(PluginFieldEnum.Content);

            if (FunctionBase.IsNullOrWhiteSpace(customerInfo))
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
            OTPRequestData otpRequest = new OTPRequestData();
            otpRequest.RequestID = RequestID;
            otpRequest.ActionCode = actionCode;

            if (isCustomerExist)
            {
                otpRequest.CIFNo = customer.CIFNumber.ToString();
                otpRequest.SourceAccount = customer.AccountNumber;
                otpRequest.PhoneNumber = customer.PhoneNumber;
            }
            else if (OTPBusiness.IsNewCustomer(actionCode, customerInfo))
            {
                otpRequest.CIFNo = customerInfo;
                otpRequest.SourceAccount = customerInfo;
                otpRequest.PhoneNumber = customerInfo;
            }
            else
            {
                // Not Allow
                return;
            }

            bool result = OTPBusiness.GenerateOTP(otpRequest, content, out string tokenCode, out ResponseCode, out Description);
            if (result)
            {
                Dictionary<string, object> responseContent = new Dictionary<string, object>();
                responseContent.Add(PluginFieldEnum.TokenCode, tokenCode);
                responseContent.Add(PluginFieldEnum.OTPTimeOut, OTPBusiness.GetOTPTimeout());
                responseContent.Add(PluginFieldEnum.PhoneNumber, FunctionBase.MaskPhoneNumber(otpRequest.PhoneNumber));

                Content = responseContent;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}