using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.EContractGateway.Providers
{
    public class EContractContext : DataContext
    {
        private const string ScriptQueryNewCustomers = @"
            SELECT 
                CIFNumber 
            FROM (
	            VALUES ('{0}')
            ) 
            AS Cards(CIFNumber)
            WHERE 
                Cards.CIFNumber NOT IN (
	                SELECT 
                        CIFNumber 
                    FROM 
                        EContractGateway.dbo.EContracts With(NoLock)
                    WHERE 
                        IsDelete != 1
                    AND CIFNumber Is Not Null
                    AND DateTimeCreate >= @DateTimeFrom
            )";

        public EContractContext() : base(ConnectionEnum.EContract)
        {
        }

        public DbSet<CustomerData> Customers { get; set; }
        public DbSet<EContractData> EContracts { get; set; }
        public DbSet<EFormData> EForms { get; set; }
        public DbSet<CustomerDeviceData> Devices { get; set; }

        #region Customers
        public static List<string> FindNewCustomers(List<string> listCustomers)
        {
            List<string> result = new List<string>();
            if (listCustomers.Count == 0)
            {
                return result;
            }

            long yesterday = long.Parse(DateTime.Now.AddDays(-1).FormatDateTime());
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("DateTimeFrom", yesterday));

            using (EContractContext context = new EContractContext())
            {
                string sql = string.Format(
                    ScriptQueryNewCustomers,
                    string.Join("'), ('", listCustomers));

                return context.Database
                    .SqlQuery<string>(sql, parameters.ToArray())
                    .ToList();
            }
        }
        public static Dictionary<string, string> FindNewCustomers(Dictionary<string, string> listCustomer)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            if (listCustomer.Count == 0)
            {
                return result;
            }

            long yesterday = long.Parse(DateTime.Now.AddDays(-1).FormatDateTime());

            // listCustomer: { key: CifNumber, value: CardType }
            foreach (var customer in listCustomer)
            {
                string resultQuery;
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("DateTimeFrom", yesterday));

                using (EContractContext context = new EContractContext())
                {
                    string sql = string.Format(
                        ScriptQueryNewCustomers,
                        string.Join("'), ('", customer.Key));

                    resultQuery = context.Database
                        .SqlQuery<string>(sql, parameters.ToArray())
                        .FirstOrDefault();

                    if (resultQuery != null)
                    {
                        result.Add(customer.Key, customer.Value);
                    }
                }
            }
            return result;

        }

        public static bool InsertOrUpdateCustomer(CustomerData customer)
        {
            using (EContractContext context = new EContractContext())
            {
                CustomerData source = context.Customers
                    .FirstOrDefault(item => item.CIFNumber == customer.CIFNumber);

                if (source == null)
                {
                    context.Customers.Add(customer);
                }
                else
                {
                    // Re-update customer info in case customer update
                    source.AccountNumber = customer.AccountNumber;
                    source.ApplicationNumber = customer.ApplicationNumber;
                    source.FullName = customer.FullName;
                    source.IdentityNumber = customer.IdentityNumber;
                    source.PhoneNumber = customer.PhoneNumber;
                    source.Email = customer.Email;
                    source.CardType = customer.CardType;
                    source.CardMark = customer.CardMark;
                    source.SaleConsultant = customer.SaleConsultant;

                    source.IsSignEForm = source.IsSignEForm || customer.IsSignEForm;
                    source.IsSignEContract = customer.IsSignEContract;

                    source.IsSignEFormDisbursement = source.IsSignEFormDisbursement || customer.IsSignEFormDisbursement;
                    source.IsSignEContractDisbursement = customer.IsSignEContractDisbursement;
                }

                context.SaveChanges();
                return true;
            }
        }

        public static CustomerData QueryCustomer(string cifNumber, string loanType)
        {
            using (EContractContext context = new EContractContext())
            {
                CustomerData customer = context.Customers
                    .Include(item => item.Devices)
                    .FirstOrDefault(item => item.CIFNumber == cifNumber);

                if (customer != null)
                {
                    var eContract = context.EContracts
                        //.OrderBy(item => item.EContractID)
                        .Where(item =>
                            item.CIFNumber == cifNumber &&
                            item.IsDelete == false);

                    var eForm = context.EForms
                        .Where(item => item.CIFNumber == cifNumber);

                    if (!FunctionBase.IsNullOrWhiteSpace(loanType))
                    {
                        eContract = eContract.Where(item => item.LoanType == loanType);
                    }
                    else if (eContract.Count() > 1)
                    {
                        eContract = eContract.OrderByDescending(item => item.EContractID);
                    }
                    customer.EContract = eContract.FirstOrDefault();
                    customer.EForm = eForm.FirstOrDefault();
                }

                return customer;
            }
        }
        #endregion

        #region EContract

        public static EContractData QueryEContract(string cifNumber, string loanType)
        {
            EContractData result;
            using (EContractContext context = new EContractContext())
            {
                var eContract = context.EContracts
                    .Where(item =>
                        item.CIFNumber == cifNumber &&
                        item.IsDelete == false);

                if (!FunctionBase.IsNullOrWhiteSpace(loanType))
                {
                    eContract = eContract.Where(item => item.LoanType == loanType);
                }

                result = eContract.FirstOrDefault();
            }

            return result;
        }

        public static bool InsertEContract(EContractData eContract)
        {
            using (EContractContext context = new EContractContext())
            {
                context.EContracts.Add(eContract);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateEContract(EContractData eContract)
        {
            using (EContractContext context = new EContractContext())
            {
                EContractData source = context.EContracts
                    .FirstOrDefault(item => item.EContractID == eContract.EContractID);

                if (source == null)
                {
                    return false;
                }

                long now = FunctionBase.GetDateTimeModify();
                source.State = eContract.State;

                source.FileUrl = eContract.FileUrl;
                source.ListImagePreviewUrl = eContract.ListImagePreviewUrl;
                source.EContractFilePreview = eContract.EContractFilePreview;
                source.EContractImagePreview = eContract.EContractImagePreview;

                source.EContractCode = eContract.EContractCode ?? source.EContractCode; // If new upcoming data empty code, then use old one code
                source.EContractStatus = eContract.EContractStatus;
                source.EContractStatusName = eContract.EContractStatusName;
                source.EContractBatchCode = source.EContractBatchCode ?? eContract.EContractBatchCode; // Only save first not empty value
                source.EContractBatch3rdID = source.EContractBatch3rdID ?? eContract.EContractBatch3rdID; // Only save first not empty value
                source.SignExpireDateTime = eContract.SignExpireDateTime;

                source.LastReason = eContract.Status == ActionEnum.Reject ||
                                    eContract.EContractStatus == DocumentStatusEnum.Cancel
                    ? eContract.LastReason
                    : null;

                source.SignatureURL = eContract.SignatureURL ?? source.SignatureURL;
                source.Status = eContract.Status;
                source.Step = eContract.Step;
                source.IsDelete = eContract.IsDelete;
                source.DateTimeModify = now;

                // Add details
                foreach (EContractDetailData record in eContract.Records)
                {
                    record.DateTimeCreate = now;
                    record.DateTimeModify = now;
                    source.Records.Add(record);
                }

                context.SaveChanges();
                eContract.Records.Clear();
                return true;
            }
        }

        #region Disbursement
        public static EContractData QueryEContractForDisbursement(string cifNumber, string workflowCode)
        {
            EContractData result;
            using (EContractContext context = new EContractContext())
            {
                result = context.EContracts
                    .FirstOrDefault(item =>
                        item.CIFNumber == cifNumber &&
                        item.WorkFlowCode == workflowCode &&
                        item.Step != StepEnum.EContractRejectSign &&
                        item.IsDelete == false);

            }

            return result;
        }
        #endregion

        #endregion

        #region EForm

        public static EFormData QueryEForm(string cifNumber)
        {
            using (EContractContext context = new EContractContext())
            {
                return context.EForms
                    .FirstOrDefault(item => item.CIFNumber == cifNumber);
            }
        }

        public static bool InsertEForm(EFormData eForm)
        {
            using (EContractContext context = new EContractContext())
            {
                context.EForms.Add(eForm);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateEForm(EFormData eForm)
        {
            using (EContractContext context = new EContractContext())
            {
                EFormData source = context.EForms
                    .FirstOrDefault(item => item.EFormID == eForm.EFormID);

                if (source == null)
                {
                    return false;
                }

                long now = FunctionBase.GetDateTimeModify();

                source.EFormType = eForm.EFormType;
                source.EFormCode = eForm.EFormCode;
                source.FileUrl = eForm.FileUrl;
                source.ListImagePreviewUrl = eForm.ListImagePreviewUrl;
                source.EFormFilePreview = eForm.EFormFilePreview;
                source.EFormImagePreview = eForm.EFormImagePreview;

                source.Consent = eForm.Consent;
                source.EFormStatus = eForm.EFormStatus;
                source.DateTimeModify = now;

                // Add new detail
                foreach (EFormDetailData record in eForm.Records)
                {
                    record.DateTimeCreate = now;
                    record.DateTimeModify = now;
                    source.Records.Add(record);
                }

                context.SaveChanges();
                eForm.Records.Clear();
                return true;
            }
        }
        #endregion

        #region Device

        public static bool InsertDevice(CustomerDeviceData device)
        {
            using (EContractContext context = new EContractContext())
            {
                context.Devices.Add(device);
                context.SaveChanges();
                return true;
            }
        }

        #endregion

    }
}