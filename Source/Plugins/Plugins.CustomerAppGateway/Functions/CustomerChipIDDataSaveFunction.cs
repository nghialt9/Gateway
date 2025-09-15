using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerChipIDDataSaveFunction : MasterFunction
    {
        protected new ChipIDData RequestContent;

        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            if (RequestContent == null)
            {
                return;
            }
            RequestContent.CreatedAt = FunctionBase.ConvertToLong(DateTime.Now.FormatDateTime());
            RequestContent.AccountID = customerProfile.UserID;
            bool result = ContactBusiness.SaveChipIDData(RequestID, RequestContent);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}