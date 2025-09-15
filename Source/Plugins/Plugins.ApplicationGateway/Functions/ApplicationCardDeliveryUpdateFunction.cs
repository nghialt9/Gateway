using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationCardDeliveryUpdateFunction : MasterFunction
    {
        protected new CardDeliveryRequest RequestContent;

        public override void Execute()
        {
            Dictionary<Func<CardDeliveryRequest, string>, string> validationRules = new Dictionary<Func<CardDeliveryRequest, string>, string>
        {
            { r => r.CustomerNumber, "CustomerNumber is required" },
            { r => r.Address?.CityCode, "CityCode is required" },
            { r => r.Address?.WardCode, "WardCode is required" },
            { r => r.Address?.DistrictCode, "DistrictCode is required" },
            { r => r.Address?.House, "Address house is required" }
        };

            Validator<CardDeliveryRequest> validator = new Validator<CardDeliveryRequest>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = CardDeliveryBusiness.UpdateCardDeliveryAddress(RequestID, RequestContent, out string message);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.BadRequest;
            Description = result ? ResponseEnum.GetDescription(ResponseEnum.Success) : message;
        }
    }
}