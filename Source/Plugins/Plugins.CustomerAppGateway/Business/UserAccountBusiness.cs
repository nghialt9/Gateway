using Microsoft.AspNetCore.Identity;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Global;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Plugins.CustomerAppGateway.Business
{
    public static class UserAccountBusiness
    {
        private static readonly object Locker = new object();
        private static readonly ConcurrentDictionary<string, string> OTPActions = new ConcurrentDictionary<string, string>();

        private const int PasswordMinLength = 8;
        private static string SecretKey => PluginSetting.Get(PluginSettingEnum.PasswordSecretKey);
        private static readonly Semaphore SemaphoreUpload =
            new Semaphore(1, 10, FunctionBase.GetGUID());
        private static readonly bool IsCheckDeviceID = PluginSetting.Get<bool>(PluginSettingEnum.IsCheckDeviceID);
        private static readonly bool IsFilterLiveness = PluginSetting.Get<bool>(PluginSettingEnum.IsFilterLiveness);
        private static InsensitiveList ActivationLivenessCheckByBranchCode = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ActivationLivenessCheckByBranchCode);
        private static InsensitiveList ActivationLivenessCheckByCardType = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.ActivationLivenessCheckByCardType);
        private static readonly bool IsApplicationFormLiveness = PluginSetting.Get<bool>(PluginSettingEnum.IsApplicationFormLiveness);
        private static readonly bool IsCustomerUpdateInfoLiveness = PluginSetting.Get<bool>(PluginSettingEnum.IsCustomerUpdateInfoLiveness);
        private static readonly int MaxCountVerifySelfie = PluginSetting.Get<int>(PluginSettingEnum.MaxCountVerifySelfie);

        private static Thread SpawnThreadUpload(ThreadStart threadStart)
        {
            SemaphoreUpload.WaitOne();
            return new Thread(threadStart);
        }

        private static bool UploadDocuments(string cifNumber, List<DocumentData> documents)
        {
            bool result = true;
            CountdownEvent countdownEvent = new CountdownEvent(documents.Count);

            foreach (DocumentData document in documents)
            {
                Thread thread = SpawnThreadUpload(() =>
                {
                    bool uploadResult = UploadDocument(cifNumber, document);
                    if (uploadResult == false)
                    {
                        result = false;
                    }

                    countdownEvent.Signal();
                });
                thread.Start();
            }

            countdownEvent.Wait();
            return result;
        }

        private static bool UploadDocument(string cifNumber, DocumentData document)
        {
            try
            {
                string fileName =
                    $"Tickets/{cifNumber}_{document.DocumentType}_{FunctionBase.GetGUID()}.{FileExtensionEnum.JPG}";
                bool result = AmazonBusiness.UploadImage(fileName, document.DocumentContent, out string imageUrl);
                document.DocumentURL = imageUrl;
                document.DocumentContent = string.Empty;

                return result;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
            finally
            {
                SemaphoreUpload.Release();
            }
        }

        private static void CreateOTPAction(string phoneNumber, string action)
        {
            RemoveOTPAction(phoneNumber);

            lock (Locker)
            {
                OTPActions.TryAdd(phoneNumber, action);
            }
        }

        private static bool IsHasOTPAction(string phoneNumber, string action)
        {
            bool result;
            lock (Locker)
            {
                result = OTPActions.TryGetValue(phoneNumber, out string lastAction)
                    && action == lastAction;
            }

            return result;
        }

        private static void RemoveOTPAction(string phoneNumber)
        {
            lock (Locker)
            {
                OTPActions.TryRemove(phoneNumber, out _);
            }
        }


        public static bool RequestAccount(
            string requestID,
            string rawRequestID,
            CustomerAccountRequestData customerRequest,
            out string tokenCode,
            out string responseCode,
            out string description)
        {
            tokenCode = string.Empty;
            /*
            //call onmi 

            OmniCustomerResponseData checkCustomer = OmniCheckCustomer(requestID, customerRequest.UserName);
            if (checkCustomer != null)
            {
                if (checkCustomer.Code == "01")
                {
                    responseCode = UserResponseEnum.UserExisted;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }
            }
            */

            // Check phone number is not used (Username)
            if (UserAccountContext.IsUserExist(customerRequest.UserName))
            {
                responseCode = UserResponseEnum.UserExisted;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            // Query Customer Info from CMS Gateway
            bool result = CMSBusiness.QueryCustomerByPhoneNumber(
                requestID, customerRequest.UserName,
                out CustomerAccountData customerAccount,
                out _, out _);


            string customerProfile;
            if (customerRequest.IsHasCard)
            {
                // Not found card info in CMS
                if (result == false)
                {
                    responseCode = UserResponseEnum.UserNotExist;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                // Validate card info
                if (FunctionBase.ExtractRight(customerAccount.CardNumber, 4) != customerRequest.CardLastNumber)
                {
                    responseCode = UserResponseEnum.UserNotExist;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                customerProfile = customerAccount.AccountNumber;
            }
            else
            {
                // Found card info in CMS
                if (result)
                {
                    responseCode = UserResponseEnum.UserHasCard;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                // Check Credit History
                //if (ApplicationBusiness.CheckCreditHistory(
                //    requestID,
                //    null,
                //    customerRequest.FullName,
                //    customerRequest.UserName,
                //    customerRequest.IdentityNumber) == false)
                //{
                //    responseCode = ResponseEnum.BadRequest;
                //    description = "Bạn không thỏa điều kiện vay.";
                //    return false;
                //}

                customerProfile = customerRequest.UserName;
            }

            return OTPBusiness.SendOTP(
                requestID,
                rawRequestID,
                customerProfile,
                OTPActionEnum.ActionRegister,
                out tokenCode,
                out int otpTimeout,
                out responseCode,
                out description);
        }

        public static bool ConfirmAccount(
            string requestID,
            string rawRequestID,
            string userName,
            string tokenCode,
            string otpNumber,
            out string responseCode,
            out string description)
        {
            bool result = OTPBusiness.ConfirmOTP(
                requestID,
                rawRequestID,
                userName,
                OTPActionEnum.ActionRegister,
                tokenCode,
                otpNumber,
                out responseCode,
                out description);

            // Add to cache
            if (result)
            {
                CreateOTPAction(userName, OTPActionEnum.ActionRegister);
            }

            return result;
        }

        public static bool RegisterAccount(
            AuthenticateData authenticate,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description)
        {
            customerAccount = null;

            string userPassword = GetClearPassword(authenticate.RawRequestID, authenticate.Password);
            if (IsStrongPassword(userPassword) == false)
            {
                description = UserResponseEnum.GetDescription(UserResponseEnum.PasswordInvalid);
                responseCode = UserResponseEnum.PasswordInvalid;
                return false;
            }

            // Validate OTP last action
            if (IsHasOTPAction(authenticate.UserName, OTPActionEnum.ActionRegister))
            {
                RemoveOTPAction(authenticate.UserName);
            }
            else
            {
                responseCode = ResponseEnum.BadRequest;
                description = string.Empty;
                return false;
            }

            // Check phone number is not used (Username)
            if (UserAccountContext.IsUserExist(authenticate.UserName))
            {
                responseCode = UserResponseEnum.UserExisted;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }


            CustomerAccountData customerInfo;
            if (authenticate.Profile.IsHasCard)
            {
                // Query Customer Info
                if (CMSBusiness.QueryCustomerByPhoneNumber(
                    authenticate.RequestID, authenticate.UserName,
                    out customerInfo,
                    out responseCode, out description) == false)
                {
                    return false;
                }
            }
            else
            {
                customerInfo = new CustomerAccountData();
                customerInfo.CIFNumber = string.Empty;
                customerInfo.FullName = authenticate.Profile.FullName;
                customerInfo.IdentityNumber = authenticate.Profile.IdentityNumber;
                customerInfo.PhoneNumber = authenticate.UserName;
            }

            // Create User Account
            if (CreateAccount(
                authenticate.RawRequestID, authenticate.UserName, userPassword, authenticate.Device,
                customerInfo, out description) == false)
            {
                responseCode = ResponseEnum.BadRequest;
                return false;
            }

            // Get User Info
            return GetAccount(
                authenticate.RequestID, authenticate.ChannelID, authenticate.UserName,
                out customerAccount, out responseCode, out description,
                true);
        }

        public static bool Login(
            AuthenticateData authenticate,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description)
        {
            customerAccount = null;
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(authenticate.UserName);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (IsInvalidCredentials(authenticate.RawRequestID, authenticate.Password, userAccount.Password))
            {
                responseCode = UserResponseEnum.UserUnauthorized;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            // Expand Security Token
            if (IsEnableSecurityToken(userAccount.ID, authenticate.Device.DeviceID))
            {
                EnableSecurityToken(userAccount.ID, authenticate.Device);
            }

            // Get User Info
            bool result = QueryAccount(
                authenticate.RequestID, authenticate.ChannelID, userAccount,
                out customerAccount, out responseCode, out description);

            // Update last login info
            UpdateLastLoginInfo(userAccount, authenticate.Device);

            return result;
        }

        public static bool LoginBySecurityToken(
            AuthenticateData authenticate,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description)
        {
            customerAccount = null;

            TokenSecurityData securityToken = UserAccountContext.GetSecurityToken(authenticate.Device.DeviceID);
            if (securityToken == null)
            {
                responseCode = SecurityTokenResponseEnum.NotExist;
                description = SecurityTokenResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (securityToken.DateTimeExpire <= DateTime.Now)
            {
                responseCode = SecurityTokenResponseEnum.NotAvailable;
                description = SecurityTokenResponseEnum.GetDescription(responseCode);
                return false;
            }

            UserAccountData userAccount = UserAccountContext.GetAccountByUserID(securityToken.UserID);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            // Get User Info
            bool result = QueryAccount(
                authenticate.RequestID, authenticate.ChannelID, userAccount,
                out customerAccount, out responseCode, out description);

            // Update last login info
            UpdateLastLoginInfo(userAccount, authenticate.Device);

            return result;
        }

        public static bool GetUser(int userID, out UserAccountData user)
        {
            user = null;
            try
            {
                user = UserAccountContext.GetAccountByUserID(userID);
                return user != null;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public static bool GetAccount(
            string requestID,
            string channelID,
            string userName,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description,
            bool isGenerateSession = false)
        {
            customerAccount = null;

            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(userName);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            return QueryAccount(
                requestID, channelID, userAccount,
                out customerAccount, out responseCode, out description,
                isGenerateSession);
        }

        #region disbursement

        private static List<string> fasmoCardTypes = new List<string>
        {
            CardTypeEnum.FASMO06_INCOME_PROOF,
            CardTypeEnum.FASMO06_NO_INCOME_PROOF
        };

        // check nextInvoice valid
        private static bool IsValidNextInvoice(string invoiceDay)
        {
            if (
                string.IsNullOrEmpty(invoiceDay)
                || !int.TryParse(invoiceDay, out int iInvoiceDay)
                || iInvoiceDay < 2
                || iInvoiceDay > 28
                )
            {
                LogController.LogError($"[IsValidNextInvoice] has no valid input: {invoiceDay}");
                return false;
            }
            DateTime nowNoTime = DateTime.Today;
            DateTime invoiceDate = new DateTime(nowNoTime.Year, nowNoTime.Month, iInvoiceDay, 0, 0, 0);

            DateTime nextInvoice = invoiceDate < nowNoTime
                ? invoiceDate.AddMonths(1)
                : invoiceDate;

            //return now.AddDays(5) < nextInvoice;
            return nowNoTime < nextInvoice - TimeSpan.FromDays(5);
        }

        // get menu dashboard by fasmo or card profile
        private static List<MenuDashboardData> GetMenuDashBoard(string requestId, CustomerAccountData customer)
        {
            bool isTesting = false;
            if (isTesting)
            {
                customer.IsHasCard = false;
                customer.IsHasFasmo = true;
            }
            try
            {
                if (!customer.IsHasFasmo) // menu cho luồng thường
                {
                    return GeneralBusiness.GetMenuDashboards(customer.IsHasCard);
                }

                // xử lý menu cho luổng Fasmo
                List<MenuDashboardData> rs = GeneralBusiness.GetMenuDashboards(isHasCard: false, isHasFasmo: true);

                // check KH da ky HD
                bool isCustomerSignedContract = EContractBusiness.CheckEContractCompletion(requestId, customer.CIFNumber, LoanTypeEnum.FASMO06);

                // check cardtype fasmo06
                bool isCardTypeFasmo06 = customer.IsHasFasmo;

                // check ngay hien tai < nextinvoice -5
                bool isValidWithNextInvoice = IsValidNextInvoice(customer.InvoiceDay);

                // check trang thai ticket
                AddDisbursementTicketStatus(requestId, customer, out TicketData ticket);
                bool isValidCRMStatus = ticket == null || string.IsNullOrEmpty(ticket.CRMStatus) || ticket.CRMStatus == CRMStatusEnum.SendBack;

                LogController.LogTrace(requestId, new
                {
                    input = customer,
                    isCustomerSignedContract,
                    isCardTypeFasmo06,
                    isValidWithNextInvoice,
                    isValidCRMStatus,
                });

                // sumup the results
                bool isAddBtnDisbursement = isCustomerSignedContract && isCardTypeFasmo06 && isValidWithNextInvoice && isValidCRMStatus;

                // remove default item giaingan if not match requirement
                if (!isAddBtnDisbursement)
                {
                    rs = rs.Where(s => s.MenuIcon != "giaingan").ToList();
                }

                return rs;
            }
            catch (Exception ex)
            {
                LogController.LogError("[GetMenuDashBoard]" + ex);
            }
            return null;
        }

        private static List<MenuBarData> GetMenuBar(CustomerAccountData customer)
        {
            if (!customer.IsHasFasmo)
            {
                return GeneralBusiness.GetMenuBars(customer.IsHasCard);
            }
            return GeneralBusiness.GetMenuBars(isHasCard: false, isHasFasmo: true);
        }

        /// <summary>
        /// query get CRMTicket by CifNumber & TicketType
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="customer"></param>
        /// <param name="ticket"></param>
        private static bool AddDisbursementTicketStatus(string requestId, CustomerAccountData customer, out TicketData ticket)
        {
            ticket = null;
            try
            {
                // get tikcet
                CRMBusiness.GetTicketByCifAndType(
                    requestID: requestId,
                    cifNumber: customer.CIFNumber,
                    ticketType: TicketTypeEnum.TicketTypeDisbursement,
                    out ticket,
                    out _,
                    out _);
                LogController.LogTrace(requestID: requestId, content: new
                {
                    ticket,
                });
                if (ticket != null)
                {
                    customer.CRMStatus = CRMStatusEnum.GetStatus(ticket.CRMStatus);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                LogController.LogError("[AddDisbursementTicketStatus]" + ex);
            }
            return false;
        }

        #endregion

        private static bool QueryAccount(
            string requestID,
            string channelID,
            UserAccountData userAccount,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description,
            bool isGenerateSession = true)
        {
            responseCode = string.Empty;
            description = string.Empty;

            bool isCustomerExist = CMSBusiness.QueryCustomerByPhoneNumber(
                requestID,
                userAccount.UserName,
                out customerAccount,
                out _,
                out _);

            if (customerAccount != null)
            {
                customerAccount.IsHasFasmo = fasmoCardTypes.Contains(customerAccount.CardType);
            }


            if (userAccount.Profile.IsHasCard ||
                isCustomerExist)
            {
                // Sync CMS Information
                // Query CMS Info
                if (isCustomerExist == false)
                {
                    responseCode = UserResponseEnum.UserNotExist;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                // Update new profile from CMS
                List<string> names = customerAccount.FullName.Split(' ').ToList();
                List<string> firstNames = new List<string>();
                for (int i = 1; i < names.Count; i++)
                {
                    firstNames.Add(names[i]);
                }

                customerAccount.IsHasCard = true;
                // Nếu trạng thái tài khoản là đóng (AccountStatus = "ACSTCLSD")
                if (customerAccount.AccountStatus == AccountStatusEnum.Close)
                {
                    if (customerAccount.CloseDate.HasValue)
                    {
                        int closeDayCount = DateTime.Now.Subtract(customerAccount.CloseDate.Value).Days;
                        customerAccount.IsCloseLimit = closeDayCount > 90 ? true : false;
                        if (customerAccount.IsCloseLimit)
                        {
                            if (userAccount.Profile.IsHasCard
                            && !FunctionBase.IsNullOrWhiteSpace(userAccount.Profile.CIFNumber))
                            {
                                userAccount.Profile.ApplicationGUID = null;
                                userAccount.Profile.IsHasCard = false;
                                userAccount.Profile.CIFNumber = null; // hotfix
                            }
                            customerAccount.IsHasCard = false;
                        }
                    }
                }
                else
                {
                    userAccount.Profile.CIFNumber = customerAccount.CIFNumber;
                    userAccount.Profile.IsHasCard = true;
                }
                userAccount.Profile.FirstName = string.Join(" ", firstNames);
                userAccount.Profile.LastName = names[0];
                userAccount.Profile.FullName = customerAccount.FullName;
                userAccount.Profile.IdentityNumber = customerAccount.IdentityNumber;
                userAccount.Profile.PhoneNumber = customerAccount.PhoneNumber;
                userAccount.Profile.AccountNumber = customerAccount.AccountNumber;
                userAccount.Profile.CardMask = customerAccount.CardNumber;

                customerAccount.ApplicationGUID = userAccount.Profile.ApplicationGUID;
                customerAccount.Email = userAccount.Profile.Email ?? "";
                customerAccount.IsVerifyEmail = userAccount.Profile.IsVerifyEmail;

                if (!FunctionBase.IsAllNullOrWhiteSpace(customerAccount.CardType) && customerAccount.CardType.ToUpper() != CardTypeEnum.FarmerCard
                       && userAccount.Profile.IsVerifyEmail == false
                       && customerAccount.AccountStatus == AccountStatusEnum.Activate
                       && (customerAccount.AccountStatus != AccountStatusEnum.DebtSale || customerAccount.AccountStatus != AccountStatusEnum.Close))
                {
                    customerAccount.IsShowVerifyEmail = true;
                }
                else
                {
                    customerAccount.IsShowVerifyEmail = false;
                }
            }
            else
            {
                customerAccount = new CustomerAccountData();
                customerAccount.FullName = $"{userAccount.Profile.LastName} {userAccount.Profile.FirstName}";
                customerAccount.CIFNumber = userAccount.Profile.CIFNumber;
                customerAccount.AccountNumber = userAccount.Profile.AccountNumber;
                customerAccount.PhoneNumber = userAccount.Profile.PhoneNumber;
                customerAccount.IdentityNumber = userAccount.Profile.IdentityNumber;
                customerAccount.ApplicationGUID = userAccount.Profile.ApplicationGUID;
                customerAccount.IsHasCard = false;
            }

            // Mapping User Info
            customerAccount.UserID = userAccount.ID;
            customerAccount.UserName = userAccount.Profile.PhoneNumber;
            customerAccount.Avatar = userAccount.Profile.Avatar;
            customerAccount.IsSyncContact = userAccount.Profile.IsSyncContact;
            customerAccount.IsEnableSecurityToken =
                IsEnableSecurityToken(userAccount.ID, userAccount.Profile.DeviceID);
            customerAccount.TotalUnread = NotificationBusiness.GetTotalUnread(userAccount.ID);

            customerAccount.IsMGM = userAccount.Profile.IsMGM.HasValue &&
                                    userAccount.Profile.IsMGM.Value;

            // Get SMS OTP status
            customerAccount.IsSMS = userAccount.Profile.IsSMS;
            customerAccount.SMSModifiedAt = userAccount.Profile.SMSModifiedAt.ToString(PatternEnum.DateTime);

            // Query CRM Tickets Info
            TicketData ticket = null;
            Dictionary<string, TicketData> tickets = new Dictionary<string, TicketData>();
            if (customerAccount.RequireCardKYC())
            {
                CRMBusiness.GetTicket(
                    requestID,
                    userAccount.Profile.CIFNumber,
                    out ticket,
                    out _,
                    out _);
            }
            tickets.Add("CardKYC", ticket ?? GetDefaultTicket());
            customerAccount.Tickets = tickets;

            // Check renew card
            customerAccount.IsRenewCardSigned = false;
            customerAccount.IsRenewCard = false;
            RenewCardBusiness.GetInsuranceContractData(customerAccount.IdentityNumber, out InsuranceContractData insurance);
            if (insurance != null)
            {
                customerAccount.IsRenewCardSigned = insurance.IsSigned;
                customerAccount.IsInsuranceSigned = insurance.IsSigned;

                if (insurance.IsSigned == false && FunctionBase.IsNullOrWhiteSpace(insurance.PdfPathUpload) == false)
                {
                    customerAccount.IsInsuranceSigned = false;
                }
            }

            LoanApplicationDAO loanApplicationDao = LoanApplicationContext.GetLoanApplicationByPhoneNumber(customerAccount.UserName);
            if (loanApplicationDao != null)
            {
                customerAccount.IsInsurance = loanApplicationDao.BaoHiemTheVay.ToLower() == "yes";
                if (customerAccount.AddressInfo == null || customerAccount.AddressInfo.Count == 0)
                {
                    loanApplicationDao.GetAddress(
                        loanApplicationDao.RegisteredAddressCity,
                        loanApplicationDao.RegisteredAddressDistrict, 
                        loanApplicationDao.RegisteredAddressWard,
                        out string cityName,
                        out string districtName,
                        out string wardName);

                    customerAccount.AddressInfo = new List<AddressInfo>{ new AddressInfo
                    {
                        AddressType = "ADTPLGLA",
                        City = cityName,
                        Region = districtName,
                        Street = $"{loanApplicationDao.RegisteredAddressStreet}, {wardName}",
                        Address = $"{loanApplicationDao.RegisteredAddressStreet}, {wardName}, {districtName}, {cityName}"
                    }};
                }
            }

            bool checkRenewCard = RenewCardBusiness.QueryRenewCard(requestID, customerAccount.PhoneNumber, out RenewCardResponse renewCard, out responseCode, out description);
            bool isRenewCard = RenewCardBusiness.CheckCardRenew(customerAccount.AccountNumber);
            if (isRenewCard && checkRenewCard)
            {
                if (renewCard.ReissueReason == RenewCardEnum.RenewCard && renewCard.CardStatus == CardStatusEnum.PersonificationWaiting)
                {
                    customerAccount.IsRenewCard = true;
                    customerAccount.IsRequireCardKYC = false;
                }
            }

            customerAccount.EmbossingName = FunctionBase.GetEmbossingName(customerAccount.FullName);
            customerAccount.RenewCreditLimit = (customerAccount.CardLimit.ToString("#,###,###") + " VND").Replace(".", ",");

            // Query E-Contract
            if (FunctionBase.IsNullOrWhiteSpace(userAccount.Profile.CIFNumber) == false
                && FunctionBase.IsNullOrWhiteSpace(userAccount.Profile.ApplicationGUID) == false)
            {
                //Mobile when click button "Ký hợp đồng ngay" will use this CIFNumber to call API CustomerEContractQuery
                customerAccount.CIFNumber = userAccount.Profile.CIFNumber;
                bool isHasEContract = EContractBusiness.QueryEContract(
                    requestID,
                    userAccount.Profile.CIFNumber,
                    string.Empty,
                    out EContractData contract,
                    out _);

                if (isHasEContract)
                {
                    customerAccount.Contract = contract;
                    customerAccount.IsContractOnline = true;
                    customerAccount.IsContractSigned = contract.IsContractSigned;
                    customerAccount.IsContractFinish = contract.IsContractFinish;
                    customerAccount.IsContractEmbossedCard = !string.IsNullOrEmpty(contract.EmbossedCardInfo);
                    if (customerAccount.IsContractEmbossedCard)
                    {
                        CRMBusiness.GetTicket(
                            requestID,
                            customerAccount.CIFNumber,
                            CustomerServiceEnum.TicketTypeEmbossedInfo,
                            out TicketData embossedInfoTicket,
                            out _,
                            out _);
                        if (embossedInfoTicket != null)
                        {
                            if (embossedInfoTicket.RequestStatus == "N00")
                            {
                                customerAccount.IsContractEmbossedCardTicketProcessing = true;
                            }
                        }
                    }
                }
            }

            List<MenuDashboardData> listMenuDashboard = GeneralBusiness.GetMenuDashboards(customerAccount.IsHasCard);
            if (customerAccount.IsHasCard == false && customerAccount.IsContractOnline)
            {
                listMenuDashboard = listMenuDashboard.Where(d => d.MenuIcon != "dangkymothe").ToList();
            }

            // Menu & Dashboard
            customerAccount.Dashboard = listMenuDashboard;
            customerAccount.Menu = GeneralBusiness.GetMenuBars(customerAccount.IsHasCard);

            // Check Liveness
            customerAccount.LivenessCheck = new LivenessCheckData();
            if (IsFilterLiveness == true)
            {
                customerAccount.LivenessCheck.ActivationRequest = ActivationLivenessCheckByBranchCode.Contains(customerAccount.BranchCode)
                     || ActivationLivenessCheckByCardType.Contains(customerAccount.CardType);
            }
            else
            {
                customerAccount.LivenessCheck.ActivationRequest = true;
            }
            customerAccount.LivenessCheck.ApplicationForm = IsApplicationFormLiveness;
            customerAccount.LivenessCheck.CustomerUpdateInfo = IsCustomerUpdateInfoLiveness;
            // Get MaxCountVerifySelfie 
            customerAccount.LivenessCheck.MaxCountVerifySelfie = MaxCountVerifySelfie;

            // Check Staff
            customerAccount.IsStaff = HRMStaffBusiness.VerifyStaff(requestID, userAccount.Profile.PhoneNumber, userAccount.Profile.IdentityNumber);

            // Check Telco Scoring
            #region Telco Scoring
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.PhoneNumber, userAccount.Profile.PhoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "TelcoScoringQuery";
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            if (responseInfo.ResponseCode == ResponseEnum.Success)
            {
                Dictionary<string, object> responseData = FunctionBase.Deserialize<Dictionary<string, object>>(responseInfo.Data);
                customerAccount.IsRequestTelcoScoring = bool.Parse(responseData["IsRequestTelcoScoring"].ToString());
                if (customerAccount.IsRequestTelcoScoring)
                {
                    customerAccount.TelcoScoring = responseData["TelcoScoring"].ToString();
                }
            }
            #endregion

            // Create Login Session
            if (isGenerateSession)
            {
                GenerateSession(channelID, customerAccount);
            }

            // Amazon Pre-Sign URL
            PreSignURL(customerAccount);

            return true;
        }

        private static void PreSignURL(CustomerAccountData customerAccount)
        {
            string avatar = (customerAccount.Avatar + string.Empty).ToLower();
            if (string.IsNullOrWhiteSpace(avatar) == false &&
                avatar.Contains("s3"))
            {
                AmazonBusiness.GetPreSignedUrl(customerAccount.Avatar, out string preSignedUrl);
                customerAccount.Avatar = preSignedUrl;
            }
        }

        private static string GetClearPassword(string rawRequestID, string password)
        {
            int keyLength = CryptographyBase.AesKeySizeEnum.Length256 / 8;
            string masterKey = FunctionBase.ExtractLeft(UserAccountBusiness.SecretKey + rawRequestID, keyLength);
            masterKey = FunctionBase.ConvertToBase64String(masterKey);

            return CryptographyBase.DecryptSymmetric(masterKey, password);
        }

        public static bool IsInvalidCredentials(
            string rawRequestID,
            string password,
            string hashPassword)
        {
            password = GetClearPassword(rawRequestID, password);
            if (FunctionBase.IsNullOrWhiteSpace(password, hashPassword))
            {
                return false;
            }

            PasswordVerificationResult result = PasswordHashBase.VerifyHashedPassword(hashPassword, password);
            return result != PasswordVerificationResult.Success;
        }

        private static bool GenerateSession(
            string channelID,
            CustomerAccountData customerAccount)
        {
            CustomerProfileData customerProfile = new CustomerProfileData();
            customerProfile.AccountID = customerAccount.AccountID;
            customerProfile.UserID = customerAccount.UserID;
            customerProfile.UserName = customerAccount.UserName;
            customerProfile.FullName = customerAccount.FullName;
            customerProfile.CIFNumber = customerAccount.CIFNumber;
            customerProfile.AccountNumber = customerAccount.AccountNumber;
            customerProfile.IdentityNumber = customerAccount.IdentityNumber;
            customerProfile.PhoneNumber = customerAccount.PhoneNumber;
            customerProfile.IsHasLoanApplication = customerAccount.IsHasLoanApplication;
            customerProfile.IsHasEContract = customerAccount.IsContractOnline;
            customerProfile.IsHasFasmo = customerAccount.IsHasFasmo;

            SessionData sessionData = new SessionData();
            sessionData.AppType = ChannelEnum.GetAppType(channelID);
            sessionData.UserName = customerAccount.UserName;
            sessionData.OwnerID = customerAccount.UserName;
            sessionData.UserProfile = customerProfile;

            string accessToken = TokenBusiness.GenerateToken(sessionData);
            customerAccount.AccessToken = accessToken;
            return true;
        }

        private static bool CreateAccount(
            string rawRequestID,
            string userName,
            string userPassword,
            DeviceData device,
            CustomerAccountData customerInfo,
            out string description)
        {
            description = string.Empty;

            DateTime dateTimeCreate = DateTime.Now;
            List<string> names = customerInfo.FullName.Split(' ').ToList();
            List<string> firstNames = new List<string>();
            for (int i = 1; i < names.Count; i++)
            {
                firstNames.Add(names[i]);
            }

            UserProfileData userProfile = new UserProfileData();
            userProfile.CardMask = customerInfo.CardNumber;
            userProfile.AccountNumber = customerInfo.AccountNumber;
            userProfile.Email = customerInfo.Email;
            userProfile.PhoneNumber = customerInfo.PhoneNumber;
            userProfile.CIFNumber = customerInfo.CIFNumber;
            userProfile.DateTimeCreate = dateTimeCreate;
            userProfile.DateTimeModify = dateTimeCreate;
            userProfile.FirstName = string.Join(" ", firstNames);
            userProfile.LastName = names[0];
            userProfile.LastLoginDate = DateTime.Now;
            userProfile.DeviceID = device.DeviceID;
            userProfile.DeviceModel = device.DeviceModel;
            userProfile.DeviceOSVersion = device.DeviceOSVersion;
            userProfile.IsSyncContact = false;
            userProfile.FullName = customerInfo.FullName;
            userProfile.IdentityNumber = customerInfo.IdentityNumber;
            userProfile.IsHasCard = string.IsNullOrWhiteSpace(customerInfo.CIFNumber) == false;
            userProfile.IsVerifyEmail = LoanApplicationContext.GetLoanApplicationFromKey(userName, customerInfo.IdentityNumber)?.IsVerifyEmail ?? false;

            UserAccountData userAccount = new UserAccountData();
            PasswordHasher<UserAccountData> passwordHasher = new PasswordHasher<UserAccountData>();
            string hashPassword = passwordHasher.HashPassword(userAccount, userPassword);
            userAccount.UserName = userName;
            userAccount.Password = hashPassword;
            userAccount.IsCurrentAssignee = false;
            userAccount.IsSystemAdmin = false;
            userAccount.IsVerified = true;
            userAccount.AccountStatus = UserAccountStatusEnum.Activated;
            userAccount.Profile = userProfile;
            userAccount.DateTimeCreate = dateTimeCreate;
            userAccount.DateTimeModify = dateTimeCreate;

            return UserAccountContext.CreateAccount(userAccount);
        }

        public static bool UpdateAccount(
            string cifNumber,
            int userID,
            string avatar,
            out string imageUrl)
        {
            // Upload to amazon s3
            imageUrl = string.Empty;
            string fileName = $"Avatar/{cifNumber}_{FunctionBase.GetGUID()}.{FileExtensionEnum.JPG}";
            bool result = AmazonBusiness.UploadImage(fileName, avatar, out string avatarUrl);
            if (result == false)
            {
                return false;
            }

            AmazonBusiness.GetPreSignedUrl(avatarUrl, out imageUrl);
            return UserAccountContext.UpdateAccount(userID, avatarUrl);
        }

        public static bool UpdateLastLoginInfo(UserAccountData userAccount, DeviceData device)
        {
            UserProfileData profile = userAccount.Profile;
            profile.DeviceID = device.DeviceID;
            profile.DeviceOSVersion = device.DeviceOSVersion;
            profile.DeviceModel = device.DeviceModel;
            profile.LastLoginDate = DateTime.Now;
            profile.IsMockLocation = device.IsMockLocation;
            profile.IsJailBroken = device.IsJailBroken;

            UserAccountContext.InsertLoginRecord(userAccount.ID, true, device);
            return UserAccountContext.UpdateProfile(profile);
        }

        public static bool UpdateLoanProfile(UserProfileData profile)
        {
            return UserAccountContext.UpdateLoanProfile(profile);
        }

        public static bool RequestPassword(
            string requestID,
            string rawRequestID,
            string userName,
            string identityNumber,
            out string tokenCode,
            out string responseCode,
            out string description)
        {
            tokenCode = string.Empty;

            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(userName);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserOrIdentityNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }


            string customerProfile;
            string customerIdentity;

            if (userAccount.Profile.IsHasCard)
            {
                if (CMSBusiness.QueryCustomerByPhoneNumber(
                    requestID,
                    userAccount.UserName,
                    out CustomerAccountData customerAccount,
                    out _,
                    out _) == false)
                {
                    responseCode = UserResponseEnum.UserOrIdentityNotExist;
                    description = UserResponseEnum.GetDescription(responseCode);
                    return false;
                }

                customerProfile = customerAccount.AccountNumber;
                customerIdentity = customerAccount.IdentityNumber;
            }
            else
            {
                customerProfile = userAccount.UserName;
                customerIdentity = userAccount.Profile.IdentityNumber;
            }

            if (customerIdentity != identityNumber)
            {
                responseCode = UserResponseEnum.UserOrIdentityNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            return OTPBusiness.SendOTP(
                requestID,
                rawRequestID,
                customerProfile,
                OTPActionEnum.PasswordReset,
                out tokenCode,
                out int otpTimeout,
                out responseCode,
                out description);
        }

        public static bool ConfirmPassword(
            string requestID,
            string rawRequestID,
            string userName,
            string tokenCode,
            string otpNumber,
            out string responseCode,
            out string description)
        {
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(userName);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            bool result = OTPBusiness.ConfirmOTP(
                requestID,
                rawRequestID,
                userName,
                OTPActionEnum.PasswordReset,
                tokenCode,
                otpNumber,
                out responseCode,
                out description);

            // Add to cache
            if (result)
            {
                CreateOTPAction(userName, OTPActionEnum.PasswordReset);
            }

            return result;
        }

        public static bool UpdatePassword(
            string rawRequestID,
            string userName,
            string passwordOld,
            string passwordNew,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(userName);

            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            string userPasswordNew = GetClearPassword(rawRequestID, passwordNew);
            if (IsStrongPassword(userPasswordNew) == false)
            {
                responseCode = UserResponseEnum.PasswordInvalid;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (IsInvalidCredentials(rawRequestID, passwordOld, userAccount.Password))
            {
                responseCode = UserResponseEnum.UserUnauthorized;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;

            }

            PasswordHasher<UserAccountData> passwordHasher = new PasswordHasher<UserAccountData>();
            string hashPassword = passwordHasher.HashPassword(userAccount, userPasswordNew);
            return UserAccountContext.UpdatePassword(userName, hashPassword);
        }

        public static bool ResetPassword(
            string rawRequestID,
            string userName,
            string password,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;

            // Validate Password Rule
            string userPassword = GetClearPassword(rawRequestID, password);
            if (IsStrongPassword(userPassword) == false)
            {
                responseCode = UserResponseEnum.PasswordInvalid;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;

            }
            // Validate OTP last action
            if (IsHasOTPAction(userName, OTPActionEnum.PasswordReset))
            {
                RemoveOTPAction(userName);
            }
            else
            {
                responseCode = ResponseEnum.BadRequest;
                description = string.Empty;
                return false;
            }

            // Validate Account
            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(userName);
            if (userAccount == null)
            {
                responseCode = UserResponseEnum.UserNotExist;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            if (userAccount.AccountStatus == UserAccountStatusEnum.Locked)
            {
                responseCode = UserResponseEnum.UserLocked;
                description = UserResponseEnum.GetDescription(responseCode);
                return false;
            }

            PasswordHasher<UserAccountData> passwordHasher = new PasswordHasher<UserAccountData>();
            string hashPassword = passwordHasher.HashPassword(userAccount, userPassword);
            return UserAccountContext.UpdatePassword(userName, hashPassword);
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


        public static bool ToggleSecurityToken(int userID, DeviceData deviceInfo, bool isEnable)
        {
            return isEnable
                ? UserAccountBusiness.EnableSecurityToken(userID, deviceInfo)
                : UserAccountBusiness.DisableSecurityToken(userID, deviceInfo.DeviceID);
        }

        private static bool IsEnableSecurityToken(int userID, string deviceID)
        {
            if (string.IsNullOrWhiteSpace(deviceID))
            {
                return false;
            }

            TokenSecurityData securityToken = UserAccountContext.IsEnableSecurityToken(userID, deviceID);
            return securityToken != null;
        }

        private static bool EnableSecurityToken(int userID, DeviceData device)
        {
            TokenSecurityData securityToken = new TokenSecurityData();
            securityToken.UserID = userID;
            securityToken.DeviceID = device.DeviceID;
            securityToken.Token = string.Empty;
            securityToken.SecurityType = device.SecurityType;
            securityToken.DateTimeExpire = DateTime.Now.AddDays(30);
            securityToken.DateTimeModify = DateTime.Now;
            securityToken.IsDisable = false;

            return UserAccountContext.EnableSecurityToken(securityToken);
        }

        private static bool DisableSecurityToken(int userID, string deviceID)
        {
            return UserAccountContext.DisableSecurityToken(userID, deviceID);
        }

        public static bool RegisterTokens(TokenFirebaseData fireBaseToken)
        {
            return UserAccountContext.InsertOrUpdateFirebase(fireBaseToken);
        }

        public static List<string> GetFirebaseTokens(ICollection<string> listReceivers)
        {
            return UserAccountContext.GetFirebaseTokens(listReceivers);
        }

        public static bool GetFirebaseToken(string deviceID, out string token)
        {
            return UserAccountContext.GetFirebaseToken(deviceID, out token);
        }

        public static bool SaveContacts(
            int userID,
            string cifNumber,
            List<ContactReq> contacts)
        {
            long dateTimeCurrent = FunctionBase.GetDateTimeModify();

            ContactData contact = new ContactData();

            contact.PhoneNumber = cifNumber;
            contact.DateTimeCreate = dateTimeCurrent;
            contact.DateTimeModify = dateTimeCurrent;
            foreach (ContactReq item in contacts)
            {
                // Contact without phone => SKIP
                if (item.Phones.Count == 0)
                {
                    continue;
                }
                contact.ContactIdentifier = item.ContactIdentifier;
                foreach (ContactPhone itm in item.Phones)
                {
                    if (contact.Phones.Any(c => c.PhoneNumber == itm.PhoneNumber)) continue;

                    ContactPhoneData contactPhone = new ContactPhoneData();
                    // Normalize Data
                    contactPhone.DisplayName = FunctionBase.ExtractLeft(item.DisplayName, 250);
                    contactPhone.GivenName = FunctionBase.ExtractLeft(item.GivenName, 250);
                    contactPhone.MiddleName = FunctionBase.ExtractLeft(item.MiddleName, 250);
                    contactPhone.PrefixName = FunctionBase.ExtractLeft(item.PrefixName, 250);
                    contactPhone.SuffixName = FunctionBase.ExtractLeft(item.SuffixName, 250);
                    contactPhone.FamilyName = FunctionBase.ExtractLeft(item.FamilyName, 250);
                    contactPhone.CompanyName = FunctionBase.ExtractLeft(item.CompanyName, 250);
                    contactPhone.JobTitle = FunctionBase.ExtractLeft(item.JobTitle, 250);
                    contactPhone.PhoneNumber = FunctionBase.ExtractLeft(itm.PhoneNumber, 50);
                    contactPhone.PhoneType = FunctionBase.ExtractLeft(itm.PhoneType, 250);
                    contact.Phones.Add(contactPhone);
                }
            }
            bool result = ContactBusiness.SaveContacts(cifNumber, contact);
            if (result)
            {
                UserAccountContext.UpdateSyncContactFlag(userID);
            }

            return result;
        }

        public static bool GetTicket(
            string requestID,
            string cifNumber,
            long ticketID,
            out TicketData ticket)
        {
            bool result = CRMBusiness.GetTicket(
                requestID,
                cifNumber,
                out ticket,
                out _,
                out string description);

            if (result == false)
            {
                LogController.LogTrace(requestID, description);
                return false;
            }

            result = ticket.TicketID == ticketID;
            if (result == false)
            {
                ticket = null;
            }

            return result;
        }

        public static bool IsDeviceIDMatchUser(
            string deviceID,
            CustomerProfileData customerProfile)
        {
            List<LoanApplicationDAO> applications = LoanApplicationContext.GetLoanApplicationFromDeviceID(deviceID);
            if (applications == null)
            {
                return true;
            }
            foreach (LoanApplicationDAO application in applications)
            {
                if (application.PhoneNumber != customerProfile.PhoneNumber)
                {
                    return false;
                }
                if (application.FullName == null || customerProfile.FullName == null)
                {
                    return false;
                }
                if (FunctionBase.RemoveUnicode(application.FullName.ToUpper()) != FunctionBase.RemoveUnicode(customerProfile.FullName.ToUpper()))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool CreateOrUpdateTicket(
            string requestID,
            string deviceID,
            string latitude,
            string longitude,
            bool isMockLocation,
            bool isJailBroken,
            CustomerProfileData customerProfile,
            List<DocumentData> documents,
            bool isLivenessCheck,
            string livenessCheckRequestID,
            string livenessCheckType,
            string currentAddress,
            out TicketData ticket,
            out string description)
        {
            ticket = null;
            description = string.Empty;

            if (IsCheckDeviceID == true && IsDeviceIDMatchUser(deviceID, customerProfile) == false)
            {
                CRMBusiness.SaveTicket(
                    requestID,
                    customerProfile.CIFNumber,
                    customerProfile.IsHasEContract,
                    null,
                    isLivenessCheck,
                    livenessCheckRequestID,
                    livenessCheckType,
                    latitude,
                    longitude,
                    deviceID,
                    isMockLocation,
                    isJailBroken,
                    true,
                    CustomerServiceEnum.TicketTypeEActive,
                    true,
                    currentAddress,
                    out _,
                    out string _,
                    out _);
                description = "Thiết bị đã được sử dụng đăng ký khoản vay cho khách hàng khác";
                return false;
            }

            bool result = UploadDocuments(customerProfile.CIFNumber, documents);
            if (result == false)
            {
                LogController.LogTrace(requestID, "Upload S3 failure.");
                return false;
            }

            return CRMBusiness.SaveTicket(
                requestID,
                customerProfile.CIFNumber,
                customerProfile.IsHasEContract,
                documents,
                isLivenessCheck,
                livenessCheckRequestID,
                livenessCheckType,
                latitude,
                longitude,
                deviceID,
                isMockLocation,
                isJailBroken,
                false,
                CustomerServiceEnum.TicketTypeEActive,
                false,
                currentAddress,
                out ticket,
                out string _,
                out description);
        }

        private static TicketData GetDefaultTicket()
        {
            DocumentData avatar = new DocumentData();
            avatar.DocumentType = CRMDocumentTypeEnum.Customer;

            DocumentData contractPage01 = new DocumentData();
            contractPage01.DocumentType = CRMDocumentTypeEnum.Contract;
            contractPage01.SortOrder = 1;

            DocumentData contractPage02 = new DocumentData();
            contractPage02.DocumentType = CRMDocumentTypeEnum.Contract;
            contractPage02.SortOrder = 2;

            DocumentData contractPage03 = new DocumentData();
            contractPage03.DocumentType = CRMDocumentTypeEnum.Contract;
            contractPage03.SortOrder = 3;

            List<DocumentData> documents = new List<DocumentData>();
            documents.Add(avatar);
            documents.Add(contractPage01);
            documents.Add(contractPage02);
            documents.Add(contractPage03);

            TicketData ticket = new TicketData();
            ticket.Documents = documents;
            return ticket;
        }


        public static bool SendNotification(NotificationRequestData requestContent)
        {
            switch (requestContent.NotificationType)
            {
                case NotificationTypeEnum.SmartOTP:
                    return SendNotificationWithoutHistory(requestContent);

                default:
                    return SendNotificationWithHistory(requestContent);
            }
        }

        private static bool SendNotificationWithoutHistory(NotificationRequestData requestContent)
        {
            bool isHasCIFNumber = string.IsNullOrWhiteSpace(requestContent.CIFNumber) == false;
            if (isHasCIFNumber)
            {
                bool result = CMSBusiness.QueryCustomerByCIFNumber(
                    requestContent.RequestID,
                    requestContent.CIFNumber,
                    out CustomerAccountData customer,
                    out _,
                    out string description);

                if (result == false)
                {
                    LogController.LogTrace(requestContent.RequestID, description);
                    return false;
                }

                requestContent.PhoneNumber = customer.PhoneNumber;
            }

            return NotificationBusiness.SendNotification(requestContent.RequestID, requestContent);
        }

        private static bool SendNotificationWithHistory(NotificationRequestData requestContent)
        {
            string description;
            string phoneNumber = requestContent.PhoneNumber;
            bool isHasCIFNumber = string.IsNullOrWhiteSpace(requestContent.CIFNumber) == false;

            if (isHasCIFNumber)
            {
                bool result = CMSBusiness.QueryCustomerByCIFNumber(
                    requestContent.RequestID,
                    requestContent.CIFNumber,
                    out CustomerAccountData customer,
                    out _,
                    out description);

                if (result == false)
                {
                    LogController.LogTrace(requestContent.RequestID, description);
                    return false;
                }

                phoneNumber = customer.PhoneNumber;
            }

            UserAccountData userAccount = UserAccountContext.GetAccountByUserName(phoneNumber);
            if (userAccount == null)
            {
                description = UserResponseEnum.GetDescription(UserResponseEnum.UserNotExist);
                LogController.LogTrace(requestContent.RequestID, description);
                return false;
            }

            NotificationInsertData notification = new NotificationInsertData();
            notification.NotificationID = 0;
            notification.NotificationType = NotificationTypeEnum.AppNotification;
            notification.NotificationTitle = requestContent.Title;
            notification.FullContent = requestContent.Content;
            notification.ShortDescription = requestContent.ShortDescription ?? requestContent.Content;
            notification.Receivers.Add(userAccount.UserName);
            notification.UserIDCreate = 0;
            notification.Payload = requestContent.Payload;
            notification.DateTimeCreate = DateTime.Now;

            return NotificationBusiness.InsertNotifications(requestContent.RequestID, notification);
        }

        public static bool LockAccount(string requestID, string cifNumber)
        {
            bool result = CMSBusiness.QueryCustomerByCIFNumber(
                requestID,
                cifNumber,
                out CustomerAccountData customer,
                out _,
                out string description);

            if (result == false)
            {
                LogController.LogTrace(requestID, description);
                return false;
            }

            return UserAccountContext.LockAccount(customer.PhoneNumber);
        }

        public static bool UpdateMGMProfile(
            CustomerProfileData customer,
            MGMData mgm)
        {
            UserProfileData profile = new UserProfileData();
            profile.CIFNumber = customer.CIFNumber;
            profile.PhoneNumber = customer.PhoneNumber;
            profile.IsMGM = true;
            profile.MGMCode = mgm.Code;
            profile.MGMNote = mgm.Note;

            return UserAccountContext.UpdateMGMProfile(profile);
        }

        public static bool RequestUpdateDevice(
            string requestID,
            string rawRequestID,
            string accountNumber,
            out string tokenCode,
            out string responseCode,
            out string description)
        {
            return OTPBusiness.SendOTP(
                requestID,
                rawRequestID,
                accountNumber,
                OTPActionEnum.DeviceUpdate,
                out tokenCode,
                out int otpTimeout,
                out responseCode,
                out description);
        }

        public static bool ConfirmUpdateDevice(
            string requestID,
            string rawRequestID,
            DeviceUpdateRequestData requestContent,
            out object responseContent,
            out string responseCode,
            out string description)
        {
            responseContent = null;

            bool result = OTPBusiness.ConfirmOTP(
                requestID,
                rawRequestID,
                requestContent.AccountNumber,
                OTPActionEnum.DeviceUpdate,
                requestContent.TokenCode,
                requestContent.OTPNumber,
                out responseCode,
                out description);

            if (result == false)
            {
                return false;
            }

            return EContractBusiness.UpdateDevice(
                requestID,
                requestContent,
                out responseContent,
                out responseCode,
                out description);
        }

        public static bool QueryEContract(
            string requestID,
            string cifNumber,
            string loanType,
            out object response,
            out string code)
        {
            response = null;
            bool result = EContractBusiness.QueryEContract(
                requestID,
                cifNumber,
                loanType,
                out EContractData eContract,
                out code);

            if (result == false)
            {
                return false;
            }

            bool isTicketFinish = false;
            Dictionary<string, object> content = new Dictionary<string, object>();

            if (eContract.EContractStatus != EContractStatusEnum.Draft)
            {
                result = CRMBusiness.GetTicket(
                    requestID,
                    cifNumber,
                    out TicketData ticket,
                    out _,
                    out _);

                if (result)
                {
                    isTicketFinish = ticket.RequestStatus == CRMTicketStatusEnum.Done03;
                    content.Add("Ticket", ticket);
                }
            }

            content.Add("IsRequiredCardKYC", isTicketFinish == false);
            content.Add("EContract", eContract);
            response = content;
            return true;
        }

        public static void CustomerUpdateInfoValidPhoneNumber(string requestID, string phoneNumber,
                                                               out string responseCode,
                                                               out string description)
        {
            responseCode = ResponseEnum.Success;
            description = "Số điện thoại không tồn tại";
            // Check phone number is not used (Username)
            if (UserAccountContext.IsUserExist(phoneNumber))
            {
                responseCode = UserResponseEnum.UserExisted;
                description = PluginSetting.Get(PluginSettingEnum.CustomerUpdateInfoCheckPhoneNumberContent);
            }
        }
        public static void CheckExistUpdateInfoPhoneNumber(string phoneNumber, string accountNumber)
        {
            UserAccountContext.UpdateInfoLockAccount(phoneNumber, accountNumber);
        }

        public static bool CheckIsEmailExist(string email, string phone)
        {
            return UserAccountContext.IsEmailExist(email, phone);
        }

        public static void VappPermissionGetAllDataConfig(out object responseContent,
                                                                out string responseCode,
                                                                out string description)
        {
            description = "";
            responseCode = ResponseEnum.Success;
            responseContent = VappPermissionContext.VappPermissionGetAllDataConfig();
        }

        public static void VappPermissionGetStatus(string phoneNumber, string acceptType,
                                                                out object responseContent,
                                                                out string responseCode,
                                                                out string description)
        {
            description = "";
            responseContent = null;
            if (!VappPermissionContext.VappPermissionExist(acceptType))
            {
                responseCode = ResponseEnum.NotFound;
                description = "Điều Khoản điều kiện không tồn tại";
                return;
            }

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            bool status = VappPermissionContext.VappPermissionGetStatus(phoneNumber, acceptType);
            dictionary.Add("IsChecked", status);
            responseCode = ResponseEnum.Success;
            responseContent = dictionary;
        }

        public static void VappPermissionUpdateStatus(string phoneNumber,
                                                                string acceptType,
                                                                bool isChecked,
                                                                string channel,
                                                                out string responseCode,
                                                                out string description)
        {
            description = "";
            if (!VappPermissionContext.VappPermissionExist(acceptType))
            {
                responseCode = ResponseEnum.NotFound;
                description = "Điều Khoản điều kiện không tồn tại";
                return;
            }

            VappPermissionContext.VappPermissionUpdateStatus(phoneNumber, acceptType, isChecked, channel);
            responseCode = ResponseEnum.Success;
        }

        public static OmniCustomerResponseData OmniCheckCustomer(
            string requestID,
            string phoneNumber)
        {
            OmniCustomerResponseData result = OmniBusiness.CheckCustomer(requestID, phoneNumber);

            if (result != null)
            {
                return result;
            }

            return null;
        }
    }
}