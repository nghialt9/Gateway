using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class TelcoScoringTicketContext : DataContext
    {
        private TelcoScoringTicketContext() : base(ConnectionEnum.Application)
        {
        }

        public DbSet<TelcoScoringTicketData> TelcoScoringTickets { get; set; }
        public DbSet<TelcoScoringTicketDetailData> TelcoScoringTicketDetails { get; set; }


        public static TelcoScoringTicketData GetTicket(string phoneNumber)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == false);
            }

            return ticketInfo;
        }

        public static TelcoScoringTicketData GetTicketByOnboarding(string requestID)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.AccountQuery == "Onboarding" && item.RequestID == requestID);
            }

            return ticketInfo;
        }

        public static TelcoScoringTicketData GetTicketByAppraisal(string phoneNumber)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.AccountQuery != "Onboarding" && item.PhoneNumber == phoneNumber && item.IsClosed == false);
            }

            return ticketInfo;
        }

        public static TelcoScoringTicketData GetVerifiedTicket(string phoneNumber, bool isCreditScore)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                if (isCreditScore)
                {
                    ticketInfo = context.TelcoScoringTickets
                        .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == true && string.IsNullOrEmpty(item.CreditScore));
                }
                else
                {
                    ticketInfo = context.TelcoScoringTickets
                        .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == true && string.IsNullOrEmpty(item.FraudScore));
                }
            }

            return ticketInfo;
        }

        public static TelcoScoringTicketData GetVerifiedTicket(string phoneNumber)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == true);
            }
            return ticketInfo;
        }

        public static bool InsertTicket(TelcoScoringTicketData ticket)
        {
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                ticket.DateTimeModify = FunctionBase.GetDateTimeModify();

                context.TelcoScoringTickets.Add(ticket);
                context.SaveChanges();
            }

            return true;
        }

        public static bool UpdateTicket(string phoneNumber, string identityNumber, string fullName, string applicationNumber, string frequentContacts,
            string creditAccountQuery, string fraudAccountQuery, string creditScore, string fraudScore, string fraudLevel)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .Include(x => x.TelcoScoringTicketDetails)
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == true);

                if (ticketInfo != null)
                {
                    TelcoScoringTicketDetailData TelcoScoringTicketDetail = new TelcoScoringTicketDetailData
                    {
                        TicketID = ticketInfo.TicketID,
                        Type = string.IsNullOrEmpty(creditScore) ? "Fraud" : "Credit",
                        DateTimeCreate = FunctionBase.ConvertToLong(DateTime.Now.FormatDateTime())
                    };
                    ticketInfo.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticketInfo.IdentityNumber = identityNumber;
                    ticketInfo.FullName = fullName;
                    ticketInfo.ApplicationNumber = applicationNumber;
                    if (!string.IsNullOrEmpty(frequentContacts))
                    {
                        ticketInfo.FrequentContacts = frequentContacts;
                    }
                    if (!string.IsNullOrEmpty(creditAccountQuery))
                    {
                        ticketInfo.CreditAccountQuery = creditAccountQuery;
                        TelcoScoringTicketDetail.UserQuery = creditAccountQuery;
                    }
                    if (!string.IsNullOrEmpty(fraudAccountQuery))
                    {
                        ticketInfo.FraudAccountQuery = fraudAccountQuery;
                        TelcoScoringTicketDetail.UserQuery = fraudAccountQuery;

                    }
                    if (!string.IsNullOrEmpty(creditScore))
                    {
                        ticketInfo.CreditScore = creditScore;
                        TelcoScoringTicketDetail.Score = creditScore;
                    }
                    if (!string.IsNullOrEmpty(fraudScore))
                    {
                        ticketInfo.FraudScore = fraudScore;
                        TelcoScoringTicketDetail.Score = fraudScore;
                    }
                    if (!string.IsNullOrEmpty(fraudLevel))
                    {
                        ticketInfo.FraudLevel = fraudLevel;
                    }
                    context.TelcoScoringTicketDetails.Add(TelcoScoringTicketDetail);
                    context.SaveChanges();
                }
            }

            return true;
        }

        public static void CloseTicket(string phoneNumber, bool isOTPMaxAttempt)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == false);

                if (ticketInfo != null)
                {
                    ticketInfo.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticketInfo.IsClosed = true;
                    ticketInfo.IsOTPMaxAttempt = isOTPMaxAttempt;

                    context.SaveChanges();
                }
            }
        }

        public static void VerifyTicket(string phoneNumber, long expireDate)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == false);

                if (ticketInfo != null)
                {
                    ticketInfo.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticketInfo.DateTimeExpire = expireDate;
                    ticketInfo.IsVerified = true;

                    context.SaveChanges();
                }
            }
        }

        public static void UpdateOTPVerification(string phoneNumber, int retryCount, bool isOTPMaxAttempt)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == false);

                if (ticketInfo != null)
                {
                    ticketInfo.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticketInfo.OTPRetryCount = retryCount;
                    ticketInfo.IsOTPMaxAttempt = isOTPMaxAttempt;
                    ticketInfo.IsClosed = isOTPMaxAttempt;

                    context.SaveChanges();
                }
            }
        }

        public static void UpdateOTPGeneration(string phoneNumber, int regetCount)
        {
            TelcoScoringTicketData ticketInfo;
            using (TelcoScoringTicketContext context = new TelcoScoringTicketContext())
            {
                ticketInfo = context.TelcoScoringTickets
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.IsClosed == false && item.IsVerified == false);

                if (ticketInfo != null)
                {
                    ticketInfo.DateTimeModify = FunctionBase.GetDateTimeModify();
                    ticketInfo.OTPRegetCount = regetCount;
                    ticketInfo.DateTimeGenerate = FunctionBase.GetDateTimeModify();

                    context.SaveChanges();
                }
            }
        }
    }
}