using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Models.OpesData;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    /// <summary>
    /// Receive data from VAPP and Call to OPES to Create an insurance claim record 
    /// </summary>
    public class ApplicationInsuranceInitialFunction : MasterFunction
    {
        protected new OpesRequestData RequestContent;

        public override void Execute()
        {
            if (FunctionBase.IsInvalidIdentityNumber(RequestContent.CustID)
            || FunctionBase.IsNullOrWhiteSpace(RequestContent.CustName, RequestContent.CustAddress,
                RequestContent.CustPhone, RequestContent.CustDob))
            {
                Description = "Vui lòng nhập IdentityNumber, tên, địa chỉ, di động và ngày sinh";
                return;
            }

            bool result = InsuranceBusiness.Initial(RequestID, RequestContent, out OpesResponseData opesResponseData, out Description);
            if (result)
            {
                Content = opesResponseData;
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