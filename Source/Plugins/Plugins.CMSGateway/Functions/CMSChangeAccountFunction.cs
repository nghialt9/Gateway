using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.Operation;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Functions
{
    public class CMSChangeAccountFunction : MasterFunction
    {
        protected new OperationRequest RequestContent;
        public override void Execute()
        {
            bool result = DebtConversionBusiness.OperationRequest(RequestID, RequestContent, out string operId);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = new Dictionary<string, object>
                {
                    { "operId", operId }
                };
            }
        }
    }
}