using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Plugins.CRMGateway.Functions
{
    public class CRMSMSHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string cifNumber = GetFieldValue(PluginFieldEnum.CIFNumber);
            string fromDateParse = GetFieldValue(PluginFieldEnum.FromDate);
            string toDateParse = GetFieldValue(PluginFieldEnum.ToDate);

            DateTime fromDate, toDate;
            fromDate = FunctionBase.ToDateTime(fromDateParse, PatternEnum.Date);
            toDate = FunctionBase.ToDateTime(toDateParse, PatternEnum.Date).AddDays(1).AddMinutes(-1);
            if (fromDate > toDate)
            {
                ResponseCode = "FromDate can not greater than ToDate";
                return;
            }
            if (fromDate == default || toDate == default)
            {
                ResponseCode = "Datetime invalid format, have to be yyyyMMdd";
                return;
            }

            bool result = ProfileHistoryBusiness.GetProfileHistoryData(
                cifNumber, fromDate, toDate,
                out List<ProfileHistoryData> historydata);

            if (result)
            {
                Content = historydata;
                ResponseCode = ResponseEnum.Success;
            }
            else
            {
                ResponseCode = ResponseEnum.NotFound;
            }
        }
    }
}