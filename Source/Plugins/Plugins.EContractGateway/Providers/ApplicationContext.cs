using System.Collections.Generic;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Providers;

namespace Plugins.EContractGateway.Providers
{
    public class ApplicationContext : DataContext
    {
        static ApplicationContext()
        {
        }

        private ApplicationContext() : base(ConnectionEnum.ODS, DataProviderEnum.Oracle)
        {
        }

        private static readonly string ScriptQueryCustomerContract = @"
            select * from table(SYS_DWH_PRD.EXT_ECONTRACTGW_CUST_CONTACT_FNC(:CIFNumber, :AccountNumber))
           ";

        private static readonly string ScriptQueryCustomerContractFasmo = @"
            select * from table(SYS_DWH_PRD.EXT_ECONTRACTGW_CUST_FASMO_CONTACT_FNC(:CIFNumber))
           ";

        private static readonly string ScriptQueryCustomerReferences = @"
            select * from table(SYS_DWH_PRD.EXT_ECONTRACTGW_CUSTREF_FNC(:CIFNumber))
           ";

        public static ApplicationData QueryApplication(string cifNumber, string accountNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));

            ApplicationData result;
            using (ApplicationContext context = new ApplicationContext())
            {
               result = context.Database
                    .SqlQuery<ApplicationData>(ScriptQueryCustomerContract, parameters.ToArray())
                    .FirstOrDefault();
            }

            if (result != null)
            {
                result.References = QueryReferences(cifNumber);
            }

            return result;
        }

        public static ApplicationData QueryApplicationFasmo(string cifNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));

            ApplicationData result;
            using (ApplicationContext context = new ApplicationContext())
            {
                result = context.Database
                     .SqlQuery<ApplicationData>(ScriptQueryCustomerContractFasmo, parameters.ToArray())
                     .FirstOrDefault();
            }

            if (result != null)
            {
                result.References = QueryReferences(cifNumber);
            }

            return result;
        }

        public static List<ApplicationReferenceData> QueryReferences(string cifNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));

            using (ApplicationContext context = new ApplicationContext())
            {
                return context.Database
                    .SqlQuery<ApplicationReferenceData>(ScriptQueryCustomerReferences, parameters.ToArray())
                    .ToList();
            }
        }
    }
}