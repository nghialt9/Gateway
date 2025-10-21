using Plugins.NotificationGateway.Business;
using Plugins.NotificationGateway.Enums;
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
                case DopCardFlagEnum.SyncAccount:
                case DopCardFlagEnum.SyncAccountClose:
                    validationRules.Add(r => r.AccountNumber, "AccountNumber is required");
                    break;
                case DopCardFlagEnum.SyncApprove:
                    validationRules.Add(r => r.CifNumber, "CifNumber is required");
                    break;
                case DopCardFlagEnum.SyncAPPL:
                case DopCardFlagEnum.SyncErrorDE:
                    validationRules.Add(r => r.ApplicationGuid, "ApplicationGuid is required");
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