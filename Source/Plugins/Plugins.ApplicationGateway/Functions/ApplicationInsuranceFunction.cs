using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    /// <summary>
    /// Receive data from OPES
    /// </summary>
    public class ApplicationInsuranceFunction : MasterFunction
    {
        protected new InsuranceContractData RequestContent;

        public override void Execute()
        {
            if (FunctionBase.IsInvalidIdentityNumber(RequestContent.IdentityNumber)
            || FunctionBase.IsLink(RequestContent.PdfPathUpload) == false)
            {
                Description = "Vui lòng nhập IdentityNumber và PdfPathUpload đúng định dạng";
                return;
            }

            RequestContent.Mode = UpdateModeEnum.UpdateSync;
            bool result = InsuranceBusiness.SaveInsuranceContract(RequestContent, out Description);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
            else if (FunctionBase.IsNullOrWhiteSpace(Description))
            {
                ResponseCode = ResponseEnum.Error;
            }
        }
    }
}