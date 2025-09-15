using System;
using System.Collections.Generic;
using System.IO;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.ApplicationGateway.Business
{
    public static class KBankBusiness
    {
        private static readonly List<int> IgnoreStages = new List<int>
        {
            VCASStateEnum.Deleted,
            VCASStateEnum.Cancel
        };

        public static string Import(MemoryStream stream)
        {
            const int rowHeader = 1;
            List<KBankLeadData> data = FunctionBase.ImportExcel<KBankLeadData>(stream, rowHeader, true);
            return FunctionBase.Serialize(data);
        }

        public static bool ValidateData(
            LeadFileRecordData info, 
            out string stateCode, 
            out string message)
        {
            stateCode = LeadStateEnum.Failure;

            try
            {
                message = string.Empty;
                string[] genders = { "F", "M" };
                string[] listAllowCities =
                {
                    "01",   // HA NOI
                    "79"    // HO CHI MINH
                };
                const int minAge = 22;
                const int maxAge = 60;
                const int minIncome = 20 * 1000000;
                const int minWorkingMonths = 12;
                const int minRequestLimit = 6 * 1000000;

                List<string> listFields = new List<string>
                {
                    nameof(LeadFileRecordData.IdentityNumber),
                    nameof(LeadFileRecordData.FullName),
                    nameof(LeadFileRecordData.Gender),
                    nameof(LeadFileRecordData.Street),
                    nameof(LeadFileRecordData.WardName),
                    nameof(LeadFileRecordData.DistrictName),
                    nameof(LeadFileRecordData.CityName),
                    nameof(LeadFileRecordData.MonthInJob),
                    nameof(LeadFileRecordData.MonthlyIncome)
                };


                if (ApplicationBusiness.IsInvalidField(info, out message, listFields.ToArray()))
                {
                    return false;
                }


                // IDENTITY CARD
                if (FunctionBase.IsInArray(info.IdentityNumber.Length, 9, 12) == false)
                {
                    message = $"Invalid {nameof(info.IdentityNumber)}";
                    return false;
                }


                // PHONE NUMBER
                if (FunctionBase.IsInvalidPhoneNumber(info.PhoneNumber))
                {
                    message = $"Invalid {nameof(info.PhoneNumber)}";
                    return false;
                }

                // CHECK DUPLICATE IMPORT
                if (IsDuplicateImport(info.IdentityNumber, info.PhoneNumber, out long importDate))
                {
                    message = $"Duplicate Import {FunctionBase.FormatDate(importDate.ToString())}";
                    return false;
                }


                // FULL NAME
                //if (FunctionBase.IsHasUnicodeCharacter(info.FullName) == false)
                //{
                //    stateCode = LeadStateEnum.Bad;
                //    message = $"Invalid {nameof(info.FullName)}, {info.FullName}";
                //    return false;
                //}


                // ISSUE DATE
                if (FunctionBase.IsInvalidDate(info.IssueDate.ToString()))
                {
                    stateCode = LeadStateEnum.Bad;
                    message = $"Invalid {nameof(info.IssueDate)}";
                    return false;
                }

                DateTime issueDate = FunctionBase.GetDate(info.IssueDate.ToString());
                if (ApplicationBusiness.IsExpireIdentity(issueDate))
                {
                    message = $"{nameof(info.IssueDate)} is expired";
                    return false;
                }


                // BIRTHDAY
                if (FunctionBase.IsInvalidDate(info.BirthDay.ToString()))
                {
                    stateCode = LeadStateEnum.Bad;
                    message = $"Invalid {nameof(info.BirthDay)}";
                    return false;
                }

                DateTime birthDay = FunctionBase.GetDate(info.BirthDay.ToString());
                int age = FunctionBase.CalculateAge(birthDay);
                if (FunctionBase.IsInRange(age, minAge, maxAge) == false)
                {
                    message = $"Invalid Age({age} >= {minAge} And {age} <= {maxAge})";
                    return false;
                }


                // GENDER
                if (FunctionBase.IsInArray(info.Gender, genders) == false)
                {
                    message = $"Invalid {nameof(info.Gender)}";
                    return false;
                }


                // WORKING MONTHS
                if (info.MonthInJob < minWorkingMonths)
                {
                    message = $"Working months < {minWorkingMonths}";
                    return false;
                }


                // NET INCOME
                if (info.MonthlyIncome < minIncome)
                {
                    message = "Low Income";
                    return false;
                }


                // REQUEST LIMIT
                if (info.RequestLimit < minRequestLimit)
                {
                    stateCode = LeadStateEnum.Bad;
                    message = $"Request Limit invalid < {FunctionBase.FormatDecimal(minRequestLimit)}";
                    return false;
                }

                if (IsInvalidRequestLimit(
                    info.Score,
                    info.MonthlyIncome,
                    info.RequestLimit,
                    out string rank))
                {
                    stateCode = LeadStateEnum.Bad;
                    message = $"Request Limit invalid, Rank {rank}";
                    return false;
                }


                // CITY
                if (ApplicationBusiness.FindCityCode(info) == false)
                {
                    stateCode = LeadStateEnum.Bad;
                    message = "Invalid CityName";
                    return false;
                }

                if (FunctionBase.IsInArray(info.CityCode, listAllowCities) == false)
                {
                    message = "Invalid City(Only allow HO CHI MINH/HA NOI)";
                    return false;
                }


                // DISTRICT
                if (ApplicationBusiness.FindDistrictCode(info) == false)
                {
                    stateCode = LeadStateEnum.Bad;
                    message = "Invalid DistrictName";
                    return false;
                }


                // WARD
                if (ApplicationBusiness.FindWardCode(info) == false)
                {
                    stateCode = LeadStateEnum.Bad;
                    message = "Invalid WardName";
                    return false;
                }


                // DE-DUPLICATE
                if (IsDuplicate(info.IdentityNumber, info.PhoneNumber))
                {
                    message = "Duplicate IdentityNumber/PhoneNumber";
                    return false;
                }


                // Set default values
                info.FullName = info.FullName.ToUpper();
                info.CompanyName = KBankValueEnum.CompanyName;
                info.CompanyPhoneNumber = KBankValueEnum.PhoneNumber;
                info.CompanyCityCode = KBankValueEnum.AddressCityCode;
                info.CompanyDistrictCode = KBankValueEnum.AddressDistrictCode;
                info.CompanyWardCode = KBankValueEnum.AddressWardCode;
                info.CompanyStreet = KBankValueEnum.AddressStreet;

                CardTypeData cardType = GeneralBusiness.GetCardType(info.CardType);
                info.PaymentDueDate = cardType.BaseDueDay;
                info.CardDeliveryAddress = F1AddressTypeValueEnum.OfficeAddress;
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                message = "Exception";
                return false;
            }
        }

        public static bool IsInvalidRequestLimit(
            decimal score, 
            decimal income, 
            decimal requestLimit,
            out string rank)
        {
            rank = "D";
            decimal value = income * 25 / 100;  // 25% bonus
            decimal maxLimit = 0;

            if (score >= 901)
            {
                rank = "A";
                maxLimit = value * 3.0m;
            }
            else if (score >= 601)
            {
                rank = "B";
                maxLimit = value * 2.7m;
            }
            else if (score >= 301)
            {
                rank = "C";
                maxLimit = value * 1.8m;
            }

            return requestLimit > maxLimit;
        }


        public static bool IsDuplicateImport(string identityNumber, string phoneNumber, out long importDate)
        {
            return LeadContext.IsDuplicate(identityNumber, phoneNumber, out importDate);
        }

        /// <summary>Determines whether the specified identity number/phone number is duplicate.</summary>
        /// <param name="identityNumber">The identity number.</param>
        /// <param name="phoneNumber">The phone number.</param>
        /// <returns><c>true</c> if the specified identity number is duplicate; otherwise, <c>false</c>.</returns>
        public static bool IsDuplicate(string identityNumber, string phoneNumber)
        {
            return ApplicationBusiness.IsDuplicate(
                null,
                identityNumber, 
                phoneNumber,
                out _,
                out _);
        }

        public static bool SaveApplication(LeadImportData request)
        {
            CardTypeData cardType = GeneralBusiness.GetCardType(request.CardType);
            LoanApplicationData application = BuildApplication(cardType, request);
            return LoanApplicationContext.InsertApplication(application);
        }

        public static string GetPrefixDeliveryAddress(string prefix, string cityCode)
        {
            return $"{prefix} {(cityCode == "79" ? "HCM" : "HN")}";
        }


        private static LoanApplicationData BuildApplication(
            CardTypeData cardType,
            LeadImportData request)
        {
            LoanApplicationData application = new LoanApplicationData();
            application.Id = new Guid(request.RequestID);
            application.DeliveryToBranchTo = string.Empty;
            application.IsUseBankAccount = false;
            application.PaymentDueDate = request.PaymentDueDate;
            application.RequestCreditLimit = (double) request.RequestLimit;
            application.ApprovedLimit = (double) request.ApproveLimit;

            application.JobInfoCompanyName = KBankValueEnum.CompanyName;
            application.JobInfoEmploymentLevel = "Nhân viên/junior officer";
            application.JobInfoDepartment = KBankValueEnum.Department;
            application.JobInfoIncomeType = KBankValueEnum.IncomeType;
            application.JobInfoLabourContractType = KBankValueEnum.ContractType;
            application.JobInfoSalaryType = "Lương, phụ cấp, hoa hồng";
            application.JobInfoSalaryDay = request.SalaryDay;
            application.JobInfoAverageNetSalary = (double) request.MonthlyIncome;
            application.JobInfoLengthOfWorkingTimeMonth = request.TotalMonthsInJob;
            application.JobInfoLengthOfWorkingTimeYear = request.TotalYearsInJob;
            application.JobInfoNumberOfExperienceMonth = request.TotalMonthsInJob;
            application.JobInfoNumberOfExperienceYear = request.TotalYearsInJob;
            application.JobInfoBonus = (double) request.OtherIncome;
            application.JobInfoCompanyPhoneNumber = request.CompanyPhoneNumber;
            application.JobInfoWorkingAddressStreet = request.CompanyStreet;
            application.JobInfoWorkingAddressCity = GeneralBusiness.GetCity(request.CompanyCityCode).Link.CASCode;
            application.JobInfoWorkingAddressDistrict = GeneralBusiness.GetDistrict(request.CompanyDistrictCode).Link.CASCode;
            application.JobInfoWorkingAddressWard = GeneralBusiness.GetWard(request.CompanyWardCode).Link.WardCode;
            application.JobInfoCompanyType = request.CompanyType;
            application.JobInfoIndustry = "Others";

            application.RegisteredAddressCity = string.Empty;
            application.RegisteredAddressDistrict = string.Empty;
            application.RegisteredAddressStreet = string.Empty;
            application.RegisteredAddressWard = string.Empty;

            application.ResidentialAddressStreet = request.Street;
            application.ResidentialAddressCity = request.City.Link.CASCode;
            application.ResidentialAddressDistrict = request.District.Link.CASCode;
            application.ResidentialAddressWard = request.Ward.Link.WardCode;

            application.BirthdayDay = request.DateTimeBirth.Day;
            application.BirthdayMonth = request.DateTimeBirth.Month;
            application.BirthdayYear = request.DateTimeBirth.Year;

            application.IdentityCardIssuedAt = string.Empty;
            application.IdentityCardIssuedDateDay = request.DateTimeIssue.Day;
            application.IdentityCardIssuedDateMonth = request.DateTimeIssue.Month;
            application.IdentityCardIssuedDateYear = request.DateTimeIssue.Year;

            application.CustomerSource = "kenh_khac";  // Other
            application.SaleChannel = "khach_hang_tu_den";
            application.FullName = request.FullName;
            application.Gender = request.Gender == "M" ? "MALE" : "FEMALE";
            application.IdentityCardNumber = request.IdentityNumber;
            application.IsResidentialAddressSameAsRegister = false;
            application.PhoneNumber = request.PhoneNumber;
            application.LastSubmittedTime = DateTime.Now;
            application.Status = VCASStateEnum.SendBack;
            application.CreatedAt = DateTime.Now;
            application.ModifiedAt = DateTime.Now;
            application.SubmittedApplicationNumber = request.ApplicationNumber;
            application.CustomerNumber = request.CustomerNumber;
            
            application.Note = KBankValueEnum.CompanyName;
            application.CardType = cardType.CardTypeCode;
            application.CustomerStatus = 0;
            application.IsMoveToKYC = false;
            application.LatestStep = 1;
            application.Source = 0;
            application.TotalTicket = 0;
            application.IsOtherCompanyPhone = false;
            application.CustomerType = CustomerTypeEnum.BatchCustomer;
            application.LastSyncDateTime = 0;
            application.OtherBankCurrentBalance = 0;
            application.OtherBankMonthlyPayment = 0;
            application.OtherBankTotalCreditLimit = 0;

            application.EmbossedCard = false;
            application.EmptyCardNumber = request.CardEndNumber;
            application.AccountNumber = request.AccountNumber;
            application.CardDeliveryAddressType = 2;    // POS
            
            application.NumberOfDependents = 0;
            application.ResidentTimeMonth = 0;
            application.ResidentTimeYear = 0;
            application.IsOtherBankLoan = false;
            application.IsUseCreditCard = false;
            application.CoupleIncome = 0;
            application.LastSubmittedTime = DateTime.Now;

            return application;
        }
    }
}