using System;
using Plugins.PaymentGateway.Business;
using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Providers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.PaymentGateway.Functions
{
    public class PaymentHistoryFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PaymentEnum.AccountNumber);
            string dateFrom = GetFieldValue(PaymentEnum.DateFrom);
            string dateTo = GetFieldValue(PaymentEnum.DateTo);
            bool isCheckFunc = FunctionBase.ConvertToBool(GetFieldValue(PaymentEnum.IsCheckFunc));

            if (isCheckFunc)
            {
                try
                {
                    LogController.LogInfo(ODSContext.QueryBalance(accountNumber));
                }
                catch (Exception ex)
                {
                    LogController.LogError(ex);
                }
            }
            
            Content = PaymentBusiness.HistoryPayment(accountNumber, dateFrom, dateTo, out ResponseCode, out Description);
        }
    }
}
