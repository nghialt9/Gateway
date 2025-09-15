using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerSMSHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string fromDateReq = GetFieldValue(PluginFieldEnum.FromDate);
            string toDateReq = GetFieldValue(PluginFieldEnum.ToDate);
            if (FunctionBase.IsNullOrWhiteSpace(fromDateReq) || FunctionBase.IsNullOrWhiteSpace(toDateReq))
            {
                Description = "FromDate or ToDate invalid";
                return;
            }
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                Description = "Customer profile not found";
                return;
            }
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(customerProfile.UserName);
            if (userAccount == null)
            {
                Description = "Get User Account not found";
                return;
            }
            DateTime fromDate, toDate;
            try
            {
                fromDate = DateTime.ParseExact(fromDateReq, "yyyyMMdd", CultureInfo.CurrentCulture);
                toDate = DateTime.ParseExact(toDateReq, "yyyyMMdd", CultureInfo.CurrentCulture).AddDays(1);
            }
            catch (Exception ex)
            {
                Description = "Datetime invalid format yyyyMMddHHmmss";
                return;
            }
            
            List<ProfileHistoryData> result = ProfileBusiness.GetProfileSMSHistoryDatas(
                userAccount.ProfileID, "UpdateStatusSMS", fromDate, toDate);
            if (result != null && result.Count > 0)
            {
                Content = result;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                Description = "Hiện tại bạn không có lịch sử.";
                return;
            }
        }
    }
}