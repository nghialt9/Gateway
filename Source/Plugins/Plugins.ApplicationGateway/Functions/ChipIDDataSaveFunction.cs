using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;


namespace Plugins.ApplicationGateway.Functions
{
    public class ChipIDDataSaveFunction : MasterFunction
    {
        protected new ChipIDData RequestContent;
        public override void Execute()
        {
            RequestContent.AccountID = 0;
            RequestContent.CreatedAt = FunctionBase.ConvertToLong(DateTime.Now.FormatDateTime());

            bool isInvalidPhoneNumber = FunctionBase.IsInvalidPhoneNumber(RequestContent.PhoneNumber);

            if (isInvalidPhoneNumber == true)
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = DescriptionEnum.PhoneValidate;
                return;
            }

            ChipIDDataResponse result = new ChipIDDataResponse();
            result.IsVerifyChip = ContactBusiness.SaveChipIDData(RequestID, RequestContent);

            Content = result;
            ResponseCode = ResponseEnum.Success;

        }
    }
}
