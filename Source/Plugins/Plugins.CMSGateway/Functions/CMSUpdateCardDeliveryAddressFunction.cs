using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.RequestModels;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System.ServiceModel.Channels;
using System;

namespace Plugins.CMSGateway.Functions
{
    public class CMSUpdateCardDeliveryAddressFunction : MasterFunction
    {
        //TODO: UpdateDeliveryAddress,
        protected new CmsIssuePlasticCardRequest RequestContent;

        public override void Execute()
        {
            Dictionary<Func<CmsIssuePlasticCardRequest, string>, string> validationRules = new Dictionary<Func<CmsIssuePlasticCardRequest, string>, string>
        {
            { r => r.AccountNumber, "AccountNumber is required" },
            { r => r.CustomerNumber, "CustomerNumber is required" },
            { r => r.Address.WardCode, "WardCode is required" },
            { r => r.Address.DistrictCode, "DistrictCode is required" },
            { r => r.Address.CityCode, "CityCode is required" },
            { r => r.Address.House, "House is required" }
        };

            Validator<CmsIssuePlasticCardRequest> validator = new Validator<CmsIssuePlasticCardRequest>(RequestContent, validationRules);
            ValidationResult validationResult = validator.Validate();

            if (!validationResult.IsValid)
            {
                Description = validationResult.ErrorMessage;
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            bool result = CardBusiness.ProcessDeliveryAddress(RequestID, RequestContent);
            ResponseCode = result ? ResponseEnum.Success : ResponseEnum.Error;
            Description = result ? "Success" : "Fail";
        }
    }
}