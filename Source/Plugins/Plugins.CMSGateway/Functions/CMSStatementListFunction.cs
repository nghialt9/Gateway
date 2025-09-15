using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSStatementListFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);

            ResponseCode = ResponseEnum.Success;
            Content = StatementBusiness.GetTopInvoices(cifNumber);
        }
    }
}