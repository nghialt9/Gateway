using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ECOMOnConfirmFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber)
            {
                return;
            }
            string tokenCode = GetFieldValue(PluginFieldEnum.TokenCode);
            string otpNumber = GetFieldValue(PluginFieldEnum.OTPNumber);

            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.IsOn = true;
            eCOMData.Maker = customerProfile.FullName;

            if (CMSECOMBusiness.ConfirmOTPAndECOMOn(
                RequestID,
                Request.RawRequestID,
                eCOMData,
                customerProfile.PhoneNumber,
                tokenCode,
                otpNumber,
                out ResponseCode,
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}