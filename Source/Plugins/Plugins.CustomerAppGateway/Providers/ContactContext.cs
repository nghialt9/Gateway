using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.CustomerAppGateway.Providers
{
    public class ContactContext : DataContext
    {
        protected ContactContext() : base(ConnectionEnum.PortalModule)
        {
        }

        public DbSet<ContactData> Contacts { get; set; }

        public DbSet<ChipIDData> ChipIDData { get; set; }

        public static bool SaveChipIDData(ChipIDData chipData)
        {
            using (ContactContext context = new ContactContext())
            {
                context.ChipIDData.Add(chipData);
                context.SaveChanges();
            }
            return true;
        }

        public static ChipIDData GetChipIDData(string idNumber)
        {
            using (ContactContext context = new ContactContext())
            {
                ChipIDData chipData = context.ChipIDData
                    .OrderByDescending(item => item.Id)
                   .Where(item => item.IDNumber == idNumber)
                   .FirstOrDefault();
                return chipData;
            }
        }

        public static ChipIDData GetChipIDDataHasLoanID(int customerID)
        {
            using (ContactContext context = new ContactContext())
            {
                ChipIDData chipData = context.ChipIDData
                               .Where(t => t.AccountID == customerID)
                               .OrderByDescending(t => t.Id)
                              .FirstOrDefault();
                return chipData;
            }
        }

        public static bool UpdateLoanApplicationIDToChipIDData(string loanApplicationID, int accountID)
        {
            using (ContactContext context = new ContactContext())
            {
                ChipIDData chipData = context.ChipIDData
                    .OrderByDescending(item => item.Id)
                   .Where(item => item.AccountID == accountID && item.LoanApplicationID == null)
                   .FirstOrDefault();

                if (chipData == null)
                {
                    return false;
                }
                chipData.LoanApplicationID = loanApplicationID;
                chipData.UpdatedAt = FunctionBase.ConvertToLong(DateTime.Now.FormatDateTime());
                context.SaveChanges();
            }
            return true;
        }


        private static readonly string ScriptInsertContacts = @"
                DECLARE @Contact AS TABLE(ContactId bigint);
                INSERT INTO [dbo].[CUS_Contacts] 
                (
                    [PhoneNumber], 
                    [ContactIdentifier], 
                    [DateTimeCreate],
                    [DateTimeModify]
                )
                OUTPUT inserted.ContactId INTO @Contact
                VALUES {0}
                SELECT ContactId from @Contact";

        private static readonly string ScriptInsertContactPhones = @"
                INSERT INTO [dbo].[CUS_ContactPhones]
                (
                    [ContactId],
                    [DisplayName],
                    [GivenName],
                    [MiddleName],
                    [PrefixName],
                    [SuffixName],
                    [FamilyName],
                    [CompanyName],
                    [JobTitle],
                    [PhoneNumber],
                    [PhoneType],
                    [DateTimeCreate],
                    [DateTimeModify]
                )
                VALUES {0}";
        private static readonly string ScriptQueryContacts = @"
                SELECT * FROM [dbo].[CUS_Contacts] a WHERE a.PhoneNumber=@PhoneNumber";

        private static readonly string ScriptQueryContactPhones = @"
                SELECT a.PhoneNumber FROM [dbo].[CUS_ContactPhones] a WHERE a.ContactId=@ContactId";
        public static bool SaveContacts(long dateCreate, string phoneNumber, ContactData contactData, out long contactId)
        {
            try
            {
                string value = "('{0}', '{1}', {2}, {3})";

                string script = string.Format(value, phoneNumber, contactData.ContactIdentifier, dateCreate, 0);

                string sql = string.Format(ScriptInsertContacts, string.Join(",", script));

                using (ContactContext context = new ContactContext())
                {
                    ContactData res = context.Database.SqlQuery<ContactData>(ScriptQueryContacts, new SqlParameter("PhoneNumber", phoneNumber)).FirstOrDefault();
                    if (res != null)
                    {
                        LogController.LogError("PhoneNumber already exists");
                        contactId = res.ContactId;
                        return false;
                    }

                    contactId = context.Database.SqlQuery<long>(sql).SingleOrDefault();
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Insert data to Contacts error:" + exception);
                contactId = 0;
                return false;
            }
        }

        public static bool GetContactPhones(long contactId, out List<string> phoneNumbers)
        {
            try
            {
                using (ContactContext context = new ContactContext())
                {
                    phoneNumbers = context.Database.SqlQuery<string>(ScriptQueryContactPhones, new SqlParameter("ContactId", contactId)).ToList();
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Get data ContactPhones error:" + exception);
                phoneNumbers = null;
                return false;
            }
        }

        public static bool SaveContactPhones(long dateCreate, long contactId, List<ContactPhoneData> datas)
        {
            try
            {
                string value = "({0}, N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', '{9}', N'{10}', {11}, {12})";
                List<string> script = new List<string>();
                foreach (var item in datas)
                {
                    string store = string.Format(
                        value, contactId,
                        item.DisplayName.Replace("'", ""), item.GivenName.Replace("'", ""),
                        item.MiddleName.Replace("'", ""), item.PrefixName.Replace("'", ""),
                        item.SuffixName.Replace("'", ""), item.FamilyName.Replace("'", ""),
                        item.CompanyName.Replace("'", ""), item.JobTitle.Replace("'", ""),
                        item.PhoneNumber, item.PhoneType,
                        dateCreate, 0
                        );

                    script.Add(store);
                }
                if (!script.Any())
                {
                    LogController.LogError("No data to add table ContactPhones");
                    return false;
                }
                using (ContactContext context = new ContactContext())
                {
                    Next:
                    string scriptSql;
                    if (script.Count() > 1000)
                    {
                        List<string> lst = new List<string>();
                        lst = script.GetRange(0, 1000);
                        scriptSql = string.Format(ScriptInsertContactPhones, string.Join(",", lst));

                        context.Database.ExecuteSqlCommand(scriptSql);
                        script.RemoveRange(0, 1000);
                        goto Next;
                    }

                    if (script.Any())
                    {
                        scriptSql = string.Format(ScriptInsertContactPhones, string.Join(",", script));
                        context.Database.ExecuteSqlCommand(scriptSql);
                    }

                    return true;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Insert data to ContactPhones error:" + exception);
                return false;
            }
        }
    }
}
