using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSStatementQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string yearMonth = GetFieldValue(PluginFieldEnum.YearMonth);

            StatementData statement = StatementBusiness.GetStatement(cifNumber, yearMonth);
            if (statement != null)
            {
                ResponseCode = ResponseEnum.Success;
                Content = statement;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}