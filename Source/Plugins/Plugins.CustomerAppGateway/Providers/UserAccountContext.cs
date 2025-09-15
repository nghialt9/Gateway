using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Providers
{
    public class UserAccountContext : PluginContext
    {
        public DbSet<UserAccountData> UserAccounts { get; set; }
        public DbSet<UserProfileData> UserProfiles { get; set; }
        public DbSet<LoginRecordData> LoginRecords { get; set; }
        public DbSet<TokenSecurityData> SecurityTokens { get; set; }
        public DbSet<TokenFirebaseData> FirebaseTokens { get; set; }
        public DbSet<ProfileHistoryData> ProfileHistories { get; set; }

        public static bool UpdateAccount(int userID, string avatar)
        {

            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData source = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.ID == userID);

                if (source == null)
                {
                    return false;
                }

                source.Profile.Avatar = avatar;
                context.SaveChanges();
                return true;
            }
        }

        public static bool LockAccount(string userName)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData source = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.UserName == userName
                        && item.Profile.Type == 0);

                if (source == null)
                {
                    return false;
                }

                source.AccountStatus = UserAccountStatusEnum.Locked;
                source.DateTimeModify = DateTime.Now;
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdatePassword(string userName, string password)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData source = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.UserName == userName
                        && item.AccountStatus == UserAccountStatusEnum.Activated
                        && item.Profile.Type == 0);

                if (source == null)
                {
                    return false;
                }

                source.Password = password;
                context.SaveChanges();
                return true;
            }
        }


        public static UserAccountData GetAccountByUserName(string userName)
        {
            UserAccountData userAccount;
            using (UserAccountContext context = new UserAccountContext())
            {
                userAccount = context.UserAccounts
                    .Include(item => item.Profile)
                    .OrderByDescending(item => item.ID)
                    .FirstOrDefault(item => item.UserName == userName
                        && item.Profile.Type == 0);
            }

            return userAccount;
        }

        public static UserAccountData GetAccountByUserID(int userID)
        {
            UserAccountData userAccount;
            using (UserAccountContext context = new UserAccountContext())
            {
                userAccount = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.ID == userID);
            }

            return userAccount;
        }

        public static bool CreateAccount(UserAccountData userAccount)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData account = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.UserName == userAccount.UserName
                        && item.Profile.Type == 0 && item.AccountStatus != UserAccountStatusEnum.Locked);

                if (account != null)
                {
                    return false;
                }

                context.UserAccounts.Add(userAccount);
                context.SaveChanges();
                return true;
            }
        }

        public static bool InsertLoginRecord(int userID, bool isMobile, DeviceData device)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                LoginRecordData loginRecord = new LoginRecordData();
                loginRecord.Id = Guid.NewGuid();
                loginRecord.AccountId = userID;
                loginRecord.CreatedBy = userID;
                loginRecord.ModifiedBy = userID;
                loginRecord.IsMobile = isMobile;
                loginRecord.IsMockLocation = device.IsMockLocation;
                loginRecord.IsJailBroken = device.IsJailBroken;
                loginRecord.DeviceID = device.DeviceID;
                loginRecord.DeviceModel = device.DeviceModel;
                loginRecord.DeviceOSVersion = device.DeviceOSVersion;

                context.LoginRecords.Add(loginRecord);
                context.SaveChanges();
                return true;
            }
        }

        public static bool IsUserExist(string userName)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData userAccount = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => userName.Equals(item.UserName)
                        && item.Profile.Type == 0 && item.AccountStatus != UserAccountStatusEnum.Locked);

                return userAccount != null;
            }
        }
        public static bool UpdateProfileEmail(string Email, string cifNumber, out string guid)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData source = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.Profile.CIFNumber == cifNumber);

                if (source == null)
                {
                    guid = null;
                    return false;
                }
                source.Profile.Email = Email;
                context.SaveChanges();
                guid = source.Profile.ApplicationGUID;
                return true;
            }
        }

        public static bool UpdateProfile(UserProfileData profile)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserProfileData source = context.UserProfiles.FirstOrDefault(item => item.ID == profile.ID);
                if (source == null)
                {
                    return false;
                }

                source.FirstName = profile.FirstName;
                source.LastName = profile.LastName;
                source.CIFNumber = profile.CIFNumber;
                source.AccountNumber = profile.AccountNumber;
                source.IdentityNumber = profile.IdentityNumber;
                source.CardMask = profile.CardMask;
                source.IsHasCard = profile.IsHasCard;

                source.LastLoginDate = DateTime.Now;
                source.DeviceID = profile.DeviceID;
                source.DeviceOSVersion = profile.DeviceOSVersion;
                source.DeviceModel = profile.DeviceModel;
                source.IsMockLocation = profile.IsMockLocation;
                source.IsJailBroken = profile.IsJailBroken;
                source.ApplicationGUID = profile.ApplicationGUID;
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateOTPSMSStatus(UserProfileData profile)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserProfileData source = context.UserProfiles.FirstOrDefault(item => item.ID == profile.ID);
                if (source == null)
                {
                    return false;
                }
                source.IsSMS = profile.IsSMS;
                source.SMSModifiedAt = DateTime.Now;             
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateMGMProfile(UserProfileData profile)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData account = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.UserName == profile.PhoneNumber
                        && item.Profile.Type == 0);

                if (account == null)
                {
                    return false;
                }

                UserProfileData source = context.UserProfiles
                    .FirstOrDefault(item => item.ID == account.ProfileID);

                if (source == null)
                {
                    return false;
                }

                source.IsMGM = true;
                source.MGMCode = profile.MGMCode;
                source.MGMNote = profile.MGMNote;

                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateLoanProfile(UserProfileData profile)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserProfileData source = context.UserProfiles.FirstOrDefault(item => item.ID == profile.ID);
                if (source == null)
                {
                    return false;
                }

                // Update Customer Name
                if (source.FullName != profile.FullName)
                {
                    List<string> names = profile.FullName.Split(' ').ToList();
                    List<string> firstNames = new List<string>();
                    for (int i = 1; i < names.Count; i++)
                    {
                        firstNames.Add(names[i]);
                    }

                    source.FirstName = string.Join(" ", firstNames);
                    source.LastName = names[0];
                    source.FullName = profile.FullName;
                }
                
                source.IdentityNumber = profile.IdentityNumber;
                source.ApplicationGUID = profile.ApplicationGUID;
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateSyncContactFlag(int userID)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                UserAccountData source = context.UserAccounts.FirstOrDefault(item => item.ID == userID);
                if (source == null)
                {
                    return false;
                }

                source.Profile.IsSyncContact = true;
                context.SaveChanges();
                return true;
            }
        }

        public static TokenSecurityData IsEnableSecurityToken(int userID, string deviceID)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                return context.SecurityTokens.FirstOrDefault(item =>
                    item.UserID == userID &&
                    item.DeviceID == deviceID &&
                    item.IsDisable == false &&
                    item.DateTimeExpire > DateTime.Now);
            }
        }

        public static TokenSecurityData GetSecurityToken(string deviceID)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                return context.SecurityTokens.FirstOrDefault(item => 
                    item.DeviceID == deviceID && 
                    item.IsDisable == false);
            }
        }

        public static bool EnableSecurityToken(TokenSecurityData securityToken)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                TokenSecurityData source = context.SecurityTokens
                    .FirstOrDefault(item =>
                        item.DeviceID == securityToken.DeviceID);

                // Not Found on Any User
                if (source == null)
                {
                    context.SecurityTokens.Add(securityToken);
                    context.SaveChanges();
                    return true;
                }

                // Overwrite old User if using same device
                source.UserID = securityToken.UserID;
                source.Token = securityToken.Token;
                source.SecurityType = FunctionBase.GetCoalesceString(securityToken.SecurityType, source.SecurityType);
                source.DateTimeExpire = securityToken.DateTimeExpire;
                source.DateTimeModify = securityToken.DateTimeModify;
                source.IsDisable = securityToken.IsDisable;
                context.SaveChanges();
                return true;
            }
        }

        public static bool DisableSecurityToken(int userID, string deviceID)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                TokenSecurityData securityToken = context.SecurityTokens
                    .FirstOrDefault(item => 
                        item.DeviceID == deviceID && 
                        item.UserID == userID);

                if (securityToken == null)
                {
                    return true;
                }

                securityToken.IsDisable = true;
                securityToken.DateTimeModify = DateTime.Now;
                context.SaveChanges();
                return true;
            }
        }

        public static bool InsertOrUpdateFirebase(TokenFirebaseData token)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                TokenFirebaseData source = new TokenFirebaseData();
                if (token.OwnerID != 1)
                {
                    source = context.FirebaseTokens
                            .FirstOrDefault(item => item.OwnerID == token.OwnerID);

                    if (source == null)
                    {
                        source = context.FirebaseTokens
                                .FirstOrDefault(item => item.DeviceID == token.DeviceID && item.OwnerID == 1);
                    }
                }
                else
                {
                    source = context.FirebaseTokens
                                .FirstOrDefault(item => item.DeviceID == token.DeviceID && item.OwnerID == 1);
                }

                if (source == null)
                {
                    context.FirebaseTokens.Add(token);
                    context.SaveChanges();
                    return true;
                }

                // Update lasted info
                source.OwnerID = token.OwnerID;
                source.RegistrationToken = token.RegistrationToken;
                source.DateTimeExpire = token.DateTimeExpire;
                source.ModifiedAt = DateTime.Now;
                source.Platform = token.Platform;
                source.DeviceADID = token.DeviceADID;
                source.DeviceADIDBackup = token.DeviceADIDBackup;
                source.AdjustADID = token.AdjustADID;
                source.DeviceID = token.DeviceID;
                source.IsSupportNFC = token.IsSupportNFC;
                context.SaveChanges();
                return true;
            }
        }


        private const string SqlQueryFirebaseTokens = @"
            ;
            With ListUsers As (
                Select
                    UserID = Account.ID
                From
                    dbo.Account With(NoLock)
                Inner Join
                    dbo.Profile With(NoLock)
                    On Account.ProfileID = Profile.ID
                Where
                    Account.AccountStatus = 0 -- Actived
                And Profile.Type = 0 -- Client
                And Profile.PhoneNumber In ({0})
            )

            Select
                Distinct RegistrationToken
            From
                dbo.FcmSubscription With(NoLock)
            Where
                OwnerID In (Select UserID From ListUsers)
            And RegistrationToken Is Not Null
            And RegistrationToken <> ''
        ";

        public static List<string> GetFirebaseTokens(ICollection<string> listReceivers)
        {
            List<string> tokens = new List<string>();
            if (listReceivers.Count == 0)
            {
                return tokens;
            }

            List<string> listUsers = new List<string>();
            foreach (string phoneNumber in listReceivers)
            {
                listUsers.Add($"'{phoneNumber}'");
            }
            string condition = string.Join(",", listUsers);
            string sql = string.Format(SqlQueryFirebaseTokens, condition);

            using (UserAccountContext context = new UserAccountContext())
            {
                tokens = context.Database
                    .SqlQuery<string>(sql)
                    .ToList();
            }

            return tokens;
        }

        public static bool GetFirebaseToken(string deviceID, out string token)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                TokenFirebaseData source = context.FirebaseTokens
                    .FirstOrDefault(item => 
                        item.DeviceID == deviceID && 
                        item.DateTimeExpire > DateTime.Now);

                if (source == null)
                {
                    token = string.Empty;
                    return false;
                }

                token = source.RegistrationToken;
                return true;
            }
        }

        public static bool InsertProfileHistory(ProfileHistoryData request)
        {
            using (UserAccountContext context = new UserAccountContext())
            {
                context.ProfileHistories.Add(request);
                context.SaveChanges();
                return true;
            }
        }

        public static List<ProfileHistoryData> GetListProfileHistory (int profileID, string actionCode, DateTime fromDate, DateTime toDate)
        {
            List<ProfileHistoryData> result = new List<ProfileHistoryData>();
            using (UserAccountContext context = new UserAccountContext())
            {
                result = context.ProfileHistories
                    .Where(item => item.ProfileID == profileID && item.ActionCode == actionCode)
                    .Where(item => item.CreatedAt >= fromDate && item.CreatedAt < toDate)
                    .ToList();
            }
            return result;
        }

        private static readonly string ScriptUpdateInfoLockAccount = @"
                declare @tableid as Table (Id int)
                insert into @tableid
                select a.Id from Account a with (nolock)
                join Profile p with (nolock)
                on a.ProfileId = p.Id
                where 1 = 1
                and a.AccountStatus = 0
                and p.Type = 0
                and a.UserName != @UserName
                and p.AccountNumber = @AccountNumber
                update Account set AccountStatus = 2 where Id in (select Id from @tableid)";


        public static bool UpdateInfoLockAccount(string UserName, string AccountNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("UserName", UserName));
            parameters.Add(new SqlParameter("AccountNumber", AccountNumber));

            using (UserAccountContext context = new UserAccountContext())
            {
                context.Database.ExecuteSqlCommand(ScriptUpdateInfoLockAccount, parameters.ToArray());
            }
            return true;
        }

        private static readonly string ScriptCheckEmailExisted = @"
                    select COUNT(*) from Profile With(NoLock)
                    where 1 = 1 
                    and Email = @Email
                    and PhoneNumber != @Phone
                    and IsVerifyEmail = 1";

        public static bool IsEmailExist(string email, string phone)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Email", email));
            parameters.Add(new SqlParameter("Phone", phone));

            using (UserAccountContext context = new UserAccountContext())
            {
                int count = context.Database
                    .SqlQuery<int>(ScriptCheckEmailExisted, parameters.ToArray())
                    .FirstOrDefault();
                return count > 0;
            }
        }
    }
}