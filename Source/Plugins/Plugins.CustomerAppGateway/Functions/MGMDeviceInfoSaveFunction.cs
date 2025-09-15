using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMDeviceInfoSaveFunction : MasterFunction
    {
        protected new MGMDeviceInfoData RequestContent;

        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                FunctionBase.IsAllNullOrWhiteSpace(RequestContent?.DeviceID) ||
                FunctionBase.IsAllNullOrWhiteSpace(RequestContent.SaleEmail))
            {
                return;
            }

            RequestContent.UserIDCreate = customerProfile.UserID;
            RequestContent.DateTimeCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.DateTime));

            bool result = MGMBusiness.SaveDeviceInfo(RequestContent);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}