using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    [NotValidateSession]
    public class POSSearchFunction : MasterFunction
    {
        public override void Execute()
        {
            string street = GetFieldValue(PluginFieldEnum.Street);
            string city = GetFieldValue(PluginFieldEnum.City);
            string district = GetFieldValue(PluginFieldEnum.District);
            string branchName = GetFieldValue(PluginFieldEnum.BranchName);
            int branchType = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.BranchType));
            int pageIndex = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageIndex));
            int pageCount = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.PageCount), 100);

            POSSearchData posSearch = new POSSearchData();
            posSearch.BrandName = branchName;
            posSearch.BranchType = branchType;
            posSearch.Street = street;
            posSearch.City = city;
            posSearch.District = district;
            posSearch.PageIndex = pageIndex;
            posSearch.PageCount = pageCount;

            Content = POSBusiness.Search(posSearch);
            ResponseCode = ResponseEnum.Success;
        }
    }
}
