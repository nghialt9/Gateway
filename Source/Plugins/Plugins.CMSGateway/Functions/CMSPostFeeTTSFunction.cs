using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSPostFeeTTSFunction : MasterFunction
    {
        public override void Execute()
        {
            int totalRecords = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.TotalRecords));
            bool result = StatementBusiness.PostFeeTTS(RequestID, totalRecords);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
