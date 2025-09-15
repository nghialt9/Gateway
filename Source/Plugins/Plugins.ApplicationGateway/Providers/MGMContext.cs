using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class MGMContext : DataContext
    {
        public MGMContext() : base(ConnectionEnum.Application)
        {
        }

        public MGMContext(string connectionName) : base(connectionName)
        {
        }

        public DbSet<MGMLeadData> Leads { get; set; }

        public static List<MGMLeadData> GetProcessLeads(string currentStateCode, string newStateCode, int total = 10)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Total", total));
            parameters.Add(new SqlParameter("CurrentStateCode", currentStateCode));
            parameters.Add(new SqlParameter("NewStateCode", newStateCode));

            List<MGMLeadData> result;
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                result = context.Database
                    .SqlQuery<MGMLeadData>(
                        "SP_MGM_GetProcessLeads @Total, @CurrentStateCode, @NewStateCode",
                        parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<MGMLeadData> GetNotifyLeads(string currentStateCode, string newStateCode, int total = 10)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Total", total));
            parameters.Add(new SqlParameter("CurrentDateTime", FunctionBase.GetDateTimeModify()));
            parameters.Add(new SqlParameter("CurrentStateCode", currentStateCode));
            parameters.Add(new SqlParameter("NewStateCode", newStateCode));

            List<MGMLeadData> result;
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                result = context.Database
                    .SqlQuery<MGMLeadData>(
                        "SP_MGM_GetNotifyLeads @Total, @CurrentDateTime, @CurrentStateCode, @NewStateCode",
                        parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static bool UpdateComplete()
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                context.Database.ExecuteSqlCommand("Execute SP_MGM_UpdateComplete");
            }

            return true;
        }

        public static List<MGMLeadData> GetRemindLeads(string currentStateCode, string newStateCode, int days, int total = 10)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Total", total));
            parameters.Add(new SqlParameter("TotalDays", days));
            parameters.Add(new SqlParameter("CurrentDateTime", FunctionBase.GetDateTimeModify()));
            parameters.Add(new SqlParameter("CurrentStateCode", currentStateCode));
            parameters.Add(new SqlParameter("NewStateCode", newStateCode));

            List<MGMLeadData> result;
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                result = context.Database
                    .SqlQuery<MGMLeadData>(
                        "SP_MGM_GetRemindLeads @Total, @TotalDays, @CurrentDateTime, @CurrentStateCode, @NewStateCode",
                        parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static List<MGMLeadData> GetWarningLeads(string currentStateCode, string newStateCode, int days, int total = 10)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("@Total", total));
            parameters.Add(new SqlParameter("@TotalDays", days));
            parameters.Add(new SqlParameter("@CurrentDateTime", FunctionBase.GetDateTimeModify()));
            parameters.Add(new SqlParameter("@CurrentStateCode", currentStateCode));
            parameters.Add(new SqlParameter("@NewStateCode", newStateCode));

            List<MGMLeadData> result;
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                result = context.Database
                    .SqlQuery<MGMLeadData>(
                        "SP_MGM_GetWarningLeads @Total, @TotalDays, @CurrentDateTime, @CurrentStateCode, @NewStateCode",
                        parameters.ToArray())
                    .ToList();
            }

            return result;
        }

        public static bool UpdateState(MGMLeadData lead, string stateCode)
        {
            using (MGMContext context = new MGMContext())
            {
                MGMLeadData source = context.Leads.FirstOrDefault(item => item.MGMLeadID == lead.MGMLeadID);

                if (source == null)
                {
                    return false;
                }

                source.UserPOSCode = lead.UserPOSCode;
                source.UserSale = lead.UserSale;
                source.UserDSM = lead.UserDSM;
                source.StateCode = stateCode;
                source.DateTimeModify = lead.DateTimeModify;
                source.Remark = lead.Remark;

                context.SaveChanges();
            }

            return true;
        }


        #region MGM2.0
        public DbSet<MGMF0Data> MGMF0s { get; set; }
        public DbSet<MGMF1Data> MGMF1s { get; set; }
		public DbSet<MGMBonus> MGMBonus { get; set; }
		public DbSet<MGMRoundRobinData> MGMRoundRobins { get; set; }

        public static MGMF0Data GetMGMF0ByPhone(
            string phoneNumber)
        {
            using (MGMContext context = new MGMContext())
            {
                return context.MGMF0s
                    .FirstOrDefault(m => m.PhoneNumber == phoneNumber);
            }
        }

        public static MGMF0Data GetMGMF0BonusByPhone(
           string phoneNumber)
        {
            using (MGMContext context = new MGMContext())
            {
                MGMTopF0Data data = (
                    from f in context.MGMF0s
                    join bonus in (from b in context.MGMBonus
                                   group b.BonusAfterTax by b.PhoneNumber into gr
                                   select new
                                   {
                                       PhoneNumber = gr.Key,
                                       Bonus = gr.Sum()
                                   }) on f.PhoneNumber equals bonus.PhoneNumber into tmp
                    from t in tmp.DefaultIfEmpty()
                    where f.PhoneNumber == phoneNumber
                    orderby t.Bonus descending
                    select new MGMTopF0Data
                    {
                        F0 = f,
                        Bonus = t.Bonus
                    })
                    .FirstOrDefault();

                if(data != null)
                {
                    data.F0.MGMBonus = data.Bonus ?? 0;
                    return data.F0;
                }
                return null;
            }
        }


        public static List<MGMF0Data> GetTopMGMF0(int topLimit = 3)
        {
            using (MGMContext context = new MGMContext())
            {
                List<MGMTopF0Data> data = (
                    from f in context.MGMF0s
                    join bonus in (from b in context.MGMBonus
                                   group b.BonusAfterTax by b.PhoneNumber into gr
                                   select new
                                   {
                                       PhoneNumber = gr.Key,
                                       Bonus = gr.Sum()
                                   }) on f.PhoneNumber equals bonus.PhoneNumber into tmp
                    from t in tmp.DefaultIfEmpty()
                    orderby t.Bonus descending
                    select new MGMTopF0Data
                    { 
                        F0 = f,
                        Bonus = t.Bonus
                    })
                    .Take(topLimit)
                    .ToList();

                if(data.Any())
                {
                    data.ForEach(i => i.F0.MGMBonus = i.Bonus ?? 0);
                    return data.Select(s => s.F0).OrderByDescending(o => o.MGMBonus).ToList();
                }
                return new List<MGMF0Data>();
            }
        }

        public static MGMF0Data GetMGMF0MembersByPhone(
            string phoneNumber,
            bool isRegisteredCard = false)
        {
            using (MGMContext context = new MGMContext())
            {
                MGMF0Data mgmF0 = context.MGMF0s
                    .FirstOrDefault(m => m.PhoneNumber == phoneNumber);

                if (mgmF0 != null)
                {
                    List<MGMF1Data> mgmF1s = new List<MGMF1Data>();
                    if (isRegisteredCard)
                    {
                        mgmF1s = context.MGMF1s
                        .Where(m => m.MGMF0ID == mgmF0.MGMF0ID && m.Step == MGMStepEnum.Approved)
                        .OrderByDescending(o => o.DateTimeCreate)
                        .ToList();
                    }
                    else
                    {
                        mgmF1s = context.MGMF1s
                        .Where(m => m.MGMF0ID == mgmF0.MGMF0ID && m.Step != MGMStepEnum.Approved)
                        .OrderByDescending(o => o.DateTimeCreate)
                        .ToList();
                    }

                    mgmF0.MGMMembers = mgmF1s;
                }

                return mgmF0;
            }
        }

        public static bool InsertMGMF0(MGMF0Data data)
        {
            using (MGMContext context = new MGMContext())
            {
                context.MGMF0s.Add(data);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateMGMF0(MGMF0Data data)
        {
            using (MGMContext context = new MGMContext())
            {
                context.Entry(data).State = EntityState.Modified;
                context.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Get F1 by phonenumber
        /// </summary>
        /// <param name="phoneNumber">F1's phonenumber</param>
        /// <returns></returns>
        public static MGMF1Data GetMGMF1(string phoneNumber)
        {
            using (MGMContext context = new MGMContext())
            {
                return context.MGMF1s
                    .Include(m => m.MGMF0Member)
                    .FirstOrDefault(m => m.PhoneNumber == phoneNumber);
            }
        }

        public static bool UpdateMGMF1(MGMF1Data data)
        {
            using (MGMContext context = new MGMContext())
            {
                MGMF1Data source = context.MGMF1s.FirstOrDefault(m => m.MGMF1ID == data.MGMF1ID);
                if (source == null)
                {
                    return false;
                }
                source.Step = data.Step;
                source.CLCAccount = data.CLCAccount;
                source.Reason = data.Reason;
                if(data.DateTimeModify > 0)
                {
                    source.DateTimeModify = data.DateTimeModify;
                }
                context.SaveChanges();
                return true;
            }
        }

        public static List<MGMF1ProcessData> GetMGMProcesses(int currentStep, int total = 10)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Total", total));
            parameters.Add(new SqlParameter("CurrentStep", currentStep));

            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                List<MGMF1ProcessData> mgmProcesses = context.Database
                    .SqlQuery<MGMF1ProcessData>(
                        ScriptGetMGMProcesses,
                        parameters.ToArray())
                    .ToList();
                return mgmProcesses;
            }

        }

        public static List<MGMRoundRobinData> GetMGMRoundRobins()
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                int? currentImport = context.MGMRoundRobins.Max(p => p.ImportID);
                return context.MGMRoundRobins.Where(p => p.ImportID == currentImport).ToList();
            }
        }

        public static bool UpdateMGMRoundRobin(MGMRoundRobinData data)
        {
            using (MGMContext context = new MGMContext())
            {
                MGMRoundRobinData source = context.MGMRoundRobins.FirstOrDefault(m => m.RoundRobinID == data.RoundRobinID);
                if (source == null)
                {
                    return false;
                }

                source.Count = data.Count;
                context.SaveChanges();
                return true;
            }
        }

        public static bool InsertMGMF1(MGMF1Data user)
        {
            using (MGMContext context = new MGMContext())
            {
                context.MGMF1s.Add(user);
                context.SaveChanges();
                return true;
            }
        }

        public static List<MGMF1Data> GetListMGMF1(string phoneNumber)
        {
            using (MGMContext context = new MGMContext())
            {
                return context.MGMF1s
                    .Where(m => m.MGMCode == phoneNumber).ToList();
            }
        }
        #endregion

        #region Scripts
        private static readonly string ScriptGetMGMProcesses =
        @"
            SELECT TOP (@Total) 
                F1.*,
		        F0.CIFNumber as MGMF0CIFNumber,
		        F0.FullName as MGMF0FullName,
		        F0.PhoneNumber as MGMF0PhoneNumber
	        FROM 
		        dbo.MGMF1s as F1 with(nolock)
	        LEFT JOIN
		        dbo.MGMF0s as F0 with(nolock) ON F0.MGMF0ID = F1.MGMF1ID
	        WHERE Step = @CurrentStep
            and replace(replace(replace(convert(varchar, DATEADD(DAY,-3,GETDATE()) ,120),' ',''),'-',''),':','') < F1.DateTimeCreate
	        ORDER BY DateTimeModify
        ";
        #endregion
    }
}