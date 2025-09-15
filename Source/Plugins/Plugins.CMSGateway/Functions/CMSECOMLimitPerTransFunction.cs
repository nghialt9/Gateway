using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Functions
{
    public class CMSECOMLimitPerTransFunction : MasterFunction
    {
        protected new ECOMLimitParam RequestContent;

        public override void Execute()
        {
            Dictionary<Func<ECOMLimitParam, string>, string> validationRules = new Dictionary<Func<ECOMLimitParam, string>, string>
        {
            { r => r.AccountNumber, "AccountNumber is required" },
            { r => r.CustomerNumber, "CustomerNumber is required" },
            { r => r.LimitSumValue, "LimitSumValue is required" },
            { r => r.StartDate, "StartDate is required" },
        };
            RequestContent.StartDate = FunctionBase.ReformatDateString(RequestContent.StartDate, "yyyyMMdd");

            Validator<ECOMLimitParam> validator = new Validator<ECOMLimitParam>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = ECOMBusiness.ECOMLimitPerTrans(RequestID, RequestContent);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
            Description = result ? "Success" : "Fail";
        }
    }
}