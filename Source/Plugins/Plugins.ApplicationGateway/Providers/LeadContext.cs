using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class LeadContext : DataContext
    {
        private LeadContext() : base(ConnectionEnum.Application)
        {
        }

        public DbSet<LeadFileData> Files { get; set; }
        public DbSet<LeadFileRecordData> Records { get; set; }

        public static bool Insert(LeadFileData file)
        {
            using (LeadContext context = new LeadContext())
            {
                context.Files.Add(file);
                context.SaveChanges();
            }

            return true;
        }

        public static List<LeadFileRecordData> SelectTop(string stageCode, int total = 10)
        {
            List<LeadFileRecordData> result;

            using (LeadContext context = new LeadContext())
            {
                result = context.Records
                    .Where(item => item.StateCode == stageCode)
                    .Take(total)
                    .ToList();
            }

            return result;
        }

        public static bool UpdateState(LeadFileRecordData lead, string stateCode)
        {
            using (LeadContext context = new LeadContext())
            {
                LeadFileRecordData source = context.Records
                    .FirstOrDefault(item => item.RecordID == lead.RecordID);

                if (source == null)
                {
                    return false;
                }

                source.ResponseCode = lead.ResponseCode;
                source.ResponseDateTime = lead.ResponseDateTime;
                source.ResponseDescription = lead.ResponseDescription;
                source.StateCode = stateCode;

                source.ApplicationNumber = lead.ApplicationNumber;
                source.CustomerNumber = lead.CustomerNumber;
                source.PCBResult = lead.PCBResult;

                source.SchemeCode = lead.SchemeCode;
                source.ApproveLimit = lead.ApproveLimit;
                source.ScoreValue = lead.ScoreValue;
                source.ScoreCategory = lead.ScoreCategory;

                source.CardEndNumber = lead.CardEndNumber;
                source.AccountNumber = lead.AccountNumber;

                source.IsHasApplication = lead.IsHasApplication;
                source.IsHasPCBResult = lead.IsHasPCBResult;
                source.IsHasScore = lead.IsHasScore;
                source.IsHasCard = lead.IsHasCard;

                context.SaveChanges();
            }

            return true;
        }

        public static bool UpdateExportState(List<LeadFileRecordData> leads)
        {
            List<long> listUpdate = leads.Select(item => item.RecordID).ToList();

            using (LeadContext context = new LeadContext())
            {
                List<LeadFileRecordData> sources = context.Records
                    .Where(item => listUpdate.Contains(item.RecordID))
                    .ToList();

                if (sources.Count == 0)
                {
                    return false;
                }

                long dateTimeExport = FunctionBase.GetDateTimeModify();
                foreach (LeadFileRecordData source in sources)
                {
                    source.IsExport = true;
                    source.DateTimeExport = dateTimeExport;
                }

                context.SaveChanges();
            }

            return true;
        }

        public static List<LeadFileRecordData> GetAllRecords()
        {
            List<string> states = new List<string>
            {
                LeadStateEnum.Bad,
                LeadStateEnum.Failure,
                LeadStateEnum.Done
            };

            using (LeadContext context = new LeadContext())
            {
                return context.Records
                    .Where(item =>
                        states.Contains(item.StateCode) &&
                        item.IsExport == false)
                    .ToList();
            }
        }

        public static List<LeadFileRecordData> GetTotalRecords(DateTime queryDateTime)
        {
            int dateTime = int.Parse(queryDateTime.ToString(PatternEnum.Date));
            long dateTimeFrom = long.Parse(dateTime + "000000");
            long dateTimeTo = long.Parse(dateTime + "235959");

            List<string> states = new List<string>
            {
                LeadStateEnum.Failure,
                LeadStateEnum.Done
            };

            using (LeadContext context = new LeadContext())
            {
                return context.Records
                    .Where(item =>
                        states.Contains(item.StateCode) &&
                        item.ResponseDateTime >= dateTimeFrom &&
                        item.ResponseDateTime <= dateTimeTo &&
                        item.IsExport == false)
                    .ToList();
            }
        }

        public static bool IsDuplicate(string identityNumber, string phoneNumber, out long importDate)
        {
            using (LeadContext context = new LeadContext())
            {
                LeadFileRecordData source = context.Records
                    .FirstOrDefault(item =>
                        item.StateCode != LeadStateEnum.Bad &&
                        (
                            item.IdentityNumber == identityNumber ||
                            item.PhoneNumber == phoneNumber
                        )
                    );

                importDate = source?.ResponseDateTime ?? 0;
                return source != null;
            }
        }
    }
}