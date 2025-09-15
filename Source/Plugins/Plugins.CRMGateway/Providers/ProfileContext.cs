using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Providers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Plugins.CRMGateway.Providers
{
    public class ProfileContext : DataContext
    {
        public ProfileContext() : base(ConnectionEnum.VietCreditApp)
        {
        }

        public DbSet<ProfileHistoryData> ProfileHistoryDatas { get; set; }
        public DbSet<ProfileData> ProfileDatas { get; set; }
        public DbSet<AccountData> AccountDatas { get; set; }

        public IsSMSData GetIsSMSByCIFNumber(string cifNumber)
        {
            using (ProfileContext context = new ProfileContext())
            {
                ProfileData profile = context.ProfileDatas.FirstOrDefault(x => x.CIFNumber == cifNumber && x.Type == 0);
                if (profile != null)
                {
                    AccountData account = context.AccountDatas.FirstOrDefault(x => x.ProfileId == profile.Id && x.AccountStatus == 0);
                    if (account != null)
                    {
                        IsSMSData status = new IsSMSData { Status = profile.IsSMS.Value , SMSModifiedAt = profile.SMSModifiedAt };
                        return status;
                    }
                }
                return null;
            }
        }

        public bool UpdateIsSMSByCIFNumber(string cifNumber, bool status, string fullName)
        {
            using (ProfileContext context = new ProfileContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    ProfileData profile = context.ProfileDatas.FirstOrDefault(x => x.CIFNumber == cifNumber && x.Type == 0);
                    if (profile != null)
                    {
                        AccountData account = context.AccountDatas.FirstOrDefault(x => x.ProfileId == profile.Id && x.AccountStatus == 0);
                        if (account != null)
                        {
                            ProfileHistoryData profileHistory = new ProfileHistoryData
                            {
                                ActionCode = status == true ? SMSStatusEnum.CustomerSMSOff : SMSStatusEnum.CustomerSMSOnConfirm,
                                ActionName = SMSStatusEnum.ActionName,
                                CreatedAt = DateTime.Now,
                                CreatedBy = 0,
                                PreviousValue = status == true ? "0" : "1" ,
                                Value = status == true ? "1" : "0",
                                UserName = fullName,
                                ProfileID = profile.Id
                            };
                            context.ProfileHistoryDatas.Add(profileHistory);
                            context.SaveChanges();

                            profile.SMSModifiedAt = DateTime.Now;
                            profile.IsSMS = status;
                            context.SaveChanges();

                            transaction.Commit();
                            return true;
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    transaction.Rollback();
                }
                return false;
            }
        }

        public ProfileData GetProfileDataByCIFNumber(string cifNumber)
        {
            using (ProfileContext context = new ProfileContext())
            {
                ProfileData profile = context.ProfileDatas.FirstOrDefault(x => x.CIFNumber == cifNumber && x.Type == 0);
                if (profile != null)
                {
                    AccountData account = context.AccountDatas.FirstOrDefault(x => x.ProfileId == profile.Id && x.AccountStatus == 0);
                    if (account != null)
                    {
                        return profile;
                    }
                }
                return null;
            }
        }

        public List<ProfileHistoryData> GetProfileHistoryDataByCIFNumber(string cifNumber, DateTime fromDate, DateTime toDate)
        {
            if (string.IsNullOrEmpty(cifNumber))
            {
                return null;
            }

            using (var context = new ProfileContext())
            {
                ProfileData profile = context.ProfileDatas.FirstOrDefault(p => p.CIFNumber == cifNumber);
                if (profile == null)
                {
                    return null;
                }

                List<ProfileHistoryData> profileHistoryData = context.ProfileHistoryDatas
                    .Where(x => x.ProfileID == profile.Id && x.CreatedAt >= fromDate && x.CreatedAt <= toDate)
                    .ToList();

                profileHistoryData.ForEach(p => {
                    if (p.CreatedBy == 0)
                    {
                        p.FullName = p.UserName;
                    }
                    else
                    {
                        p.FullName = $"{profile.LastName} {profile.FirstName}";
                    }
                    });

                return profileHistoryData;
            }
        }

    }
}
