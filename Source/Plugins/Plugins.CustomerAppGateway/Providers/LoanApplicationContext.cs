using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.CustomerAppGateway.Providers
{
    public class LoanApplicationContext : DataContext
    {
        private LoanApplicationContext() : base(ConnectionEnum.VCAS)
        {
        }

        private static readonly List<LoanApplicationState> Stages = new List<LoanApplicationState>
        {
            LoanApplicationState.Deleted,
            LoanApplicationState.Cancel
        };

        public DbSet<LoanApplicationDAO> Applications { get; set; }
        public DbSet<VerifyEmailManagement> VerifyEmailManagement { get; set; } 

        public static List<LoanApplicationDAO> GetLoanApplicationFromDeviceID(
            string deviceID)
        {
            List<LoanApplicationDAO> applications;

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                applications = context.Applications
                    .Where(app => app.DeviceID == deviceID &&
                        Stages.Contains(app.Status) == false &&
                        app.IsRejectedSameDeviceID == false)
                    .ToList();
            }

            return applications;
        }

        public static LoanApplicationDAO GetLoanApplicationFromKey(string phoneNumber, string identityNumber)
        {
            LoanApplicationDAO application;

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                application = context.Applications
                    .OrderByDescending(app => app.IsVerifyEmail)
                    .FirstOrDefault(app => (app.PhoneNumber == phoneNumber || app.IdentityCardNumber == identityNumber) &&
                                  Stages.Contains(app.Status) == false);
            }

            return application;
        }

        public static bool IsNFC(Guid loanApplicationID, string identityFront, string identityBack)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                //Get LoanApplication
                LoanApplicationDAO loanApplication = context.Applications
                    .Include("GroupDocuments.Documents.DocumentPaths").FirstOrDefault(t => t.Id == loanApplicationID);

                if (loanApplication == null) return true;

                List<LoanApplicationDocumentPathData> documentPathsData = loanApplication.GroupDocuments
                    .FirstOrDefault(gd => FunctionBase.RemoveUnicode(gd.Name).ToLower() == "chung tu nhan than")
                    ?.Documents[0].DocumentPaths;

                if (documentPathsData != null)
                {
                    List<LoanApplicationDocumentPathData> documentPaths = documentPathsData.Where(dp => dp.Path != identityFront && dp.Path != identityBack).ToList();
                    if (documentPaths.Count == 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool UpdateIsNFCSuccessLoanApplication(Guid loanApplicationID, bool IsNFCSuccess)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                //Get LoanApplication
                LoanApplicationDAO loanApplication = context.Applications.FirstOrDefault(t => t.Id == loanApplicationID);

                if (loanApplication != null) loanApplication.IsNFCSuccess = IsNFCSuccess;
                context.SaveChanges();
            }

            return true;
        }
		
        public static VerifyEmailManagement GetVerifyEmailMangement(int accountID)
        {
            VerifyEmailManagement verifyEmailManagement;
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                verifyEmailManagement = context.VerifyEmailManagement.OrderByDescending(t => t.CreatedAt).FirstOrDefault(f => f.AccountID == accountID);
            }

            return verifyEmailManagement;
        }

        public static bool CountVerifyTimes(int accountID, int limit, int lockTime, out string description)
        {
            description = string.Empty;

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                int countSendEmail = context.VerifyEmailManagement.Count(f => f.AccountID == accountID);

                if (countSendEmail % limit == 0 && countSendEmail != 0)
                {
                    VerifyEmailManagement lastTimeSendItem = context.VerifyEmailManagement.OrderByDescending(f => f.CreatedAt).FirstOrDefault(f => f.AccountID == accountID);

                    if (lastTimeSendItem == null || lastTimeSendItem.CreatedAt.AddMinutes(lockTime) < DateTime.Now)
                    {
                        return true;
                    }

                    description = $"Vượt quá số lần xác thực, Vui lòng thử lại sau {lockTime} phút";
                    return false;
                }
            }

            return true;
        }

        public static bool UpdateEmailLoanApplication(string loanApplicationID, string email)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationDAO loanApplication = context.Applications.FirstOrDefault(t => t.Id.ToString() == loanApplicationID);

                if (loanApplication == null)
                {
                    return false;
                }

                loanApplication.Email = email;
                context.SaveChanges();

                return true;
            }
        }

        public static bool AddOrUpdateVerifyEmailManagement(VerifyEmailManagement verifyEmailManagement, int accountID, bool isUpdate)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    if (isUpdate)
                    {
                        verifyEmailManagement = context.VerifyEmailManagement.Where(f => f.AccountID == accountID).OrderByDescending(t => t.CreatedAt).FirstOrDefault();
                        if (verifyEmailManagement != null)
                        {
                            verifyEmailManagement.IsExpired = true;
                        }
                    }
                    else
                    {
                        context.VerifyEmailManagement.Add(verifyEmailManagement);
                    }
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }
		
        public static bool UpdateStatusExpired(VerifyEmailManagement verifyEmailManagement)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    verifyEmailManagement.IsExpired = true;
                    context.VerifyEmailManagement.AddOrUpdate(verifyEmailManagement);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
            return true;
        }

        public static LoanApplicationDAO GetLoanApplicationByPhoneNumber(string phoneNumber)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    LoanApplicationDAO application = context.Applications.AsNoTracking()
                        .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.Status == LoanApplicationState.Approved);

                    return application;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return null;
            }
        }
    }
}