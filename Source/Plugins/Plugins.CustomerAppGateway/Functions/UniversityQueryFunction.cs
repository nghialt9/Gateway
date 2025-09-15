using Plugins.CustomerAppGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class UniversityQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            GeneralBusiness.ClearCityDatas();
            Content = GeneralBusiness.GetUniversities();
            ResponseCode = ResponseEnum.Success;
        }
    }
}