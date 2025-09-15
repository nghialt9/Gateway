using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPostFeeSMSFunction : MasterFunction
    {
        public override void Execute()
        {
            bool IsBatchFile = FunctionBase.ConvertToBool(GetFieldValue(RequestFieldEnum.IsBatchFile));
            int totalRecords = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.TotalRecords));
            bool result = StatementBusiness.PostFeeSMS(IsBatchFile, totalRecords);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}