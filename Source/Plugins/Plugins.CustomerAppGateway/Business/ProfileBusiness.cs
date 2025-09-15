using System;
using System.Collections.Generic;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;

namespace Plugins.CustomerAppGateway.Business
{
    public static class ProfileBusiness
    {

        public static bool UpdateOTPSMSStatus(UserAccountData userAccount)
        {
            return UserAccountContext.UpdateOTPSMSStatus(userAccount.Profile);
        }

        public static bool InsertProfileSMSHistory(UserAccountData userAccount, ProfileHistoryRequestData requestData)
        {
            ProfileHistoryData profile = new ProfileHistoryData();
            profile.ProfileID = userAccount.ProfileID;
            profile.UserName = userAccount.UserName;
            profile.CreatedBy = userAccount.ID;
            profile.ActionName = requestData.ActionName;
            profile.ActionCode = requestData.ActionCode;
            profile.PreviousValue = requestData.PreviousValue;
            profile.Value = requestData.Value;
            profile.CreatedAt = DateTime.Now;
            return UserAccountContext.InsertProfileHistory(profile);
        }

        public static List<ProfileHistoryData> GetProfileSMSHistoryDatas(int profileID, string actionCode, DateTime fromDate, DateTime toDate)
        {
            return UserAccountContext.GetListProfileHistory(profileID, actionCode, fromDate, toDate);
        }
    }
}