using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ECOMOnRequestFunction : MasterFunction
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

            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.FromDate = DateTime.Now.ToString("yyyyMMdd");
            eCOMData.ToDate = DateTime.Now.ToString("yyyyMMdd");
            eCOMData.Maker = customerProfile.FullName;

            if (!CMSECOMBusiness.CheckECOMMaxRequest(
                RequestID,
                eCOMData,
                out ResponseCode,
                out Description))
            {
                if (OTPBusiness.SendOTP(
                    RequestID,
                    Request.RawRequestID,
                    customerProfile.PhoneNumber,
                    OTPActionEnum.ECOMUpdate,
                    out string tokenCode,
                    out int otpTimeOut,
                    out ResponseCode,
                    out Description))
                {
                    Dictionary<string, object> content = new Dictionary<string, object>();
                    content.Add(PluginFieldEnum.OTPTimeOut, otpTimeOut);
                    content.Add(PluginFieldEnum.TokenCode, tokenCode);

                    Content = content;
                    ResponseCode = ResponseEnum.Success;
                }
            }
        }
    }
}