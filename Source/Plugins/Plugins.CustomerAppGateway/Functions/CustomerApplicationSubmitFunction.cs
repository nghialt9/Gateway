using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerApplicationSubmitFunction : MasterFunction
    {
        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            string deviceID = GetFieldValue("DeviceID");


            bool result = ApplicationBusiness.Finish(RequestID, customerProfile.UserID,deviceID, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
            else if (!result && Description.Equals("Vui lòng sử dụng thiết bị cũ để nhập liệu thông tin"))
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Conflict;
            }

        }
    }
}