using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CheckEmailExistFunction : MasterFunction
    {
        public override void Execute()
        {
            string pEmail = GetFieldValue(PluginFieldEnum.Email);

            bool rs = ApplicationBusiness.CheckEmailToCreateLoanApplication(RequestID, pEmail, out bool responseData, out string responseMessage);
            if(rs)
            {
                Content = new {
                    IsVerify = responseData
                };
                ResponseCode = ResponseEnum.Success;
                return;
            }

            Description = responseMessage;
            ResponseCode = ResponseEnum.Error;
        }
    }
}