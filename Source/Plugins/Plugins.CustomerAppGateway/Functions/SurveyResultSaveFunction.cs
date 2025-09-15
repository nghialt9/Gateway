using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class SurveyResultSaveFunction : MasterFunction
    {
        public override void Execute()
        {
            string code = GetFieldValue(PluginFieldEnum.Code);
            int color = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.Color), 100);

            SurveyBusiness.SaveResult(code, color, out _);
            ResponseCode = ResponseEnum.Success;
        }
    }
}
