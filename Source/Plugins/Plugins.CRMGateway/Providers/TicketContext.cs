using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

namespace Plugins.CRMGateway.Providers
{
    public class TicketContext : DataContext
    {
        public TicketContext() : base(ConnectionEnum.DatabasePortalModule)
        {
        }

        public DbSet<TicketData> Tickets { get; set; }
        public DbSet<InsuranceData> InsuranceDatas { get; set; }
        public DbSet<ChipIDData> ChipIDDatas { get; set; }

        public bool SaveTicket(TicketData ticket)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = null;

                if (FunctionBase.IsNullOrWhiteSpace(ticket.TicketGUID))
                {
                    source = context.Tickets
                        .Include(item => item.Documents)
                        .FirstOrDefault(item => item.CIFNumber == ticket.CIFNumber &&
                                                item.TicketType == ticket.TicketType &&
                                                item.IsRejectedSameDeviceID == false && item.TicketGUID == null);
                }
                else
                {
                    source = context.Tickets
                        .Include(item => item.Documents)
                        .FirstOrDefault(item => item.TicketGUID == ticket.TicketGUID &&
                            item.IsRejectedSameDeviceID == false);
                }

                if (source == null || FunctionBase.IsInArray(
                    source.RequestStatus,
                    TicketStatusEnum.Done, TicketStatusEnum.Failure, TicketStatusEnum.FailureAuto))
                {
                    ticket.DateTimeCreate = FunctionBase.GetDateTimeModify();
                    ticket.DateTimeModify = FunctionBase.GetDateTimeModify();
                    context.Tickets.Add(ticket);
                }
                else
                {
                    switch (source.RequestStatus)
                    {
                        case TicketStatusEnum.SendBack:
                            source.RequestStatus = ticket.RequestStatus;
                            source.CRMStatus = ticket.CRMStatus;
                            source.DateTimeModify = ticket.DateTimeModify;
                            source.IsHasEContract = ticket.IsHasEContract;
                            source.IsLivenessCheck = ticket.IsLivenessCheck;
                            source.LivenessCheckRequestID = ticket.LivenessCheckRequestID;
                            source.LivenessCheckType = ticket.LivenessCheckType;

                            source.Documents = new List<TicketDocumentData>();
                            source.Documents.AddRange(ticket.Documents ?? new List<TicketDocumentData>());
                            source.DeviceID = ticket.DeviceID;
                            source.Latitude = ticket.Latitude;
                            source.Longitude = ticket.Longitude;
                            source.IsMockLocation = ticket.IsMockLocation;
                            source.IsJailBroken = ticket.IsJailBroken;
                            source.IsRejectedSameDeviceID = ticket.IsRejectedSameDeviceID;
                            break;
                    }
                }

                context.SaveChanges();
                return true;
            }
        }

        public bool SaveInsurance(InsuranceData insurance)
        {
            using (TicketContext context = new TicketContext())
            {
                try
                {
                    context.InsuranceDatas.Add(insurance);
                    context.SaveChanges();
                    return true;
                }
                catch (System.Exception ex)
                {
                    return false;
                }
            }
        }

        public TicketData GetTicket(string cifNumber)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .FirstOrDefault(item => item.CIFNumber == cifNumber &&
                                        item.IsRejectedSameDeviceID == false && item.TicketGUID == null);

                return source;
            }
        }

        public TicketData GetTicket(string cifNumber, string ticketType)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .FirstOrDefault(item => item.CIFNumber == cifNumber
                                            && item.TicketType == ticketType);

                return source;
            }
        }

        public TicketData GetTicketByTicketGUID(string ticketGUID)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .FirstOrDefault(item => item.TicketGUID == ticketGUID);

                return source;
            }
        }

        public TicketData GetNewestTicket()
        {
            TicketData source = new TicketData();
            using (TicketContext context = new TicketContext())
            {
                source = context.Tickets
                   .OrderByDescending(t => t.DateTimeCreate)
                   .FirstOrDefault() ?? source;
                return source;
            }
        }

        public List<TicketData> GetListTicket(string cifNumber, string ticketType)
        {
            using (TicketContext context = new TicketContext())
            {
                List<TicketData> source = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .Where(item => item.CIFNumber == cifNumber
                                            && item.TicketType == ticketType).ToList();

                return source;
            }
        }

        public List<TicketData> ListTicketFromDateTime(string cifNumber, string ticketType, long fromDateTime)
        {
            using (TicketContext context = new TicketContext())
            {
                List<TicketData> tickets = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .Where(item => item.CIFNumber == cifNumber
                                            && item.TicketType == ticketType
                                            && item.DateTimeCreate >= fromDateTime)
                    .ToList();

                return tickets;
            }
        }

        public List<TicketData> ListTicketByDate(string cifNumber, string ticketType, long fromDate, long toDate)
        {
            using (TicketContext context = new TicketContext())
            {
                List<TicketData> tickets = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .Where(item => item.CIFNumber == cifNumber
                                            && item.TicketType == ticketType
                                            && item.DateTimeCreate >= fromDate
                                            && item.DateTimeCreate <= toDate)
                    .ToList();

                return tickets;
            }
        }

        public bool UpdateTicketStatus(TicketData ticket)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = null;

                if (FunctionBase.IsNullOrWhiteSpace(ticket.TicketGUID))
                {
                    source = context.Tickets
                        .FirstOrDefault(item => item.CIFNumber == ticket.CIFNumber &&
                                               item.TicketType == ticket.TicketType &&
                                               item.IsRejectedSameDeviceID == false && item.TicketGUID == null);
                }
                else
                {
                    source = context.Tickets
                        .FirstOrDefault(item => item.CIFNumber == ticket.CIFNumber &&
                                                item.IsRejectedSameDeviceID == false && item.TicketGUID == ticket.TicketGUID);
                }

                if (source == null)
                {
                    return false;
                }

                source.CRMStatus = ticket.CRMStatus;
                source.Note = ticket.Note;
                source.RequestStatus = ticket.RequestStatus;
                source.DateTimeSync = FunctionBase.GetDateTimeModify();

                context.SaveChanges();
                return true;
            }
        }

        public bool DeleteTicket(string cifNumber)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = context.Tickets
                    .Include(item => item.Documents)
                    .FirstOrDefault(item => item.CIFNumber == cifNumber && item.TicketGUID == null);

                if (source == null)
                {
                    return true;
                }

                source.Documents.Clear();
                context.Tickets.Remove(source);
                context.SaveChanges();
                return true;
            }
        }

        public TicketData GetTicketRating(string cifNumber, string ticketGUID)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = context.Tickets
                    .Include(item => item.Documents).AsNoTracking()
                    .FirstOrDefault(item => item.TicketGUID == ticketGUID);
                if (source != null && source.TicketType != CustomerServiceEnum.TicketTypeEmbossedInfo && source.CIFNumber != cifNumber)
                {
                    return null;
                }
                return source;
            }
        }

        public bool SaveTicketRating(TicketData ticket, bool isRenewKyc = false)
        {
            using (TicketContext context = new TicketContext())
            {
                TicketData source = null;

                if (!FunctionBase.IsNullOrWhiteSpace(ticket.TicketGUID))
                {
                    source = context.Tickets
                         .Include(item => item.Documents)
                         .FirstOrDefault(item => item.TicketGUID == ticket.TicketGUID &&
                             item.IsRejectedSameDeviceID == false);
                }

                if (isRenewKyc)
                {
                    source = context.Tickets
                        .Include(item => item.Documents)
                        .FirstOrDefault(item => item.TicketType == "KYCRENEW" &&
                                                (item.PhoneNumber == ticket.PhoneNumber || item.IDCard == ticket.IDCard));
                }

                if (source == null)
                {
                    context.Tickets.Add(ticket);
                }
                else
                {
                    source.RequestStatus = isRenewKyc ? TicketStatusEnum.SendBack : source.RequestStatus;
                    switch (source.RequestStatus)
                    {
                        case TicketStatusEnum.SendBack:
                            source.Documents = new List<TicketDocumentData>();
                            source.Documents.AddRange(ticket.Documents);
                            source.FullName = ticket.FullName;
                            source.Email = ticket.Email;
                            source.Sex = ticket.Sex;
                            source.PermanentAddress = ticket.PermanentAddress;
                            source.ResidentialAddress = ticket.ResidentialAddress;
                            source.OfficeAddress = ticket.OfficeAddress;
                            source.IDCard = ticket.IDCard;
                            source.IDCardPlace = ticket.IDCardPlace;
                            source.IDCardCreatedDate = ticket.IDCardCreatedDate;
                            source.DOB = ticket.DOB;
                            source.IsHasCard = ticket.IsHasCard;
                            source.DeviceID = ticket.DeviceID;
                            source.Latitude = ticket.Latitude;
                            source.Longitude = ticket.Longitude;
                            source.IsMockLocation = ticket.IsMockLocation;
                            source.IsJailBroken = ticket.IsJailBroken;
                            source.CurrentAddress = ticket.CurrentAddress;
                            source.PhoneNumber = ticket.PhoneNumber;
                            source.Subject = ticket.Subject;
                            source.FieldDetail = ticket.FieldDetail;
                            source.DateTimeModify = ticket.DateTimeModify;
                            break;

                        default:
                            source.QuickNote = ticket.QuickNote;
                            source.Rating = ticket.Rating;
                            source.Note = ticket.Note;
                            break;
                    }
                }
                context.SaveChanges();
                return true;
            }
        }

        private const string SqlQueryCRM = @"
            Begin Transaction
            Begin Try
                Declare @CardRenewalTable As Table (
		            Id bigint,
		            AccountNumber VARCHAR(15),
		            CustomerFeedback VARCHAR(50),
		            [Address] NVarchar(800)
	            );

	            -- SELECT TOP 50
	            Insert Into @CardRenewalTable
                Select
		            Id = CardRenewal.ID,
		            AccountNumber = CardRenewal.AccountNumber,
		            CustomerFeedback = CardRenewal.CustomerFeedback,
		            [Address] = CardRenewal.CardDeliveryAddress
                From
                    PortalModule..CUS_CardRenewal As CardRenewal With(NoLock)
                Where 1 = 1
                    AND ExtractedMonth = @ExtractedMonth
		            AND [Status] = 'Renew_Approved'
		            AND DataStatus = 'Pending_DVKH'
		            {0}
	            -- SET FLAG IsDraft = TRUE
	            Update PortalModule..CUS_CardRenewal
	            Set 
		            IsDraft = 1
	            Where ID In (Select ID From @CardRenewalTable);

	            -- QUERY CardRenewal data
	            Select
		            AccountNumber,
		            CustomerFeedback,
		            [Address]
	            From
		            @CardRenewalTable

                Commit Transaction;
            End Try
            Begin Catch
                Rollback Transaction;
            End Catch";

        private const string SqlQueryUpdateFeedBack = @"
            Update
                    PortalModule..CUS_CardRenewal
            set
                    CustomerFeedback = @CustomerFeedback ,
                    IsCustomerServiceCheck = 'true',
                    DataStatus = @DataStatus
            Where
                    AccountNumber = @AccountNumber
                    AND DataStatus = 'Pending_DVKH'";

        private const string SqlQueryUpdateIsDraft = @"
            Update
                    PortalModule..CUS_CardRenewal
            set
                    IsDraft = 0,
                    DraftReason = @DraftReason
            Where ExtractedMonth = @ExtractedMonth
            {0}";

        public List<Feedback> GetFeedBack(string extractedMonth, string customerNumber)
        {
            try
            {
                List<object> parameters = new List<object>();

                string param = string.Empty;
                if (!FunctionBase.IsNullOrWhiteSpace(customerNumber))
                {
                    param = " AND CustomerNumber = @CustomerNumber";
                    parameters.Add(new SqlParameter("CustomerNumber", customerNumber));
                }
                else
                {
                    param = " AND IsDraft = 0";
                }

                string sql = string.Format(SqlQueryCRM, param);
                List<Feedback> result;
                parameters.Add(new SqlParameter("ExtractedMonth", extractedMonth));

                using (TicketContext context = new TicketContext())
                {
                    result = context.Database
                       .SqlQuery<Feedback>(sql, parameters.ToArray())
                       .ToList();
                }
                return result;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return null;
            }
        }

        public bool UpdateCustomerFeedBack(string accountNumber, string outcome)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("AccountNumber", accountNumber));
            parameters.Add(new SqlParameter("CustomerFeedback", outcome));
            parameters.Add(new SqlParameter("DataStatus", outcome == "Agree" ? "Pending_VHT" : "RenewCancel"));

            using (TicketContext context = new TicketContext())
            {
                int result = context.Database
                    .ExecuteSqlCommand(SqlQueryUpdateFeedBack, parameters.ToArray());
                return result > 0;
            }
        }

        public List<ChipIDData> GetChipIDData(string keyValue)
        {
            List<ChipIDData> result;

            using (TicketContext context = new TicketContext())
            {
                result = context.ChipIDDatas
                    .Where(c => c.IDNumber == keyValue)
                    .ToList();
            }

            return result;
        }

        public List<TicketData> GetTicketData(string keyValue)
        {
            List<TicketData> result;
            KeyValue value = FunctionBase.Deserialize<KeyValue>(keyValue);

            if (value == null)
            {
                return new List<TicketData>();
            }

            using (TicketContext context = new TicketContext())
            {
                result = context.Tickets
                    .Include(i => i.Documents)
                    .Where(c => c.TicketType == value.TicketType &&
                                (c.IDCard == value.TicketValue || c.PhoneNumber == value.TicketValue))
                    .ToList();
            }

            return result;
        }

        public bool UpdateIsDraft(string[] accountNumbers, string extractedMonth, string draftReason)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("ExtractedMonth", extractedMonth));
            parameters.Add(new SqlParameter("DraftReason", draftReason));

            string sql = string.Format(SqlQueryUpdateIsDraft, $"And AccountNumber in ({string.Join(",", accountNumbers)})");
            using (TicketContext context = new TicketContext())
            {
                int result = context.Database
                    .ExecuteSqlCommand(sql, parameters.ToArray());
                return result > 0;
            }
        }
    }
}