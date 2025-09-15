using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class Mobile2IDQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            string userName = GetFieldValue(PluginFieldEnum.FullName);

            if (string.IsNullOrWhiteSpace(applicationNumber) ||
                FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                return;
            }

            KalapaBusiness.Mobile2ID(
                RequestID, 
                applicationNumber,
                phoneNumber,
                userName,
                out KalapaMobile2IDData idInfo,
                out _,
                out _);

            Content = idInfo;
            ResponseCode = ResponseEnum.Success;
        }
    }
}