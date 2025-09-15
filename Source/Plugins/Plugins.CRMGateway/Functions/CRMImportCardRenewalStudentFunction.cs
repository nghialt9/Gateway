using System.Collections.Generic;
using System.Linq;
using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMImportCardRenewalStudentFunction : MasterFunction
    {
        protected new List<string> RequestContent;

        public override void Execute()
        {
            bool result = CRMBusiness.ImportCardRenewalStudent(
                Request.RequestID,
                RequestContent,
                out Description);

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
