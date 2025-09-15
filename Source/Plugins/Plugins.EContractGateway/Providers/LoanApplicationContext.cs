using Plugins.EContractGateway.Enum;
using ServiceGateway.Core.Providers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using ServiceGateway.Log.Controllers;
using Plugins.EContractGateway.Models;

namespace Plugins.EContractGateway.Providers
{
    public class LoanApplicationContext : DataContext
    {
        private LoanApplicationContext() : base(ConnectionEnum.VCAS)
        {
        }

        private const string SqlQueryLoanApplication = @"
                        SELECT 
                            Source,
                            LoanDuration,
                            PersonalInfo_OldIdentityCardNumber as OldIdentityNumber,
                            PreviousSource
                        FROM dbo.LoanApplication 
                        WHERE SubmittedApplicationNumber = @SubmittedApplicationNumber";

        public static LoanApplicationData QueryLoanApplication(string applicationNumber)
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("SubmittedApplicationNumber", applicationNumber));

                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    LoanApplicationData result = context.Database
                        .SqlQuery<LoanApplicationData>(SqlQueryLoanApplication, parameters.ToArray())
                        .FirstOrDefault();

                    return result;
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
