using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;

using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ConnectionEnum = Plugins.ApplicationGateway.Enum.ConnectionEnum;

namespace Plugins.ApplicationGateway.Providers
{
    public class RPAContext : DataContext
    {
        private RPAContext() : base(ConnectionEnum.Application)
        {
            this.Database.CommandTimeout = 60;
        }

        public DbSet<ApplicationRPAData> ApplicationRPAs { get; set; }

        public DbSet<RPACheckDomainData> ApplicationCheckDomainRPA { get; set; }

        public static ApplicationRPAData GetApplicationRPA(string applicationNumber)
        {
            using (RPAContext context = new RPAContext())
            {
                return context.ApplicationRPAs
                    .FirstOrDefault(item => item.ApplicationNumber == applicationNumber);
            }
        }

        public static bool CreateApplicationRPA(ApplicationRPAData request)
        {
            using (RPAContext context = new RPAContext())
            {
                ApplicationRPAData source = context.ApplicationRPAs
                    .FirstOrDefault(item => item.ApplicationNumber == request.ApplicationNumber);
                if (source != null)
                {
                    return false;
                }

                source = new ApplicationRPAData();
                source.RPATransactionID = request.RPATransactionID;
                source.ApplicationNumber = request.ApplicationNumber;
                source.IdentityNumber = request.IdentityNumber;
                source.OldIdentityNumber = request.OldIdentityNumber;
                source.FullName = request.FullName;
                source.DateOfBirth = request.DateOfBirth;
                source.StreetRegistionAddress = request.StreetRegistionAddress;
                source.WardRegistionAddress = request.WardRegistionAddress;
                source.DistrictRegistionAddress = request.DistrictRegistionAddress;
                source.CityRegistionAddress = request.CityRegistionAddress;
                source.StreetCompanyAddress = request.StreetCompanyAddress;
                source.WardCompanyAddress = request.WardCompanyAddress;
                source.DistrictCompanyAddress = request.DistrictCompanyAddress;
                source.CityCompanyAddress = request.CityCompanyAddress;
                source.CompanyName = request.CompanyName;
                source.RPAStatus = "Requested";
                source.RPARequestDate = FunctionBase.GetDateTimeModify();
                context.ApplicationRPAs.Add(source);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateApplicationRPA(ApplicationRPARequestData application)
        {
            using (RPAContext context = new RPAContext())
            {
                ApplicationRPAData source = context.ApplicationRPAs
                    .FirstOrDefault(item => item.ApplicationNumber == application.ApplicationNumber);
                if (source == null)
                {
                    return false;
                }
                source.CompanyName = application.CompanyName;
                source.CompanyWorkPhone = application.CompanyWorkPhone;
                source.CompanyMobilePhone = application.CompanyMobilePhone;
                source.CompanyAddress = application.CompanyAddress;
                source.CompanyCity = application.CompanyCity;
                source.CorporateTaxCode = application.CorporateTaxCode;
                source.CompanyType = application.CompanyType;
                source.CompanyEstablishmentDate = application.CompanyEstablishmentDate;
                source.BusinessActivityCode = application.BusinessActivityCode;
                source.BusinessActivity = application.BusinessActivity;
                source.PersonalTaxCode_9 = application.PersonalTaxCode_9;
                source.FullName_9 = application.FullName_9;
                source.PersonalTaxCode_12 = application.PersonalTaxCode_12;
                source.FullName_12 = application.FullName_12;
                source.SocialInsuranceCode = application.SocialInsuranceCode;
                source.HealthInsuranceCode = application.HealthInsuranceCode;
                source.InsuranceIssueDate = application.InsuranceIssueDate;
                source.RPAStatus = application.RPAStatus;
                source.RPAResponseDate = FunctionBase.GetDateTimeModify();             
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateApplicationManual(ApplicationRPARequestData application)
        {
            using (RPAContext context = new RPAContext())
            {
                ApplicationRPAData source = context.ApplicationRPAs
                    .FirstOrDefault(item => item.ApplicationNumber == application.ApplicationNumber);
                if (source == null)
                {
                    return false;
                }
                source.CompanyName = application.CompanyName;
                source.CompanyWorkPhone = application.CompanyWorkPhone;
                source.CompanyMobilePhone = application.CompanyMobilePhone;
                source.CompanyAddress = application.CompanyAddress;
                source.CompanyCity = application.CompanyCity;
                source.CorporateTaxCode = application.CorporateTaxCode;
                source.CompanyType = application.CompanyType;
                source.CompanyEstablishmentDate = application.CompanyEstablishmentDate;
                source.BusinessActivityCode = application.BusinessActivityCode;
                source.BusinessActivity = application.BusinessActivity;
                source.PersonalTaxCode_9 = application.PersonalTaxCode_9;
                source.FullName_9 = application.FullName_9;
                source.PersonalTaxCode_12 = application.PersonalTaxCode_12;
                source.FullName_12 = application.FullName_12;
                source.SocialInsuranceCode = application.SocialInsuranceCode;
                source.HealthInsuranceCode = application.HealthInsuranceCode;
                source.InsuranceIssueDate = application.InsuranceIssueDate;

                source.BranchName = application.BranchName;
                source.BranchWorkPhone = application.BranchWorkPhone;
                source.BranchMobilePhone = application.BranchMobilePhone;
                source.BranchAddress = application.BranchAddress;
                source.BranchCity = application.BranchCity;
                source.HostName = application.HostName;
                source.HostOfRelationship = application.HostOfRelationship;
                source.Job = application.Job;
                source.Position = application.Position;
                source.ProofOfIncome = application.ProofOfIncome;
                source.TypeOfInsurance = application.TypeOfInsurance;
                source.OtherInsurance = application.OtherInsurance;
                source.ContactInfo = application.ContactInfo;
                source.ContactInfoDetail = application.ContactInfoDetail;
                source.RPAStatus = "Responsed";
                source.RPAResponseDate = FunctionBase.GetDateTimeModify();

                context.SaveChanges();
                return true;
            }
        }

        public static bool CreateApplicationRPACheckDomain(string applId, string email)
        {
            using (RPAContext context = new RPAContext())
            {

                RPACheckDomainData source = context.ApplicationCheckDomainRPA
                    .FirstOrDefault(item => item.ApplicationNumber == applId);
                if (source != null)
                {
                    return false;
                }

                source = new RPACheckDomainData();
                source.ApplicationNumber = applId;
                source.Email = email;
                source.StatusFunction = "Request";
                source.CreateAt = DateTime.Now;
                source.ModifiredAt = DateTime.Now; 
                context.ApplicationCheckDomainRPA.Add(source);
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateInfoCheckDomain(RPACheckDomainResponseData requestContent, ApplicationRPAData appRPA)
        {
            using (RPAContext context = new RPAContext())
            {
                RPACheckDomainData source = context.ApplicationCheckDomainRPA
                    .FirstOrDefault(item => item.ApplicationNumber == requestContent.ApplicationNumber);
                if (source == null)
                {
                    return false;
                }

                source.StatusFunction = requestContent.StatusFunction;
                source.Domain = requestContent.Domain;
                source.DomainOwner = requestContent.DomainOwner;
                source.RegisterDate = requestContent.RegisterDate;
                source.ExpiredDate = requestContent.ExpiredDate;
                source.Status = FunctionBase.Serialize(requestContent.Status);
                source.CompanyTaxCode = requestContent.CorporateTaxCode;
                source.CompanyAddress = requestContent.CompanyAddress;
                source.CompanyProvince = requestContent.CompanyCity;
                source.DateOfEstablishment = requestContent.CompanyEstablishmentDate;
                source.CompanyType = requestContent.CompanyType;
                source.IndustryCode = requestContent.BusinessActivityCode;
                source.WorkingYear = requestContent.WorkingYear;
                if (string.IsNullOrWhiteSpace(appRPA.CompanyName) || string.IsNullOrWhiteSpace(requestContent.CompanyName))
                {
                    source.CompanyNameComparisonResult = "Thiếu dữ liệu so sánh";
                }
                else
                {
                    source.CompanyNameComparisonResult = appRPA.CompanyName == requestContent.CompanyName ? "Match" : "Unmatch";
                }
                if (string.IsNullOrWhiteSpace(appRPA.CorporateTaxCode) || string.IsNullOrWhiteSpace(requestContent.CorporateTaxCode))
                {
                    source.TaxCodeComparisonResult = "Thiếu dữ liệu so sánh";
                }
                else
                {
                    source.TaxCodeComparisonResult = appRPA.CorporateTaxCode == requestContent.CorporateTaxCode ? "Match" : "Unmatch";
                }
                source.ModifiredAt = DateTime.Now;
                context.SaveChanges();
                return true;
            }
        }
    }
}