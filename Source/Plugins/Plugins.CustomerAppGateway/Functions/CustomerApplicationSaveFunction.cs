using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerApplicationSaveFunction : MasterFunction
    {
        protected new ApplicationData RequestContent;
        private static readonly bool IsPauseRegisterLoan = PluginSetting.Get<bool>(PluginSettingEnum.IsPauseRegisterLoan);
        private static readonly string PauseRegisterLoanMessage = PluginSetting.Get(PluginSettingEnum.PauseRegisterLoanMessage);

        public override void Execute()
        {
            if (IsPauseRegisterLoan)
            {
                Description = PauseRegisterLoanMessage;
                return;
            }

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            if (RequestContent == null ||
                RequestContent.IsLock ||
                FunctionBase.IsNullOrWhiteSpace(
                    RequestContent.Personal.IdentityNumber,
                    RequestContent.Personal.PhoneNumber))
            {
                return;
            }

            if (RequestContent.CustomerStep > 1
                && RequestContent.CustomerCategory != CustomerCategoryEnum.Student
                && FunctionBase.IsNullOrWhiteSpace(RequestContent.BusinessCustomerType))
            {
                Description = "Vui lòng quay lại bước 2 chọn đối tượng khách hàng";
                return;
            }

            if (RequestContent.CustomerCategory == CustomerCategoryEnum.Staff)
            {
                RequestContent.BusinessCustomerType = BusinessCustomerTypeEnum.LiteCard;
            }

            RequestContent.RequestID = RequestID;
            RequestContent.CustomerID = customerProfile.UserID;
            bool result = ApplicationBusiness.Save(ref RequestContent, out Description);

            if (result)
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Success;
            }
            else if (Description.Equals("Vui lòng sử dụng thiết bị cũ để nhập liệu thông tin"))
            {
                Content = RequestContent;
                ResponseCode = ResponseEnum.Conflict;
            }
        }
    }
}