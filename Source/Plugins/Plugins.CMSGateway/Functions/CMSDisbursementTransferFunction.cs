using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Models.Disbursement;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSDisbursementTransferFunction : MasterFunction
    {
        protected new DisbursementTransferRequest RequestContent;
        public override void Execute()
        {
            bool result = DebtConversionBusiness.DoDisbursementTransfer(RequestID, RequestContent, out DisbursementResponse responseData);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
                Content = responseData;
            }
        }
    }
}