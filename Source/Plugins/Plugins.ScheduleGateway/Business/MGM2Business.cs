using Plugins.ScheduleGateway.Models;
using Plugins.ScheduleGateway.Providers;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;

namespace Plugins.ScheduleGateway.Business
{
    public static class MGM2Business
    {
        public static bool SyncApprovedF1(List<LoanApplicationData> listLoanApplicationData)
        {
            try
            {
                return MGMContext.SyncApprovedF1(listLoanApplicationData);
            }
            catch(Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }
    }
}
