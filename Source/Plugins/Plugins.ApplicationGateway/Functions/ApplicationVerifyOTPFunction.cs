
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models.Otp;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationEmailVerifyOTPFunction : MasterFunction
    {
        protected new OtpVerifyRequest RequestContent;

        public override void Execute()
        {
            OTPBusiness business = new OTPBusiness();
            RequestContent.RawRequestID = Request.RawRequestID;
            Dictionary<Func<OtpVerifyRequest, string>, string> validationRules = new Dictionary<Func<OtpVerifyRequest, string>, string>
        {
            { r => r.IdCard, "Identity number is required" },
            { r => r.PhoneNumber, "Phone number is required" },
            { r => r.Email, "Email is required" },
             { r => r.HashOTPNumber, "OtpCode is required" }
        };
            Validator<OtpVerifyRequest> validator = new Validator<OtpVerifyRequest>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = business.VerifyOtp(RequestContent, out string message);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = message;
            }
        }
    }
}
