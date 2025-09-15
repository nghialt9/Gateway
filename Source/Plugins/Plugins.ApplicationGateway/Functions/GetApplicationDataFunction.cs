using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class GetApplicationDataFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            int source = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.Source), 3);
            bool isInvalidPhoneNumber = FunctionBase.IsInvalidPhoneNumber(phoneNumber);

            if (isInvalidPhoneNumber)
            {
                ResponseCode = ResponseEnum.BadRequest;
                Description = DescriptionEnum.PhoneValidate;
                return;
            }

            CustomerApplicationResponse response = CustomerAppBusiness.GetCustomerApplication(RequestID, phoneNumber, source);
            if(response == null)
            {
                ResponseCode = ResponseEnum.NotFound;
                return;
            }
            ResponseCode = ResponseEnum.Success;
            Content = response;
            return;
        }
    }
}
