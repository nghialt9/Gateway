
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models.Otp;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System;
using System.Web.Util;
using Plugins.ApplicationGateway.Models.RequestModels;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationEmailSendOTPFunction : MasterFunction
    {
        protected new SendOtpRequest RequestContent;

        public override void Execute()
        {
            OTPBusiness business = new OTPBusiness();
            Dictionary<Func<SendOtpRequest, string>, string> validationRules = new Dictionary<Func<SendOtpRequest, string>, string>
        {
            { r => r.IdCard, "Identity number is required" },
            { r => r.PhoneNumber, "Phone number is required" },
            { r => r.Email, "Email is required" }
        };
            Validator<SendOtpRequest> validator = new Validator<SendOtpRequest>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            OtpResult result = business.SendOTP(RequestContent);

            if (result.Success)
            {
                ResponseCode = ResponseEnum.Success;
                Description = result.Message;
            }
            else
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = result.Message;
            }
        }
    }
}
