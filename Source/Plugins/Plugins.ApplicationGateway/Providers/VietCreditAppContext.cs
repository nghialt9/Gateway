using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class VietCreditAppContext : DataContext
    {

        private VietCreditAppContext() : base(ConnectionEnum.VietCreditApp)
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<AccountData> AccountDatas { get; set; }
        public DbSet<VappPermissionData> VappPermissionDatas { get; set; }

        public static bool IsUserExist(string phoneNumber)
        {
            using (VietCreditAppContext context = new VietCreditAppContext())
            {
                AccountData userAccount = context.AccountDatas
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.Profile.PhoneNumber == phoneNumber
                        && item.Profile.Type == 0
                        && item.AccountStatus != AccountStatusEnum.InActive);

                return userAccount != null;
            }
        }

        public static bool SaveAccount(string requestID, CustomerSyncData customerSyncData)
        {
            try
            {
                bool isNew = false;
                using (VietCreditAppContext context = new VietCreditAppContext())
                {
                    AccountData accountData = context.AccountDatas.OrderByDescending(a => a.ID)
                        .Include(a => a.Profile)
                        .FirstOrDefault(a => a.UserName == customerSyncData.PhoneNumber || a.Profile.PhoneNumber == customerSyncData.PhoneNumber);
                    DateTime now = DateTime.Now;

                    if (accountData == null)
                    {
                        isNew = true;
                        if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.PasswordEncypt))
                        {
                            return false;
                        }

                        ProfileData profileData = new ProfileData();
                        profileData.PhoneNumber = customerSyncData.PhoneNumber;
                        profileData.Type = 0;
                        profileData.CreatedAt = now;
                        profileData.ModifiedAt = now;
                        profileData.SMSModifiedAt = now;

                        accountData = new AccountData();
                        accountData.UserName = customerSyncData.PhoneNumber;
                        accountData.AccountStatus = 0;
                        accountData.Profile = profileData;
                        accountData.CreatedAt = now;
                        accountData.ModifiedAt = now;
                    }

                    accountData.ModifiedAt = now;
                    accountData.Profile.ModifiedAt = now;

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.IsLock) == false && bool.TryParse(customerSyncData.IsLock, out bool result))
                    {
                        accountData.AccountStatus = result ? 2 : 0;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.PasswordEncypt) == false)
                    {
                        string userPassword = CustomerAppBusiness.GetClearPassword(requestID, customerSyncData.PasswordEncypt);
                        if (CustomerAppBusiness.IsStrongPassword(userPassword) == false)
                        {
                            return false;
                        }

                        PasswordHasher<AccountData> passwordHasher = new PasswordHasher<AccountData>();
                        accountData.Password = passwordHasher.HashPassword(accountData, userPassword);
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.IsSMS) && bool.TryParse(customerSyncData.IsSMS, out result))
                    {
                        accountData.Profile.IsSMS = result;
                        accountData.Profile.SMSModifiedAt = DateTime.Now;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.AccountNumber) == false)
                    {
                        accountData.Profile.AccountNumber = customerSyncData.AccountNumber;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.Email) == false && bool.TryParse(customerSyncData.IsVerifyEmail, out result))
                    {
                        accountData.Profile.Email =customerSyncData.Email;
                        accountData.Profile.IsVerifyEmail = result;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.CIFNumber) == false)
                    {
                        accountData.Profile.CIFNumber = customerSyncData.CIFNumber;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.IdentityNumber) == false)
                    {
                        accountData.Profile.IdentityNumber = customerSyncData.IdentityNumber;
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.FullName) == false)
                    {
                        List<string> names = customerSyncData.FullName.Split(' ').ToList();
                        List<string> firstNames = new List<string>();

                        for (int i = 1; i < names.Count; i++)
                        {
                            firstNames.Add(names[i]);
                        }

                        accountData.Profile.FullName = customerSyncData.FullName;
                        accountData.Profile.FirstName = string.Join(" ", firstNames);
                        accountData.Profile.LastName = names[0];
                    }

                    if (FunctionBase.IsNullOrWhiteSpace(customerSyncData.CardNumberMask) == false)
                    {
                        accountData.Profile.CardMask = customerSyncData.CardNumberMask;
                    }

                    if (isNew)
                    {
                        context.AccountDatas.Add(accountData);
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestID, $"{ex.Message} - {ex.InnerException?.Message}");
                return false;
            }
            
            return true;
        }

        public static AccountData GetAccountByPhoneNumber(string phoneNumber)
        {
            using (VietCreditAppContext context = new VietCreditAppContext())
            {
                AccountData res = context.AccountDatas.AsNoTracking().OrderByDescending(a => a.ID)
                    .Include(a => a.Profile).AsNoTracking()
                    .FirstOrDefault(a => a.UserName == phoneNumber || a.Profile.PhoneNumber == phoneNumber);

                return res;
            }
        }

        public static VappPermissionData GetVappPermissionByPhoneNumber(string phoneNumber)
        {
            using (VietCreditAppContext context = new VietCreditAppContext())
            {
                VappPermissionData res = context.VappPermissionDatas.AsNoTracking()
                    .FirstOrDefault(m => m.PhoneNumber == phoneNumber && m.Status == 1);

                return res;
            }
        }
    }
}