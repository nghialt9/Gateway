using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.Card;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class PortalModuleContext : DataContext
    {
        private PortalModuleContext() : base(ConnectionEnum.PortalModule)
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<ChipIDData> CUSChipID { get; set; }
        public DbSet<TicketData> Tickets { get; set; }
        public DbSet<InsuranceContractData> InsuranceContractDatas { get; set; }

        public static ChipIDData GetChipIDData(string loanApplicationID)
        {
            ChipIDData chipData = new ChipIDData();
            using (PortalModuleContext context = new PortalModuleContext())
            {
                chipData = context.CUSChipID.OrderByDescending(item => item.Id)
                  .FirstOrDefault(item => item.LoanApplicationID == loanApplicationID);
                return chipData;
            }
        }

        public static ChipIDData GetChipIDDataByMRZ(string idNumber, string dob, string doe, string chipID)
        {
            ChipIDData chipData = new ChipIDData();
            using (PortalModuleContext context = new PortalModuleContext())
            {
                chipData = context.CUSChipID.OrderByDescending(item => item.Id)
                  .FirstOrDefault(item => item.IDNumber == idNumber && item.DateOfBirth == dob && item.DateOfExpiry == doe && item.ChipID == chipID);
                return chipData;
            }
        }

        public static ChipIDData GetPreviousChipIDDataByMRZ(string idNumber, string dob, string doe, string chipID, long id)
        {
            ChipIDData chipData = new ChipIDData();
            using (PortalModuleContext context = new PortalModuleContext())
            {
                chipData = context.CUSChipID.OrderByDescending(item => item.Id)
                                            .FirstOrDefault(item => item.IsVerifyChipRequest == true
                                                                && item.IDNumber == idNumber
                                                                && item.DateOfBirth == dob
                                                                && item.DateOfExpiry == doe
                                                                && item.ChipID == chipID
                                                                && item.Id != id);
                return chipData;
            }
        }

        public static bool UpdateChipIDData(long id, bool isVerifyChip, bool isVerifyChipRequest, long requestedAt, string requestedStatus, string activityID)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                ChipIDData source = context.CUSChipID.FirstOrDefault(item => item.Id == id);
                if (source != null)
                {
                    source.IsVerifyChip = isVerifyChip;
                    source.IsVerifyChipRequest = isVerifyChipRequest;
                    source.RequestedAt = requestedAt;
                    source.RequestedStatus = requestedStatus;
                    source.ActivityID = activityID;
                }
                context.SaveChanges();
            }
            return true;
        }

        public static bool UpdateChipIDDataWithPartner(long id, bool? isVerifyChip, bool? isVerifyChipRequest, long requestedAt, string requestedStatus, string activityID, string partner)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                ChipIDData source = context.CUSChipID.FirstOrDefault(item => item.Id == id);
                if (source != null)
                {
                    source.IsVerifyChip = isVerifyChip ?? false;
                    source.IsVerifyChipRequest = isVerifyChipRequest ?? false;
                    source.RequestedAt = requestedAt;
                    source.RequestedStatus = requestedStatus;
                    source.ActivityID = activityID;
                    source.Partner = partner;
                }
                context.SaveChanges();
            }
            return true;
        }

        public static bool SaveChipIDData(ChipIDData chipData)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                context.CUSChipID.Add(chipData);
                context.SaveChanges();
            }
            return true;
        }

        public static TicketData GetTicket(string cifNumber)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                TicketData source = context.Tickets.AsNoTracking()
                    .FirstOrDefault(m => m.CIFNumber == cifNumber
                                            && m.TicketType == TicketTypeEnum.Activate && m.RequestStatus == TicketTypeEnum.Done);

                return source;
            }
        }

        public static bool SaveInsuranceContractData(InsuranceContractData insuranceContractData)
        {
            using (PortalModuleContext context = new PortalModuleContext())
            {
                InsuranceContractData data =
                    context.InsuranceContractDatas.FirstOrDefault(i =>
                        i.IdentityNumber == insuranceContractData.IdentityNumber);

                if (data != null)
                {
                    switch (insuranceContractData.Mode)
                    {
                        case UpdateModeEnum.UpdateLink:
                            data.LinkRequestSign = insuranceContractData.LinkRequestSign;
                            break;

                        case UpdateModeEnum.UpdateSync:
                            data.IsSigned = insuranceContractData.IsSigned;
                            data.PdfPath = insuranceContractData.PdfPath;
                            data.PdfPathUpload = insuranceContractData.PdfPathUpload;
                            break;

                        case UpdateModeEnum.UpdateContract:
                            data.LoanAmount = insuranceContractData.LoanAmount;
                            data.InsPremium = insuranceContractData.InsPremium;
                            data.InsStartDate = insuranceContractData.InsStartDate;
                            data.InsEndDate = insuranceContractData.InsEndDate;
                            break;
                    }

                    data.ModifiedAt = insuranceContractData.ModifiedAt;
                }
                else
                {
                    context.Entry(insuranceContractData).State = EntityState.Added;
                }

                context.SaveChanges();
            }

            return true;
        }

        private static readonly string ScriptUpdateChipIDData = @"
                    update CUS_ChipIDData
                    set {0}
                    where 1 = 1
                    {1}";

        public static bool UpdateChipIDDataByScript(string requestID, CustomerSyncData customerSyncData)
        {
            try
            {
                string set = $"{nameof(customerSyncData.OCRDataRaw)} = '{customerSyncData.OCRDataRaw}' ";
                // set +=
                string condition = $" and {nameof(customerSyncData.LoanApplicationID)} = '{customerSyncData.LoanApplicationID}'";
                // condition +=
                string sql = string.Format(ScriptUpdateChipIDData, set, condition);

                using (PortalModuleContext context = new PortalModuleContext())
                {
                    context.Database.ExecuteSqlCommand(sql);
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestID, $"{ex.Message} - {ex.InnerException?.Message}");
                return false;
            }

            return true;
        }

        private static readonly string ScriptGetCardRenewalData = @"
            SELECT TOP 1 DataStatus, AccountNumber, CardDeliveryAddress
            FROM CUS_CardRenewal
            WHERE 1=1
            AND CustomerNumber = @customerNumber;";

        public static CardRenewalData GetCardRenewalData(string requestID, string customerNumber)
        {
            CardRenewalData cardData;
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("@customerNumber", customerNumber));
            try
            {
                using (PortalModuleContext context = new PortalModuleContext())
                {
                    cardData = context.Database.SqlQuery<CardRenewalData>(ScriptGetCardRenewalData, parameters.ToArray()).FirstOrDefault();
                }
                return cardData;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(requestID, $"Error retrieving card renewal data for AccountNumber: {customerNumber} -  {ex.Message} - {ex.InnerException?.Message}");
                return new CardRenewalData();
            }
        }

        public static bool UpdateCardDeliveryAddress(string customerNumber, string cardDeliveryAddress, string customerFeedback, out string extractedMonth)
        {
            extractedMonth = string.Empty;
            string sql = @"
                UPDATE CUS_CardRenewal
                SET CardDeliveryAddress = @CardDeliveryAddress,
                    CustomerFeedback = @CustomerFeedback
                    OUTPUT INSERTED.ExtractedMonth
                WHERE CustomerNumber = @CustomerNumber
                    AND DataStatus = 'Pending_DVKH'"
            ;

            using (PortalModuleContext context = new PortalModuleContext())
            {
                object[] parameters = {
                    new SqlParameter("CardDeliveryAddress", cardDeliveryAddress),
                    new SqlParameter("CustomerNumber", customerNumber),
                    new SqlParameter("CustomerFeedback", customerFeedback ?? "Agree"),
                };

                try
                {
                    List<string> result = context.Database.SqlQuery<string>(sql, parameters).ToList();
                    if (result.Count > 0)
                    {
                        extractedMonth = result[0]; // First updated row's ExtractedMonth
                        return true; // Indicates success
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    LogController.LogError($"Error updating card delivery address: {ex.Message}");
                    return false;
                }
            }
        }
    }
}