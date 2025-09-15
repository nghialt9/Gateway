using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Providers
{
    public class MGMContext : DataContext
    {
        public MGMContext() : base(ConnectionEnum.VietCreditApp)
        {
        }

        public MGMContext(string connectionName) : base(connectionName)
        {
        }

        public DbSet<MGMPostData> Posts { get; set; }
        public DbSet<MGMBankData> Banks { get; set; }

        public static bool InsertCommission(MGMCommissionRequestData commission)
        {
            using (MGMContext context = new MGMContext())
            {
                if (commission.CommissionType == MGMCommissionTypeEnum.Bank)
                {
                    MGMBankData source = context.Banks.FirstOrDefault(e => e.PhoneNumber == commission.PhoneNumber);
                    if (source != null)
                    {
                        source.ProvinceEn = commission.Bank.ProvinceEn;
                        source.BankName = commission.Bank.BankName;
                        source.BranchName = commission.Bank.BranchName;
                        source.BankAccountNumber = commission.Bank.BankAccountNumber;
                        source.FullName = commission.Bank.FullName;
                        source.ModifiedAt = DateTime.Now;
                    }
                    else
                    {
                        context.Banks.Add(commission.Bank); //create
                    }
                }
                else
                {
                    MGMPostData source = context.Posts.FirstOrDefault(e => e.IdentityCardNumber == commission.PhoneNumber); ;
                    if (source != null)
                    {
                        source.Province = commission.Post.Province;
                        source.District = commission.Post.District;
                        source.PostName = commission.Post.PostName;
                        source.PostAddress = commission.Post.PostAddress;
                        source.ModifiedAt = DateTime.Now;
                    }
                    else
                    {
                        context.Posts.Add(commission.Post); //create
                    }
                }

                context.SaveChanges();
            }

            return true;
        }

        public static MGMCommissionData QueryCommission(string phoneNumber, string commissionType)
        {
            object source;
            using (MGMContext context = new MGMContext())
            {
                if (commissionType == MGMCommissionTypeEnum.Bank)
                {
                    source = context.Banks
                        .FirstOrDefault(item => item.PhoneNumber == phoneNumber);
                }
                else
                {
                    source = context.Posts
                        .FirstOrDefault(item => item.IdentityCardNumber == phoneNumber);
                }
            }

            if (source == null)
            {
                return null;
            }

            MGMCommissionData result = new MGMCommissionData();
            result.PhoneNumber = phoneNumber;
            result.CommissionType = commissionType;

            string content = FunctionBase.Serialize(source);
            switch (commissionType)
            {
                case MGMCommissionTypeEnum.Bank:
                    result.Bank = FunctionBase.Deserialize<MGMBankData>(content);
                    break;

                default:
                    result.Post = FunctionBase.Deserialize<MGMPostData>(content);
                    break;
            }    
            return result;
        }


        public DbSet<MGMLeadData> Leads { get; set; }

        public static bool SaveLeads(CustomerProfileData customer, List<MGMLeadRequestData> leads)
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                List<string> phones = leads.Select(i => i.PhoneNumber).ToList();
                List<MGMLeadData> result = context.Leads
                    .Where(i =>
                        i.MGMCIFNumber == customer.CIFNumber &&
                        phones.Contains(i.PhoneNumber))
                    .ToList();

                long currentDateTime = FunctionBase.GetDateTimeModify();
                foreach (MGMLeadRequestData item in leads)
                {
                    MGMLeadData lead = result.FirstOrDefault(i => i.PhoneNumber == item.PhoneNumber);
                    if (lead == null)
                    {
                        lead = new MGMLeadData();
                        lead.MGMFullName = customer.FullName;
                        lead.MGMCIFNumber = customer.CIFNumber;
                        lead.MGMIdentityNumber = customer.IdentityNumber;

                        lead.FullName = item.FullName;
                        lead.PhoneNumber = item.PhoneNumber;
                        lead.Relationship = item.Relationship;
                        lead.CityCode = item.CityCode;

                        lead.StateCode = MGMStateEnum.New;
                        lead.Remark = string.Empty;
                        lead.IsNotify = false;
                        lead.DateTimeCreate = currentDateTime;
                        lead.DateTimeModify = currentDateTime;
                        lead.DateTimeNotify = 0;

                        context.Leads.Add(lead);
                    }
                    else if(lead.StateCode == MGMStateEnum.New)
                    {
                        lead.FullName = item.FullName;
                        lead.Relationship = item.Relationship;
                        lead.CityCode = item.CityCode;

                        lead.DateTimeModify = currentDateTime;
                    }
                }

                context.SaveChanges();
            }

            return true;
        }

        public static List<MGMLeadData> QueryLeads(string cifNumber, int pageIndex = 0, int pageCount = 10)
        {
            List<MGMLeadData> result;
            int count = pageIndex * pageCount;

            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                result = context.Leads
                    .Where(i => i.MGMCIFNumber == cifNumber)
                    .OrderByDescending(i => i.DateTimeModify)
                    .Skip(count)
                    .Take(pageCount)
                    .ToList();
            }

            return result;
        }

        public static bool IsExist(string phoneNumber)
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.Application))
            {
                MGMLeadData result = context.Leads
                    .FirstOrDefault(i => i.PhoneNumber == phoneNumber);
                   
                return result != null;
            }
        }

        public DbSet<MGMDeviceInfoData> MGMDeviceInfos { get; set; }

        public static bool SaveDeviceInfo(MGMDeviceInfoData deviceInfoData)
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.VCAS))
            {
                context.MGMDeviceInfos.Add(deviceInfoData);

                context.SaveChanges();
            }

            return true;
        }

        public static bool IsExistDeviceId(string deviceId)
        {
            using (MGMContext context = new MGMContext(ConnectionEnum.VCAS))
            {
                return context.MGMDeviceInfos.FirstOrDefault(m => m.DeviceID == deviceId) != null;
            }
        }
    }
}