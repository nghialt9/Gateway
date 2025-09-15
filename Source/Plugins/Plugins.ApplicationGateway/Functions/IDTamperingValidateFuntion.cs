using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class IDTamperingValidateFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            string identityNumber = GetFieldValue(PluginFieldEnum.IdentityNumber);
            string identityFrontImage = GetFieldValue(PluginFieldEnum.IdentityFrontImage);
            string identityBackImage = GetFieldValue(PluginFieldEnum.IdentityBackImage);
            string selfieImage = GetFieldValue(PluginFieldEnum.SelfieImage);
            string userName = GetFieldValue(PluginFieldEnum.FullName);

            if (string.IsNullOrWhiteSpace(applicationNumber) || string.IsNullOrWhiteSpace(identityFrontImage) ||
                string.IsNullOrWhiteSpace(identityBackImage) || string.IsNullOrWhiteSpace(selfieImage) ||
                    FunctionBase.IsInvalidIdentityNumber(identityNumber))
            {
                return;
            }

            KalapaBusiness.IDTampering(
                RequestID,
                applicationNumber,
                identityNumber,
                identityFrontImage,
                identityBackImage,
                selfieImage,
                userName,
                out KalapaIDTamperingData idTamperingInfo,
                out _);

            Content = idTamperingInfo;
            ResponseCode = ResponseEnum.Success;    
        }
    }
}