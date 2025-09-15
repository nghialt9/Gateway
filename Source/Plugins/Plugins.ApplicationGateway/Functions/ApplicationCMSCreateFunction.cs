using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApplicationCMSCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string applicationNumber = GetFieldValue(PluginFieldEnum.ApplicationNumber);
            int source = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.Source));
            int prevSource = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PreviousSource));
            if (FunctionBase.IsNullOrWhiteSpace(applicationNumber))
            {
                Description = "Vui lòng nhập ApplicationNumber";
                return;
            }

            bool result = ApplicationBusiness.CMSCreate(RequestID, applicationNumber, source, prevSource);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}