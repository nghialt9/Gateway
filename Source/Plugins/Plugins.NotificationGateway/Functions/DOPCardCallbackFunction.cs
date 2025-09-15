using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Models.DOPCard;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.NotificationGateway.Functions
{
    public class DOPCardCallbackFunction : MasterFunction
    {
        protected new DOPCardCallbackRequest RequestContent;

        public override void Execute()
        {
            Dictionary<Func<DOPCardCallbackRequest, string>, string> validationRules = new Dictionary<Func<DOPCardCallbackRequest, string>, string>
        {
            { r => r.SyncFlag.ToString(), "SyncFlag is required" }
        };

            switch (RequestContent.SyncFlag)
            {
                case 0:
                    validationRules.Add(r => r.AccountNumber, "AccountNumber is required when SyncFlag is 0");
                    break;
                case 1:
                    validationRules.Add(r => r.CifNumber, "CifNumber is required when SyncFlag is 1");
                    break;
                case 2:
                    validationRules.Add(r => r.ApplicationGuid, "ApplicationGuid is required when SyncFlag is 2");
                    break;
            }

            Validator<DOPCardCallbackRequest> validator = new Validator<DOPCardCallbackRequest>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            DOPCardCallbackResponse result = NotificationBusiness.DOPCardCallback(RequestContent);
            Description = result.Message;
            Content = result.Data;
            ResponseCode = result.Code.ToString();
        }
    }
}