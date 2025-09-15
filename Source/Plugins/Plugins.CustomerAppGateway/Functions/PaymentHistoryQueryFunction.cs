using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;

namespace Plugins.CustomerAppGateway.Functions
{
    public class PaymentHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string accountNumber = GetFieldValue(PluginFieldEnum.AccountNumber);
            string dateFrom = GetFieldValue(PluginFieldEnum.DateFrom);
            string dateTo = GetFieldValue(PluginFieldEnum.DateTo);

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null ||
                customerProfile.AccountNumber != accountNumber ||
                FunctionBase.IsNullOrWhiteSpace(dateTo, dateFrom))
            {
                return;
            }

            if (FunctionBase.GetDate(dateFrom, out DateTime dateF) == false || FunctionBase.GetDate(dateTo, out DateTime dateT) == false)
            {
                Description = "Kiểu ngày không hợp lệ";

                return;
            }

            int months = (dateT.Year - dateF.Year) * 12 + dateT.Month - dateF.Month + 1;

            if ((dateT.Year == DateTime.Now.Year && dateT.Month > DateTime.Now.Month)
                || dateT.Year > DateTime.Now.Year
                || months > 6 || months < 1)
            {
                Description = "Số tháng bắt đầu và kết thúc lớn hơn 6 hoặc âm hoặc lớn hơn tháng hiện tại";

                return;
            }

            Content = PaymentBusiness.HistoryPayment(Request.Data, out ResponseCode, out Description);
        }
    }
}