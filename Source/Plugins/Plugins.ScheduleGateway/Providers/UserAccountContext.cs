using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.ScheduleGateway.Business;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.ScheduleGateway.Providers
{
    public class UserAccountContext : DataContext
    {
        static UserAccountContext()
        {
            Database.SetInitializer<UserAccountContext>(null);
        }

        private UserAccountContext() : base(ConnectionEnum.VietCreditApp)
        {
        }

        public static AdvertisingData GetAdvertising(string username)
        {
            string sql = @"
                  SELECT a.Username
                  , fcm.AdjustADID
                  , CASE WHEN fcm.Platform=0 THEN DeviceADID ELSE '' END GoogleADID
                  , CASE WHEN fcm.Platform=1 THEN DeviceADID ELSE '' END AppleADID
                  , CASE WHEN fcm.Platform=1 THEN DeviceADIDBackup ELSE '' END AppleADIDBackup
                  FROM Account a
                  JOIN FcmSubscription fcm ON a.Id=fcm.OwnerId
                  WHERE a.UserName=@Username
                  AND (fcm.AdjustADID IS NOT NULL AND fcm.AdjustADID != '')
                  ORDER BY a.CreatedAt DESC";

            using (UserAccountContext context = new UserAccountContext())
            {
                return context.Database.SqlQuery<AdvertisingData>(sql, new SqlParameter("Username", username)).FirstOrDefault();
            }
        }

        public static string GetPhoneNumber(string cifNumber)
        {
            string sql = @"
                  SELECT p.PhoneNumber
                    FROM 
	                    Profile p
                    JOIN Account a ON p.PhoneNumber = a.Username
                    WHERE p.CIFNumber = @CIFNumber
                    AND a.AccountStatus = 0
                    AND p.Type = 0";

            using (UserAccountContext context = new UserAccountContext())
            {
                return context.Database.SqlQuery<string>(sql, new SqlParameter("CIFNumber", cifNumber)).FirstOrDefault();
            }
        }

        public static ProfileData GetSMSData(string phoneNumber)
        {
            string sql = @"
                  SELECT p.IsSMS, p.SMSModifiedAt DateTimeModify
                  FROM 
	                  Profile p
                  JOIN Account a ON p.Id = a.ProfileId
                  WHERE a.Username = @PhoneNumber
                  AND a.AccountStatus = 0
                  AND p.Type = 0";

            using (UserAccountContext context = new UserAccountContext())
            {
                return context.Database.SqlQuery<ProfileData>(sql, new SqlParameter("PhoneNumber", phoneNumber)).FirstOrDefault();
            }
        }
    }
}