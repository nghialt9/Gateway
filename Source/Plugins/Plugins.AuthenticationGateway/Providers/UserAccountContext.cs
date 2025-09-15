using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.AuthenticationGateway.Business;
using Plugins.AuthenticationGateway.Enum;
using Plugins.AuthenticationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.AuthenticationGateway.Providers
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

        public static AdvertisingData GetAdvertising(string deviceToken)
        {
            string sql = @"
                  SELECT a.Username
                  , fcm.AdjustADID
                  , CASE WHEN fcm.Platform=0 THEN DeviceADID ELSE '' END GoogleADID
                  , CASE WHEN fcm.Platform=1 THEN DeviceADID ELSE '' END AppleADID
                  , CASE WHEN fcm.Platform=1 THEN DeviceADIDBackup ELSE '' END AppleADIDBackup
                  FROM FcmSubscription fcm
                  LEFT JOIN Account a ON a.Id=fcm.OwnerId
                  WHERE fcm.RegistrationToken=@deviceToken
                  AND (fcm.AdjustADID IS NOT NULL AND fcm.AdjustADID != '')
                  ORDER BY fcm.CreatedAt DESC";

            using (UserAccountContext context = new UserAccountContext())
            {
                return context.Database.SqlQuery<AdvertisingData>(sql, new SqlParameter("DeviceToken", deviceToken)).FirstOrDefault();
            }
        }
    }
}