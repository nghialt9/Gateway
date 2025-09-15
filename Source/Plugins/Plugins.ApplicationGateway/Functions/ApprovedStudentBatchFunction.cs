using System.Collections.Generic;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class ApprovedStudentBatchFunction : MasterFunction
    {
        public override void Execute()
        {
            int importID = FunctionBase.ConvertToInteger(GetFieldValue(PluginFieldEnum.ImportID));

            bool result = ApplicationBusiness.ApproveStudentBatch(importID);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}