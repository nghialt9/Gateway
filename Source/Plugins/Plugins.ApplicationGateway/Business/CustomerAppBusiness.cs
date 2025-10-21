using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;
using Amazon.SimpleEmail.Model;
using ServiceGateway.Library.Global;
using Content = Amazon.SimpleEmail.Model.Content;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Business
{
    public static class CustomerAppBusiness
    {
        private static readonly int EmailSendingLimit = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLimit);
        private static readonly int EmailSendingLockTime = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLockTime);
        private static readonly string WebsiteUrlValidateEmail = PluginSetting.Get<string>(PluginSettingEnum.Website_URL_ValidateEmail);
        private static readonly string EmailBannerUrl = PluginSetting.Get(PluginSettingEnum.EmailBannerUrl);
        private static readonly string EmailLogoUrl = PluginSetting.Get(PluginSettingEnum.EmailLogoUrl);
        private static readonly string AWSSenderName = PluginSetting.Get(PluginSettingEnum.AWSSenderName);
        private static readonly string AWSSenderEmail = PluginSetting.Get(PluginSettingEnum.AWSSenderEmail);
        private static readonly string VerifyEmailTemplate = PluginSetting.Get(PluginSettingEnum.VerifyEmailTemplate);
        private static readonly string AWSAccessID = PluginSetting.Get<string>(PluginSettingEnum.AWSAccessID);
        private static readonly string AWSSecretKey = PluginSetting.Get<string>(PluginSettingEnum.AWSSecretKey);
        private static readonly bool IsEnableMigrate = PluginSetting.Get<bool>(PluginSettingEnum.IsEnableMigrate);
        private static string SecretKey => PluginSetting.Get(PluginSettingEnum.PasswordSecretKey);
        private const int PasswordMinLength = 8;

        public static void CheckExistCustomer(
            string requestID,
            string phoneNumber,
            out CustomerResponseData applicationData)
        {
            applicationData = new CustomerResponseData();
            bool result = VietCreditAppContext.IsUserExist(phoneNumber);
            if (result == false)
            {
                applicationData.IsExist = false;
            }
            else
            {
                // Initialize application data
                applicationData.IsExist = true;
                applicationData.CustomerStatus = CustomerStatusEnum.NOTPERMIT;

                if (IsEnableMigrate == false)
                {
                    return;
                }

                // Retrieve customer and account information
                CustomerData customerData = EContractContext.GetEContractData(phoneNumber);
                LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplicationByPhoneNumber(phoneNumber);

                // Update customer status based on status CAS = Approved
                if (loanApplication != null && customerData?.EContract?.Step == 2)
                {
                    applicationData.CustomerStatus = CustomerStatusEnum.Registered;
                }
                // Update customer status based on EContract information
                if (customerData?.EContract?.Step == 1)
                {
                    applicationData.CustomerStatus = CustomerStatusEnum.SignedEcontract;
                }
                // Update customer status based on activated card
                if (!string.IsNullOrEmpty(customerData?.CIFNumber))
                {
                    TicketData ticketData = PortalModuleContext.GetTicket(customerData.CIFNumber);
                    if (ticketData != null && ticketData.RequestStatus == TicketTypeEnum.Done)
                    {
                        applicationData.CustomerStatus = CustomerStatusEnum.CardActivated;
                    }
                }
            }
        }

        public static bool VerifyEmail(string requestID, string email, string loanApplicationID, out string message)
        {
            message = string.Empty;

            try
            {
                LoanApplicationData loanApplication = LoanApplicationContext.GetLoanApplication(Guid.Parse(loanApplicationID));

                if (loanApplication == null)
                {
                    message = "Hồ sơ vay không tồn tại";
                    return false;
                }

                if (loanApplication.Email == email && loanApplication.IsVerifyEmail)
                {
                    message = "Email này đã được xác thực trước đó";
                    return false;
                }

                if (LoanApplicationContext.CheckIsEmailExist(email, loanApplication.PhoneNumber))
                {
                    message = "Email đã tồn tại trên hồ sơ khác";
                    return false;
                }

                if (LoanApplicationContext.CountVerifyTimes(loanApplication.Id.ToString(), EmailSendingLimit, EmailSendingLockTime, out string description) == false)
                {
                    message = description;
                    return false;
                }

                //generate email GUID
                string emailGUID = Guid.NewGuid().ToString();

                //Create Confirm URL
                string websiteURL = GenerateConfirmURL(email, loanApplication.Id.ToString(), emailGUID, SourceTypeEnum.TinApp);

                LoanApplicationContext.AddOrUpdateVerifyEmailManagement(new VerifyEmailManagement(), loanApplicationID, true);

                DateTime currentTime = DateTime.Now;
                if (SendEmailAWS(email, websiteURL) == false)
                {
                    message = "Gửi email xác thực không thành công";
                    return false;
                }

                VerifyEmailManagement verifyEmailManagement = new VerifyEmailManagement();
                verifyEmailManagement.SenderEmail = AWSSenderEmail;
                verifyEmailManagement.ReceiverEmail = email;
                verifyEmailManagement.CreatedAt = currentTime;
                verifyEmailManagement.IsExpired = false;
                verifyEmailManagement.EmailGUID = emailGUID;
                verifyEmailManagement.Source = SourceTypeEnum.TinApp;
                verifyEmailManagement.LoanApplicationID = loanApplication.Id.ToString();
                verifyEmailManagement.AccountID = 0;

                if (LoanApplicationContext.AddOrUpdateVerifyEmailManagement(verifyEmailManagement, loanApplicationID, false) == false)
                {
                    message = "Lưu thông tin Email xác thực không thành công";
                    return false;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }

            return true;
        }

        private static string GenerateConfirmURL(string email, string loanApplicationID, string emailGUID, int source)
        {
            string websiteURL = WebsiteUrlValidateEmail;
            UriBuilder uriBuilder = new UriBuilder(websiteURL);
            NameValueCollection query = HttpUtility.ParseQueryString(uriBuilder.Query);
            query["Email"] = email;
            query["LoanApplicationID"] = loanApplicationID;
            query["EmailGUID"] = emailGUID;
            query["Source"] = source.ToString();
            query["AccountID"] = "0";

            uriBuilder.Query = query.ToString();
            websiteURL = uriBuilder.ToString();

            return websiteURL;
        }

        private static bool SendEmailAWS(string email, string link)
        {
            SendEmailRequest request = new SendEmailRequest();

            // Create a new SendEmailRequest object.
            List<string> listTo = new List<string>();
            listTo.Add(email);
            List<string> listCC = new List<string>();
            List<string> listBC = new List<string>();
            //add Destination
            Destination destination = new Destination();
            destination.ToAddresses = listTo;
            destination.CcAddresses = listCC;
            destination.BccAddresses = listBC;
            //Create Request
            request.Source = $"{AWSSenderName} <{AWSSenderEmail}>";
            request.Destination = destination;

            Message message = new Message();
            string htmlTemplate = VerifyEmailTemplate.Replace("@Link", link)
                                                       .Replace("cid:@footerBanner", EmailBannerUrl)
                                                        .Replace("cid:@logo", EmailLogoUrl);
            //Add Content
            Content contentBody = new Content();
            contentBody.Data = htmlTemplate;
            contentBody.Charset = "UTF-8";

            //Preheader text
            Content preHeader = new Content();
            preHeader.Data = AWSSenderName;
            preHeader.Charset = "UTF-8";

            Content subject = new Content();
            subject.Data = "XÁC THỰC THÔNG TIN EMAIL";
            subject.Charset = "UTF-8";

            // Add content to body
            Body body = new Body();
            body.Html = contentBody;
            body.Text = contentBody;

            //Add Email message
            message.Subject = subject;
            message.Body = body;

            request.Message = message;

            return AmazonBusiness.SendEmailAWS(request, AWSAccessID, AWSSecretKey).Result;
        }

        public static CustomerApplicationResponse GetCustomerApplication(string requestID, string phoneNumber, int source)
        {
            AccountData accountData = VietCreditAppContext.GetAccountByPhoneNumber(phoneNumber);
            LoanApplicationData application = LoanApplicationContext.GetLoanApplicationByPhoneNumber(phoneNumber);
            VappPermissionData vappPermission = VietCreditAppContext.GetVappPermissionByPhoneNumber(phoneNumber);
            CustomerApplicationResponse response = new CustomerApplicationResponse();

            // Additional processing based on CMS
            if (CMSBusiness.GetCustomerInfo(requestID, phoneNumber, out CustomerAccountData customerAccount) && customerAccount != null)
            {
                response.AccountNo = customerAccount.AccountNumber;
                response.AccountStatus = customerAccount.AccountStatus;
                response.CardStatus = customerAccount.CardStatus;
                response.CIFNumber = customerAccount.CIFNumber;
                response.CardInfo.CardType = customerAccount.CardType;
                response.CardInfo.RequestLimit = customerAccount.CardLimit.ToString(CultureInfo.InvariantCulture);
                response.ApplicationNumber = customerAccount.ApplicationNumber;
                response.IdNumber = customerAccount.IdentityNumber;
                response.CustomerName = customerAccount.FullName;
                response.UserName = customerAccount.PhoneNumber;
                response.MobileOTP = customerAccount.PhoneNumber;
                TicketData ticketData = PortalModuleContext.GetTicket(customerAccount.CIFNumber);
                response.IsLivenessCheck = ticketData != null;
            }

            // Process data for ActiveDateEmail
            if (accountData != null)
            {
                VerifyEmailManagement verifyEmail = LoanApplicationContext.GetVerifyEmailManagement(accountData.ID);
                if (verifyEmail?.DateTimeModify != null)
                    response.ActiveDateEmail = verifyEmail.DateTimeModify.Value.ToString(PatternEnum.DateTimeDisplay);
                response.CIFNumber = FunctionBase.IsNullOrWhiteSpace(response.CIFNumber) ? accountData.Profile.CIFNumber : response.CIFNumber;
                response.AccountNo = FunctionBase.IsNullOrWhiteSpace(response.AccountNo) ? accountData.Profile.AccountNumber : response.AccountNo;
                response.CustomerName = FunctionBase.IsNullOrWhiteSpace(response.CIFNumber) ? accountData.Profile.FullName : response.CustomerName;
                response.UserName = FunctionBase.IsNullOrWhiteSpace(response.UserName) ? accountData.Profile.PhoneNumber : response.UserName;
                response.MobileOTP = FunctionBase.IsNullOrWhiteSpace(response.MobileOTP) ? accountData.Profile.PhoneNumber : response.MobileOTP;
                response.IdNumber = FunctionBase.IsNullOrWhiteSpace(response.IdNumber) ? accountData.Profile.IdentityNumber : response.IdNumber;
                response.Email = accountData.Profile.Email;
                response.ActiveEmail = accountData.Profile.IsVerifyEmail ? "1" : "0";
            }

            if (vappPermission != null)
            {
                response.ActivatedDateApp = vappPermission.CreatedAt.ToString(PatternEnum.DateTimeDisplay);
            }

            if (application != null)
            {
                //update source
                LoanApplicationContext.UpdateApplication(application.Id, null, null, null, source: source);

                // Populate basic information
                response.LoanApplicationID = application.Id.ToString();
                response.CustomerName = FunctionBase.IsNullOrWhiteSpace(response.CIFNumber) ? application.FullName : response.CustomerName;
                response.UserName = FunctionBase.IsNullOrWhiteSpace(response.UserName) ? application.PhoneNumber : response.UserName;
                response.MobileOTP = FunctionBase.IsNullOrWhiteSpace(response.MobileOTP) ? application.PhoneNumber : response.MobileOTP;
                response.ApplicationNumber = FunctionBase.IsNullOrWhiteSpace(response.ApplicationNumber) ? application.SubmittedApplicationNumber : response.ApplicationNumber;
                response.Email = FunctionBase.IsNullOrWhiteSpace(response.Email) ? application.Email : response.Email;
                response.IdNumber = FunctionBase.IsNullOrWhiteSpace(response.IdNumber) ? application.IdentityCardNumber : response.IdNumber;
                response.ActiveEmail = FunctionBase.IsNullOrWhiteSpace(response.ActiveEmail) ? application.IsVerifyEmail ? "1" : "0" : response.ActiveEmail;
                response.NumberOfDependents = application.References.Count;
                response.ResidentHouseType = application.ResidentHouseType;
                response.ResidentTimeMonth = application.ResidentTimeMonth;
                response.ResidentTimeYear = application.ResidentTimeYear;
                response.MaritalStatus = application.MaritalStatus;
                response.CoupleIncome = application.CoupleIncome?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
                response.Gender = application.Gender;
                response.IssuePlace = application.IdentityCardIssuedAt;
                response.Nationality = "Việt Nam";
                response.IsNFCSuccess = application.IsNFCSuccess;
                response.IsOCRSuccess = FunctionBase.IsNullOrWhiteSpace(PortalModuleContext.GetChipIDData(application.Id.ToString())?.OCRDataRaw) == false;
                response.Source = application.Source ?? 0;

                // Populate address information
                string city = GeneralBusiness.FindCity(application.RegisteredAddressCity)?.CityName;
                string district = GeneralBusiness.FindDistrict(application.RegisteredAddressDistrict)?.DistrictName;
                string ward = GeneralBusiness.GetWard(application.RegisteredAddressWard)?.Link?.WardCode;
                response.Address = $"{application.RegisteredAddressStreet}, {ward}, {district}, {city}";

                // Populate card information
                response.CardInfo.CardType = FunctionBase.IsNullOrWhiteSpace(response.CardInfo.CardType) ? application.CardType : response.CardInfo.CardType;
                response.CardInfo.CardDeliveryAddress = application.DeliveryToCustomerAddress;
                response.CardInfo.RequestLimit = application.RequestCreditLimit?.ToString() ?? string.Empty;
                response.CardInfo.CardDeliveryAddressType = application.CardDeliveryAddressType?.ToString() ?? string.Empty;
                response.CardInfo.PaymentDueDate = application.PaymentDueDate?.ToString() ?? string.Empty;

                // Populate company information
                response.CompanyInfo.MonthInJob = application.JobInfoLengthOfWorkingTimeMonth;
                response.CompanyInfo.YearInJob = application.JobInfoLengthOfWorkingTimeYear;
                response.CompanyInfo.NetSalary = application.JobInfoAverageNetSalary?.ToString() ?? string.Empty;
                response.CompanyInfo.MonthInProfession = application.JobInfoNumberOfExperienceMonth;
                response.CompanyInfo.CompanyName = application.JobInfoCompanyName;
                response.CompanyInfo.PhoneNumber = application.JobInfoCompanyPhoneNumber;
                response.CompanyInfo.LabourContractType = application.JobInfoLabourContractType;
                response.CompanyInfo.Industry = application.JobInfoIndustry;
                response.CompanyInfo.YearInProfession = application.JobInfoNumberOfExperienceYear;
                response.CompanyInfo.JobTitle = application.JobInfoEmploymentLevel;

                foreach (LoanApplicationGroupDocumentData groupDocument in application.GroupDocuments)
                {
                    string name = FunctionBase.RemoveUnicode(groupDocument.Name).ToUpper();
                    if (name == "HINH ANH KHACH HANG")
                    {
                        if (groupDocument?.Documents != null && groupDocument.Documents.Count > 0)
                        {
                            LoanApplicationDocumentPathData data = groupDocument.Documents.FirstOrDefault()?.DocumentPaths.FirstOrDefault();
                            response.CustomerImage = data?.Path;
                            continue;
                        }
                    }

                    if (name == "CHUNG TU NHAN THAN")
                    {
                        if (groupDocument?.Documents != null && groupDocument.Documents.Count > 0)
                        {
                            LoanApplicationDocumentPathData data = groupDocument.Documents.FirstOrDefault()?.DocumentPaths.FirstOrDefault();
                            response.IdCardFrontImage = data?.Path;
                        }
                    }
                }

                if (application.BirthdayDay.HasValue && application.BirthdayMonth.HasValue && application.BirthdayYear.HasValue)
                {
                    response.BirthDay = (new DateTime(application.BirthdayYear.Value, application.BirthdayMonth.Value, application.BirthdayDay.Value)).ToString(PatternEnum.DateDisplay);
                }

                if (application.IdentityCardIssuedDateYear.HasValue && application.IdentityCardIssuedDateMonth.HasValue && application.IdentityCardIssuedDateDay.HasValue)
                {
                    response.IssueDate = (new DateTime(application.IdentityCardIssuedDateYear.Value, application.IdentityCardIssuedDateMonth.Value, application.IdentityCardIssuedDateDay.Value))
                        .ToString(PatternEnum.DateDisplay);
                }

                // Populate PackageCode based on CustomerType
                if (application.CustomerType.HasValue)
                {
                    switch (application.CustomerType.Value)
                    {
                        case 0:
                        case -1:
                            response.PackageCode = CardTypeEnum.SalaryCard;
                            break;
                        case 1:
                            response.PackageCode = CardTypeEnum.OmniStudentCard;
                            break;
                        default:
                            response.PackageCode = string.Empty;
                            break;
                    }
                }
                else
                {
                    response.PackageCode = string.Empty;
                }

            }

            return FunctionBase.IsNullOrWhiteSpace(response.UserName) ? null : response;
        }

        public static string GetClearPassword(string rawRequestID, string password)
        {
            int keyLength = CryptographyBase.AesKeySizeEnum.Length256 / 8;
            string masterKey = FunctionBase.ExtractLeft(SecretKey + rawRequestID, keyLength);
            masterKey = FunctionBase.ConvertToBase64String(masterKey);

            return CryptographyBase.DecryptSymmetric(masterKey, password);
        }

        public static bool IsStrongPassword(string password)
        {
            if (password.Length < PasswordMinLength)
            {
                return false;
            }
            if (!password.Any(char.IsUpper))
            {
                return false;
            }
            if (!password.Any(char.IsLower))
            {
                return false;
            }
            if (!password.Any(char.IsDigit))
            {
                return false;
            }
            if (password.Contains(" "))
            {
                return false;
            }
            string specialStr = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
            char[] specialCh = specialStr.ToCharArray();
            foreach (char ch in specialCh)
            {
                if (password.Contains(ch))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
