using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.ScheduleGateway.Providers
{
    public class MGMContext : DataContext
    {
        static MGMContext()
        {
            Database.SetInitializer<MGMContext>(null);
        }

        public DbSet<MGMF1Data> MGMF1s { get; set; }

        private MGMContext() : base(ConnectionEnum.Application)
        {
        }

        public static bool SyncApprovedF1(List<LoanApplicationData> listLoanApplicationData)
        {
            using (MGMContext context = new MGMContext())
            {
                List<string> listCustomerPhone = listLoanApplicationData.Select(s => s.PersonalInfo_PhoneNumber).ToList();

                List<MGMF1Data> listF1 = context.MGMF1s
                    .Where(w => listCustomerPhone.Contains(w.PhoneNumber))
                    .ToList();

                if(listF1.Any() == false)
                {
                    return false;
                }

                foreach(MGMF1Data f1 in listF1)
                {
                    LoanApplicationData applicationData = listLoanApplicationData.First(w => w.PersonalInfo_PhoneNumber == f1.PhoneNumber);
                    f1.Step = MGMStepEnum.Approved;
                    f1.ApprovedLimit = Convert.ToInt64((applicationData.ApprovedLimit ?? 0));
                    f1.DateTimeModify = FunctionBase.GetDateTimeModify();
                }

                context.SaveChanges();

                return true;
            }
        }
    }
}
