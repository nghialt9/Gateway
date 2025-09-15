using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Functions
{
    public class CMSInstalmentLoanListFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(RequestFieldEnum.AccountNumber);
            string cardId = GetFieldValue(RequestFieldEnum.CardId);
            string instalmentLoanStatus = GetFieldValue(RequestFieldEnum.InstalmentLoanStatus);
            string fromDate = GetFieldValue(RequestFieldEnum.FromDate);
            string toDate = GetFieldValue(RequestFieldEnum.ToDate);

            bool result = InstalmentBusiness.GetCMSInstalmentLoanList(
                RequestID,
                accountNumber,
                cardId,
                instalmentLoanStatus,
                fromDate,
                toDate,
                out InstalmentLoanListData responseData,
                out string responseMessage);

            if (result)
            {
                Content = responseData;
                ResponseCode = ResponseEnum.Success;
                return;
            }

            if (!FunctionBase.IsAllNullOrWhiteSpace(responseMessage))
            {
                Description = responseMessage;
            }

            ResponseCode = ResponseEnum.NotFound;
        }
    }
}
