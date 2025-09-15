using Plugins.ESBGateway.Enum;
using ServiceGateway.Core.Providers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ESBGateway.Providers
{
    public class LoanApplicationContext : DataContext
    {
        private LoanApplicationContext() : base(ConnectionEnum.VCAS)
        {
        }

        private const string SqlQueryLoanApplication = @"SELECT Source
                        FROM dbo.LoanApplication where SubmittedApplicationNumber = @SubmittedApplicationNumber";

        public static int? QueryLoanApplication(string applicationNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("SubmittedApplicationNumber", applicationNumber));

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                int? result = context.Database
                    .SqlQuery<int?>(SqlQueryLoanApplication, parameters.ToArray())
                    .FirstOrDefault();
                return result;
            }
        }
    }
}
