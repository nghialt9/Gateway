using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.CMSGateway.Providers
{
    public class CustomerContext : DataContext
    {
        public CustomerContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
        }

        public CustomerContext(string connectionName) : base(connectionName, DataProviderEnum.Oracle)
        {
        }

        public static readonly string SqlQueryCustomer =
            @"
                select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_CUSTOMER_FNC(:PhoneNumber,:CIFNumber,:AccountNumber,:IdentityNumber))
            ";

        public static readonly string SqlQueryAddress =
            @"
                select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_CUST_ADDR_FNC(:CIFNumber))
            ";

        public static CustomerData GetCustomerByPhoneNumber(string phoneNumber, bool isProd)
        {
            CustomerData customer;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", phoneNumber));
            parameters.Add(new OracleParameter("CIFNumber", ""));
            parameters.Add(new OracleParameter("AccountNumber", ""));
            parameters.Add(new OracleParameter("IdentityNumber", ""));
            
            using (CustomerContext provider = isProd ? new CustomerContext(ConnectionEnum.DatabaseODSProd) : new CustomerContext())
            {
                customer = provider.Database
                    .SqlQuery<CustomerData>(SqlQueryCustomer, parameters.ToArray())
                    .FirstOrDefault();

                if(customer == null)
                {
                    return null;
                }
                List<object> items = new List<object>();
                items.Add(new OracleParameter("CIFNumber", customer.CIFNumber));
                customer.AddressInfo = provider.Database
                    .SqlQuery<AddressInfo>(SqlQueryAddress, items.ToArray())
                    .ToList();
            }
            return customer;
        }

        public static CustomerData GetCustomerByCIFNumber(string cifNumber)
        {
            CustomerData customer;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", ""));
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));
            parameters.Add(new OracleParameter("AccountNumber", ""));
            parameters.Add(new OracleParameter("IdentityNumber", ""));

            using (CustomerContext provider = new CustomerContext())
            {
                customer = provider.Database
                    .SqlQuery<CustomerData>(SqlQueryCustomer, parameters.ToArray())
                    .FirstOrDefault();
            }

            return customer;
        }

        public static CustomerData GetCustomerByAccountNumber(string accountNumber)
        {
            CustomerData customer;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", ""));
            parameters.Add(new OracleParameter("CIFNumber", ""));
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));
            parameters.Add(new OracleParameter("IdentityNumber", ""));

            using (CustomerContext provider = new CustomerContext())
            {
                customer = provider.Database
                    .SqlQuery<CustomerData>(SqlQueryCustomer, parameters.ToArray())
                    .FirstOrDefault();
            }

            return customer;
        }

        public static CustomerData GetCustomerByIdentityNumber(string identityNumber)
        {
            CustomerData customer;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", ""));
            parameters.Add(new OracleParameter("CIFNumber", ""));
            parameters.Add(new OracleParameter("AccountNumber", ""));
            parameters.Add(new OracleParameter("IdentityNumber", identityNumber));

            using (CustomerContext provider = new CustomerContext())
            {
                customer = provider.Database
                    .SqlQuery<CustomerData>(SqlQueryCustomer, parameters.ToArray())
                    .FirstOrDefault();
            }

            return customer;
        }

        private const string SqlGetCustomerUpdateInfo = @"
				select sys_dwh_prd.get_customer_info_2_update_func(:CIFNumber) from dual";

        public static CustomerUpdateInfoQueryData GetCustomerUpdateInfo(string cifNumber)
        {
            string result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));

            using (CustomerContext provider = new CustomerContext())
            {
                result = provider.Database
                    .SqlQuery<string>(SqlGetCustomerUpdateInfo, parameters.ToArray())
                    .FirstOrDefault();
            }
            CustomerUpdateInfoQueryData customerInfo = FunctionBase.Deserialize<CustomerUpdateInfoQueryData>(result);
            if (customerInfo != null && customerInfo.FullName != null)
            {
                return customerInfo;
            }
            LogController.LogInfo($"GetCustomerUpdateInfo of CIF {cifNumber} error: {result}");
            return null;
        }

        public static List<CustomerData> GetListCustomerByCIFNumber(string cifNumber)
        {
            //CustomerData customer;
            List<CustomerData> customers;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", ""));
            parameters.Add(new OracleParameter("CIFNumber", cifNumber));
            parameters.Add(new OracleParameter("AccountNumber", ""));
            parameters.Add(new OracleParameter("IdentityNumber", ""));

            using (CustomerContext provider = new CustomerContext())
            {
                customers = provider.Database
                    .SqlQuery<CustomerData>(SqlQueryCustomer, parameters.ToArray()).ToList();
            }

            return customers;
        }

        private const string SqlGetUpdatePaymentPlan = @"
            BEGIN
                dpp_api_pkg.update_orders_dpp(i_request_id => :OrderId, i_account_number => :AccountNumber, io_result => :Result);
            END;";

        public static bool UpdatePaymentPlanDPP(string requestId, string orderId, string accountNumber, out List<PaymentPlanData> planDatas)
        {
            planDatas = null;
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("OrderId", orderId));
                parameters.Add(new OracleParameter("AccountNumber", accountNumber));
                OracleParameter resultParam = new OracleParameter("Result", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 32767 };
                parameters.Add(resultParam);

                using (CustomerContext context = new CustomerContext(ConnectionEnum.CMSBO))
                {
                    context.Database
                        .ExecuteSqlCommand(SqlGetUpdatePaymentPlan, parameters.ToArray());
                    string resultJson = resultParam.Value?.ToString();
                    LogController.LogTrace(requestId, resultJson, ServiceGateway.Model.Enum.ContentEnum.Text, "Response from CMS func: dpp_api_pkg.update_orders_dpp");
                    ODSRsponse<List<PaymentPlanData>> odsRsponse = FunctionBase.Deserialize<ODSRsponse<List<PaymentPlanData>>>(resultJson);
                    planDatas = odsRsponse?.Data;

                    return odsRsponse?.Code == 200;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private const string SqlGetCheckAccount = @"
            select user_api_account_pkg.check_account_exists(i_account_number => :AccountNumber) from dual";

        public static bool IsExistAccount(string requestId, string accountNumber)
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("AccountNumber", accountNumber));

                using (CustomerContext context = new CustomerContext(ConnectionEnum.CMSBO))
                {
                    bool resultJson = context.Database
                        .SqlQuery<bool>(SqlGetCheckAccount, parameters.ToArray()).FirstOrDefault();

                    return resultJson;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private const string SqlGetCheckPaymentStatus = @"
            select acc_api_payment_pkg.check_payment_status(i_request_id => :OrderId, i_sub_request_id => :SubOrderId) from dual";

        public static bool IsPayment(string orderId, string subOrderId)
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("OrderId", orderId));
                parameters.Add(new OracleParameter("SubOrderId", subOrderId));

                using (CustomerContext context = new CustomerContext(ConnectionEnum.CMSBO))
                {
                    bool resultJson = context.Database
                        .SqlQuery<bool>(SqlGetCheckPaymentStatus, parameters.ToArray()).FirstOrDefault();

                    return resultJson;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private const string SqlGetDppInfo = @"
            BEGIN
                dpp_api_pkg.apply_debt_adjustment(i_dpp_id => :DppId, o_result => :Result);
            END;";

        public static bool GetDppInfo(string requestId, string dppId, out DppInfo dppInfo)
        {
            dppInfo = null;
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("DppId", dppId));
                OracleParameter resultParam = new OracleParameter("Result", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 32767 };
                parameters.Add(resultParam);

                using (CustomerContext context = new CustomerContext(ConnectionEnum.CMSBO))
                {
                    context.Database
                        .ExecuteSqlCommand(SqlGetDppInfo, parameters.ToArray());
                    string resultJson = resultParam.Value?.ToString();
                    LogController.LogTrace(requestId, resultJson, ServiceGateway.Model.Enum.ContentEnum.Text, "Response from CMS func: dpp_api_pkg.apply_debt_adjustment");
                    dppInfo = FunctionBase.Deserialize<DppInfo>(resultJson);

                    return dppInfo != null;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private const string SqlGetDppId = @"
            BEGIN
                dpp_api_pkg.get_dpp_id(i_operation_id => :OperationId, o_dpp_id => :Result);
            END;";

        public static bool GetDppId(string requestId, string operationId, out string dppId)
        {
            dppId = null;
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new OracleParameter("OperationId", operationId));
                OracleParameter resultParam = new OracleParameter("Result", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 50 };
                parameters.Add(resultParam);

                using (CustomerContext context = new CustomerContext(ConnectionEnum.CMSBO))
                {
                    context.Database
                        .ExecuteSqlCommand(SqlGetDppId, parameters.ToArray());
                    dppId = resultParam.Value?.ToString();
                    LogController.LogTrace(requestId, dppId, ServiceGateway.Model.Enum.ContentEnum.Text, "Response from CMS func: dpp_api_pkg.get_dpp_id");

                    return dppId != null;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }
    }
}