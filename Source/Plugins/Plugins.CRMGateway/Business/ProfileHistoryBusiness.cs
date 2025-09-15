using System;
using System.Collections.Generic;
using Plugins.CRMGateway.Models;
using Plugins.CRMGateway.Providers;

namespace Plugins.CRMGateway.Business
{
    public static class ProfileHistoryBusiness
    {
        public static bool GetProfileHistoryData(string cifNumber, DateTime fromDate, DateTime toDate, out List<ProfileHistoryData> historydata)
        {
            historydata = new ProfileContext().GetProfileHistoryDataByCIFNumber(cifNumber, fromDate, toDate);

            if (historydata.Count == 0)
            {
                return false;
            }

            return true;
        }

        public static bool GetIsSMSProfileData(string cifNumber, out IsSMSData status)
        {
            status = new ProfileContext().GetIsSMSByCIFNumber(cifNumber);

            if (status != null)
            {
                return true;
            }

            return false;
        }

        public static bool UpdateIsSMSByCIFNumber(string cifNumber, bool status, string fullName)
        {
            return new ProfileContext().UpdateIsSMSByCIFNumber(cifNumber, status, fullName);
        }

        public static ProfileData GetProfileDataByCIFNumber(string cifNumber)
        {
            return new ProfileContext().GetProfileDataByCIFNumber(cifNumber);
        }
    }
}