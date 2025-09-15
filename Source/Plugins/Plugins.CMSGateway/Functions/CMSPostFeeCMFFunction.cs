using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;


namespace Plugins.CMSGateway.Functions
{
    public class CMSPostFeeCMFFunction : MasterFunction
    {
        public override void Execute()
        {
            bool IsBatchFile = FunctionBase.ConvertToBool(GetFieldValue(RequestFieldEnum.IsBatchFile));
            int totalRecords = FunctionBase.ConvertToInteger(GetFieldValue(RequestFieldEnum.TotalRecords));
            double percent = double.Parse(GetFieldValue(RequestFieldEnum.Percent));

            bool result = StatementBusiness.PostFeeCMF(IsBatchFile, totalRecords, percent);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
