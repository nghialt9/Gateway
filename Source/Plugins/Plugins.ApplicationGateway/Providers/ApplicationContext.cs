using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.Otp;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class ApplicationContext : DataContext
    {
        private ApplicationContext() : base(ConnectionEnum.Application)
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<ApplicationData> Applications { get; set; }
        public DbSet<ApplicationDocumentData> Documents { get; set; }
        public DbSet<ApplicationReferenceData> References { get; set; }
        public DbSet<LeadData> Leads { get; set; }
        public DbSet<CardDeliveryData> CardDelivery { get; set; }
        public DbSet<CollectingData> CollectingData { get; set; }
        public DbSet<OtpRecord> OtpRecords { get; set; }



        public static bool SyncStatus47Express(CardDeliveryTrackingData request)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();

            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery = context.CardDelivery
                  .FirstOrDefault(item => item.ExternalCode == request.orderCode);
                cardDelivery.UpdatedAt = DateTime.Now;
                cardDelivery.Status = request.statusName;
                context.SaveChanges();
                return true;
            }
        }

        public static List<CardDeliveryData> QueryCardDelivery(string phoneNumber)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                return context.CardDelivery.Where(item => item.PhoneNumber == phoneNumber && item.Status != "CHUATAO" && item.Status != "HUYTIEPNHAN")
                    .OrderByDescending(s => s.UpdatedAt).ToList();
            }
        }

        public static List<CardDeliveryData> GetCardDelivery(string phoneNumber)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                return context.CardDelivery
                    .Where(item => item.PhoneNumber == phoneNumber)
                    .OrderByDescending(item => item.ID)
                    .ToList();
            }
        }

        public static CardDeliveryData CheckCardDelivery(string externalCode)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();
            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery = context.CardDelivery
                  .FirstOrDefault(item => item.ExternalCode == externalCode && item.Status != "CHUATAO" && item.Status != "HUY");
                return cardDelivery;
            }
        }

        public static bool ImportData(CardDeliveryData request)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();
            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery.ExternalCode = request.ExternalCode;
                cardDelivery.FullName = request.FullName;
                cardDelivery.Address = request.Address;
                cardDelivery.PhoneNumber = request.PhoneNumber;
                cardDelivery.Ward = request.Ward;
                cardDelivery.District = request.District;
                cardDelivery.Province = request.Province;
                cardDelivery.FileName = request.FileName;
                cardDelivery.CreatedAt = DateTime.Now;
                cardDelivery.Status = "CHUATAO";
                context.CardDelivery.Add(cardDelivery);
                context.SaveChanges();
                return true;
            }
        }

        public static bool CreateOrder(string externalCode)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();
            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery = context.CardDelivery
                  .FirstOrDefault(x => x.ExternalCode == externalCode && x.Status != "HUY");
                cardDelivery.Status = "DATIEPNHAN";
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateOrder(CardDeliveryData request)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();
            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery = context.CardDelivery
                  .FirstOrDefault(x => x.ExternalCode == request.ExternalCode && x.Status != "HUY");
                cardDelivery.ExternalCode = request.ExternalCode;
                cardDelivery.FullName = request.FullName;
                cardDelivery.Address = request.Address;
                cardDelivery.PhoneNumber = request.PhoneNumber;
                cardDelivery.Ward = request.Ward;
                cardDelivery.District = request.District;
                cardDelivery.Province = request.Province;
                cardDelivery.UpdatedAt = DateTime.Now;
                cardDelivery.Status = "DATIEPNHAN";
                context.SaveChanges();
                return true;
            }
        }

        public static bool DeleteOrder(string ExternalCode)
        {
            CardDeliveryData cardDelivery = new CardDeliveryData();
            using (ApplicationContext context = new ApplicationContext())
            {
                cardDelivery = context.CardDelivery
                 .FirstOrDefault(x => x.ExternalCode == ExternalCode && x.Status != "HUY");

                if (cardDelivery.Status == "DATIEPNHAN")
                {
                    cardDelivery.Status = "HUYTIEPNHAN";
                    context.SaveChanges();
                    return true;
                }
                cardDelivery.Status = "HUY";
                context.SaveChanges();
                return true;
            }
        }

        public static ApplicationData GetApplication(string applicationGUID)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                return context.Applications
                    .Include(item => item.References)
                    .Include(item => item.Documents)
                    .FirstOrDefault(item => item.ApplicationGUID == applicationGUID);
            }
        }

        public static bool CreateApplication(ApplicationData application)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                ApplicationData source = context.Applications
                    .FirstOrDefault(item => item.ApplicationGUID == application.ApplicationGUID);

                if (source != null)
                {
                    return false;
                }

                context.Applications.Add(application);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateApplication(ApplicationData application)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                ApplicationData source = context.Applications
                    .Include(item => item.References)
                    .Include(item => item.Documents)
                    .FirstOrDefault(item => item.ApplicationGUID == application.ApplicationGUID);

                if (source == null)
                {
                    return false;
                }

                bool isRequireUpdate = false;

                // UPDATE REFERENCES
                if (application.References.Count > 0)
                {
                    if (source.References == null)
                    {
                        source.References = new List<ApplicationReferenceData>();
                    }
                    else
                    {
                        context.References.RemoveRange(source.References);
                        source.References.Clear();
                    }

                    isRequireUpdate = true;
                    source.References.AddRange(application.References);
                }

                // UPDATE DOCUMENTS
                if (application.Documents.Count > 0)
                {
                    if (source.Documents == null)
                    {
                        source.Documents = new List<ApplicationDocumentData>();
                    }
                    else
                    {
                        context.Documents.RemoveRange(source.Documents);
                        source.Documents.Clear();
                    }

                    isRequireUpdate = true;
                    source.Documents.AddRange(application.Documents);
                }

                // Save References & Documents
                if (isRequireUpdate)
                {
                    context.SaveChanges();
                }


                source.ApplicationNumber = application.ApplicationNumber;
                source.CustomerNumber = application.CustomerNumber;

                source.FullName = application.FullName;
                source.Gender = application.Gender;
                source.BirthDay = application.BirthDay;
                source.PhoneNumber = application.PhoneNumber;
                source.Email = application.Email;
                source.IdentityNumber = application.IdentityNumber;
                source.OldIdentityNumber = application.OldIdentityNumber;
                source.IssueDate = application.IssueDate;
                source.IssuePlace = application.IssuePlace;

                source.HomeCityCode = application.HomeCityCode;
                source.HomeDistrictCode = application.HomeDistrictCode;
                source.HomeWardCode = application.HomeWardCode;
                source.HomeStreet = application.HomeStreet;

                source.AlternativeCityCode = application.AlternativeCityCode;
                source.AlternativeDistrictCode = application.AlternativeDistrictCode;
                source.AlternativeWardCode = application.AlternativeWardCode;
                source.AlternativeStreet = application.AlternativeStreet;

                source.CompanyCityCode = application.CompanyCityCode;
                source.CompanyDistrictCode = application.CompanyDistrictCode;
                source.CompanyWardCode = application.CompanyWardCode;
                source.CompanyStreet = application.CompanyStreet;

                source.CompanyName = application.CompanyName;
                source.CompanyPhoneNumber = application.CompanyPhoneNumber;
                source.JobTitle = application.JobTitle;
                source.NetSalary = application.NetSalary;
                source.YearInJob = application.YearInJob;
                source.MonthInJob = application.MonthInJob;
                source.YearInProfession = application.YearInProfession;
                source.MonthInProfession = application.MonthInProfession;

                source.EmbossingName = application.EmbossingName;
                source.CardType = application.CardType;
                source.CardDeliveryAddress = application.CardDeliveryAddress;
                source.PaymentDueDate = application.PaymentDueDate;

                source.Comment = application.Comment;
                source.DateTimeModify = FunctionBase.GetDateTimeModify();

                context.SaveChanges();
                return true;
            }
        }

        public static bool SaveLead(LeadData lead)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                LeadData source = context.Leads
                        .FirstOrDefault(item => item.LeadUniqueID == lead.LeadUniqueID);

                if (source == null)
                {
                    context.Leads.Add(lead);
                }
                else
                {
                    source.ApplicationID = lead.ApplicationID;
                    source.JsonData = lead.JsonData;
                    source.CampaignUrl = lead.CampaignUrl;
                    source.PhoneNumber = lead.PhoneNumber;
                    source.IdentityNumber = lead.IdentityNumber;
                    source.FullName = lead.FullName;
                    source.CurrentStage = lead.CurrentStage;
                    source.CurrentStatus = lead.CurrentStatus;
                    source.Note = lead.Note;
                    source.FraudScore = lead.FraudScore;
                    source.CreditScore = lead.CreditScore;
                    source.ReportR11a = lead.ReportR11a;
                    source.ReportR14 = lead.ReportR14;
                    source.DateTimeModify = lead.DateTimeModify;
                }

                context.SaveChanges();
            }

            return true;
        }

        public static bool IsExist(
            string identityNumber,
            string phoneNumber,
            int days,
            out ApplicationData application)
        {
            long dateTime =
                long.Parse(DateTime.Now.AddDays(days * -1).ToString(PatternEnum.DateTime));

            using (ApplicationContext context = new ApplicationContext())
            {
                application = context.Applications
                    .FirstOrDefault(i =>
                        i.IdentityNumber == identityNumber &&
                        i.PhoneNumber == phoneNumber &&
                        i.DateTimeCreate >= dateTime);

                return application != null;
            }
        }

        public static bool CollectingInsert(CollectingData collectingData)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                context.CollectingData.Add(collectingData);
                context.SaveChanges();

                return true;
            }
        }

        public static bool IsExist(CollectingRequestData requestData)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                CollectingData data = context.CollectingData
                    .FirstOrDefault(c => c.LoanApplicationID == requestData.LoanApplicationID
                        && c.StudentCode == requestData.StudentInfo.StudentCode);

                return data != null;
            }
        }

        public static CollectingData GetCollecting(string applicationGuid)
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                CollectingData result = context.CollectingData
                    .FirstOrDefault(m => m.LoanApplicationID == applicationGuid);
                return result;
            }
        }

        public static int GetOtpAttemptCount(string idCard, string phoneNumber, string email, DateTime timeWindow)
        {
            try
            {
                using (ApplicationContext context = new ApplicationContext())
                {
                    return context.OtpRecords
                        .Count(r => r.IdCard == idCard
                                 && r.PhoneNumber == phoneNumber
                                 && r.Email == email
                                 && r.CreatedAt >= timeWindow);
                }
            }
            catch
            {
                return -1; // Trả về -1 nếu có lỗi
            }
        }

        public static bool SaveOtp(OtpRecord otpRecord)
        {
            try
            {
                using (ApplicationContext context = new ApplicationContext())
                {
                    context.OtpRecords.Add(otpRecord);
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static OtpRecord GetOtpRecord(string idCard, string phoneNumber, string email)
        {
            try
            {
                using (ApplicationContext context = new ApplicationContext())
                {
                    return context.OtpRecords
                        .Where(r => r.IdCard == idCard
                                 && r.PhoneNumber == phoneNumber
                                 && r.Email == email
                                 && r.IsUsed == false)
                        .OrderByDescending(r => r.CreatedAt)
                        .FirstOrDefault();
                }
            }
            catch
            {
                return null;
            }
        }

        public static bool MarkOtpAsUsed(string idCard, string phoneNumber, string email, string encryptedOtp)
        {
            try
            {
                using (ApplicationContext context = new ApplicationContext())
                {
                    var otpRecord = context.OtpRecords
                        .FirstOrDefault(r => r.IdCard == idCard
                                          && r.PhoneNumber == phoneNumber
                                          && r.Email == email
                                          && r.OtpCode == encryptedOtp
                                          && r.IsUsed == false);

                    if (otpRecord != null)
                    {
                        otpRecord.IsUsed = true;
                        context.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}