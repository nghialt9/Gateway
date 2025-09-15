using ServiceGateway.Core.Providers;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using Plugins.CreditVerificationGateway.Enums;
using ServiceGateway.Core.Enum;
using Plugins.CreditVerificationGateway.Models.ResponseModels;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.RequestModels;
using Oracle.ManagedDataAccess.Client;
using ServiceGateway.Library.Global;

namespace Plugins.CreditVerificationGateway.Providers
{
    public class ODSContext : DataContext
    {
        private ODSContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
        }

        public static ODSContextResponse<CreditBalanceInquiryResponseData> CreditBalanceInquiry(CreditBalanceInquiryRequestData req)
        {
            string query = @"select SYS_DWH_PRD.API_DATA_INTERGRATION_PKG.GET_CREDITBALANCEINQUIRY(i_identifycard => :IdentifyCard, i_phonenumber => :PhoneNumber, i_oldidentifycard => :OldIdentifyCard) from dual";

            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("IdentifyCard", req.IdentifyCard));
            parameters.Add(new OracleParameter("PhoneNumber", req.PhoneNumber));
            parameters.Add(new OracleParameter("OldIdentifyCard", req.OldIdentifyCard));

            using (ODSContext context = new ODSContext())
            {
                DbRawSqlQuery<string> result = context.Database
                        .SqlQuery<string>(query, parameters.ToArray());

                return FunctionBase.Deserialize<ODSContextResponse<CreditBalanceInquiryResponseData>>(result.FirstOrDefault());
            }
        }

        public static ODSContextResponse<InternalDebtGroupCheckData> InternalDebtGroupCheck(InternalDebtGroupCheckRequestData req)
        {
            string query = @"select SYS_DWH_PRD.API_DATA_INTERGRATION_PKG.GET_INTERNALDEBTGROUPCHECK(i_identifycard => :IdentifyCard, i_phonenumber => :PhoneNumber, i_oldidentifycard => :OldIdentifyCard) from dual";

            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("IdentifyCard", req.IdentifyCard));
            parameters.Add(new OracleParameter("PhoneNumber", req.PhoneNumber));
            parameters.Add(new OracleParameter("OldIdentifyCard", req.OldIdentifyCard));

            using (ODSContext context = new ODSContext())
            {
                DbRawSqlQuery<string> result = context.Database
                        .SqlQuery<string>(query, parameters.ToArray());

                return FunctionBase.Deserialize<ODSContextResponse<InternalDebtGroupCheckData>>(result.FirstOrDefault());
            }
        }

        public static ODSContextResponse<DueBalanceInqData> DueBalanceInq(DueBalanceInqRequestData req)
        {
            string query = @"select SYS_DWH_PRD.API_DATA_INTERGRATION_PKG.DUEBALANCEINQ(:IdentifyCard, :PhoneNumber, :OldIdentifyCard) from dual";

            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("IdentifyCard", req.IdentifyCard));
            parameters.Add(new OracleParameter("PhoneNumber", req.PhoneNumber));
            parameters.Add(new OracleParameter("OldIdentifyCard", req.OldIdentifyCard));

            using (ODSContext context = new ODSContext())
            {
                DbRawSqlQuery<string> result = context.Database
                    .SqlQuery<string>(query, parameters.ToArray());

                return FunctionBase.Deserialize<ODSContextResponse<DueBalanceInqData>>(result.FirstOrDefault());
            }
        }
    }
}
