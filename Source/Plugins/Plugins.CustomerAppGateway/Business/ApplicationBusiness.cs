using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using Amazon.SimpleEmail.Model;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using LoanApplicationContext = Plugins.CustomerAppGateway.Providers.LoanApplicationContext;
namespace Plugins.CustomerAppGateway.Business
{
    public static class ApplicationBusiness
    {
        private static readonly bool IsIdentityTelcoScoring = PluginSetting.Get<bool>(PluginSettingEnum.IsIdentityTelcoScoring);
        private static readonly string Website_URL_ValidateEmail = PluginSetting.Get<string>(PluginSettingEnum.Website_URL_ValidateEmail);
        private static readonly string VerifyEmailTemplate = PluginSetting.Get(PluginSettingEnum.VerifyEmailTemplate);
        private static readonly string EmailBannerUrl = PluginSetting.Get(PluginSettingEnum.EmailBannerUrl);
        private static readonly string EmailLogoUrl = PluginSetting.Get(PluginSettingEnum.EmailLogoUrl);
        private static readonly string AWSSenderName = PluginSetting.Get(PluginSettingEnum.AWSSenderName);
        private static readonly string AWSSenderEmail = PluginSetting.Get(PluginSettingEnum.AWSSenderEmail);
        private static readonly string AWSAccessID = PluginSetting.Get<string>(PluginSettingEnum.AWSAccessID);
        private static readonly string AWSSecretKey = PluginSetting.Get<string>(PluginSettingEnum.AWSSecretKey);
        private static readonly int EmailSendingLimit = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLimit);
        private static readonly int EmailSendingLockTime = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLockTime);
        public static bool Query(
            string requestID,
            int userID,
            out ApplicationData application)
        {
            application = null;

            bool result = UserAccountBusiness.GetUser(userID, out UserAccountData user);
            if (result == false)
            {
                return false;
            }

            bool isMaybeLost = false;   // detect timeout issue cause lost link between vApp and vCAS
            string applicationGUID = user.Profile.ApplicationGUID;
            string customerID = string.Empty;

            if (string.IsNullOrWhiteSpace(applicationGUID))
            {
                isMaybeLost = true;
                applicationGUID = Guid.Empty.ToString();
                customerID = userID.ToString();
            }

            LoanApplicationData loanApplication = new LoanService(requestID).Query(applicationGUID, customerID);
            if (loanApplication == null)
            {
                return false;
            }

            // Rebind data between vApp and vCAS, lost due to timeout
            if (isMaybeLost)
            {
                user.Profile.ApplicationGUID = loanApplication.ApplicationGUID;
                UserAccountBusiness.UpdateLoanProfile(user.Profile);
            }

            application = loanApplication.ToApplicationData();
            #region Get Consutant Sale
            // Get ConsultantSale email from MGM flow or auto assign
            LogController.LogDebug($"Get Consutant sale when query loan application {application.ApplicationNumber}");
            if (string.IsNullOrEmpty(application.ConsultantSale))
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(PluginFieldEnum.PhoneNumber, application.Personal.PhoneNumber);

                RequestData requestInfo = new RequestData();
                requestInfo.Function = FunctionAPIEnum.ApplicationMGMF0GetSale;
                requestInfo.Data = FunctionBase.Serialize(data);

                // Call api application gateway get MGMF0 sale
                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                application.ConsultantSale = responseInfo.Data;
                LogController.LogDebug($"Get Consutant sale from F1: {responseInfo.Data}");
            }

            #endregion
            #region Telco Scoring
            if (IsIdentityTelcoScoring && !application.IsRejectedTelcoScoring && string.IsNullOrEmpty(application.TelcoScoringExpireDate))
            {
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add(PluginFieldEnum.PhoneNumber, user.Profile.PhoneNumber);

                RequestData requestInfo = new RequestData();
                requestInfo.RawRequestID = application.ApplicationGUID;
                requestInfo.RequestID = application.RequestID;
                requestInfo.Function = "TelcoScoringIdentity";
                requestInfo.Data = FunctionBase.Serialize(data);

                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                if (responseInfo.ResponseCode == ResponseEnum.Success)
                {
                    Dictionary<string, object> responseData = FunctionBase.Deserialize<Dictionary<string, object>>(responseInfo.Data);
                    application.IsRequestTelcoScoring = bool.Parse(responseData["IsRequestTelcoScoring"].ToString());
                    application.IsRejectedTelcoScoring = bool.Parse(responseData["IsRejectedTelcoScoring"].ToString());
                    if (application.IsRequestTelcoScoring)
                    {
                        application.TelcoScoring = responseData["TelcoScoring"].ToString();
                        application.CustomerStep = 1;
                    }
                }
            }
            #endregion
            return application != null;
        }

        public static bool Reset(string requestID, CustomerProfileData customer, string IsChangeDevice)
        {
            bool result = UserAccountBusiness.GetUser(customer.UserID, out UserAccountData user);
            if (result == false ||
                string.IsNullOrWhiteSpace(user.Profile.ApplicationGUID))
            {
                return false;
            }

            string applicationGUID = user.Profile.ApplicationGUID;
            LoanApplicationData loanApplication = new LoanService(requestID).Query(applicationGUID, string.Empty);
            if (loanApplication == null)
            {
                return false;
            }

            // Update LoanApplication Status = Cancel if IsChangeDevice = "Y"
            if (!FunctionBase.IsAllNullOrWhiteSpace(IsChangeDevice) && IsChangeDevice == "Y")
            {
                LoanService service = new LoanService(applicationGUID);
                string note = "Tạo lại hồ sơ do chuyển đổi thiết bị khác";
                service.UpdateStatus(
                    applicationGUID,
                    ApplicationStageEnum.Cancel,
                    note);
            }
            // IF loan application has been cancel or deleted, Renew status
            else if (FunctionBase.IsInArray(loanApplication.ApplicationStatus,
                                         ApplicationStageEnum.Cancel,
                                         ApplicationStageEnum.Deleted) == false)
            {
                return false;
            }

            user.Profile.ApplicationGUID = string.Empty;
            UserAccountBusiness.UpdateLoanProfile(user.Profile);
            return true;
        }

        public static bool Save(ref ApplicationData application, out string message)
        {
            bool result = Validate(application, out message);
            if (result == false)
            {
                return false;
            }

            result = UserAccountBusiness.GetUser(application.CustomerID, out UserAccountData user);
            if (result == false)
            {
                return false;
            }

            if (application.CustomerStep == 1 || application.BusinessCustomerType == BusinessCustomerTypeEnum.FarmerCard)
            {
                application.IsCheckEmail = false;
            }

            if (application.CustomerStep > 1 && application.IsCheckEmail)
            {
                if (user.Profile.IsVerifyEmail && application.Personal.Email == user.Profile.Email)
                {
                    application.IsCheckEmail = false;
                    application.Personal.IsVerifyEmail = true;
                }

                if (application.BusinessCustomerType != BusinessCustomerTypeEnum.FarmerCard)
                {
                    if (!user.Profile.IsVerifyEmail || application.Personal.Email != user.Profile.Email)
                    {
                        if (UserAccountBusiness.CheckIsEmailExist(application.Personal.Email, application.Personal.PhoneNumber))
                        {
                            message = "Email đã tồn tại trên hồ sơ khác";
                            return false;
                        }

                        else if (CheckIsVerifyEmail(application.CustomerID, application.Personal.Email) == false)
                        {
                            message = "Email chưa được xác thực. Vui lòng xác thực email.";
                            LogController.LogTrace(application.RequestID, "Invalid Email");
                            return false;
                        }
                    }
                }
            }

            // Standardize Data
            StandardizeApplication(application);


            // Validate loan application
            bool isNewLoan = string.IsNullOrWhiteSpace(user.Profile.ApplicationGUID);
            if (isNewLoan &&
                string.IsNullOrWhiteSpace(application.ApplicationGUID) == false
                ||
                isNewLoan == false &&
                user.Profile.ApplicationGUID?.ToLower() != application.ApplicationGUID?.ToLower())
            {
                LogController.LogTrace(application.RequestID, "Invalid loan application.");
                return false;
            }

            bool isNFC = true;

            if (FunctionBase.IsAllNullOrWhiteSpace(application.ApplicationGUID) == false)
            {
                ApplicationDocumentData documentData = application.Documents.FirstOrDefault(d => d.DocumentType == DocumentTypeEnum.IdentityCard);
                if (documentData != null && documentData.DocumentContent.Count >= 2)
                {
                    isNFC = LoanApplicationContext.IsNFC(Guid.Parse(application.ApplicationGUID), documentData.DocumentContent[0], documentData.DocumentContent[1]);
                }
            }

            LoanApplicationData loanApplication = new LoanApplicationData(application);
            LoanService service = new LoanService(application.RequestID);

            result = service.Save(ref loanApplication, out string responseCode, out message);


            bool isReject =
                responseCode == ApplicationStageEnum.Rejected
                || FunctionBase.IsInArray(responseCode, "RejectedPCB", "RejectedDedup");

            if (result)
            {
                bool isUpdateIdentity =
                    isNewLoan == false &&
                    user.Profile.IdentityNumber != application.Personal.IdentityNumber;

                if (isUpdateIdentity)
                {
                    bool isSuccess = CheckCreditHistory(
                        application.RequestID,
                        application.ApplicationGUID,
                        application.Personal.FullName,
                        application.Personal.PhoneNumber,
                        application.Personal.IdentityNumber,
                        application.Personal.OldIdentityNumber,
                        out responseCode,
                        out message);

                    isReject =
                        isSuccess == false &&
                        FunctionBase.IsInArray(responseCode, "RejectedPCB", "RejectedDedup");
                }

                if (isNewLoan ||
                    isUpdateIdentity)
                {
                    user.Profile.FullName = application.Personal.FullName;
                    user.Profile.IdentityNumber = application.Personal.IdentityNumber;
                    user.Profile.ApplicationGUID = loanApplication.ApplicationGUID;
                    UserAccountBusiness.UpdateLoanProfile(user.Profile);
                }

                application = loanApplication.ToApplicationData();
            }
            // Get ConsultantSale email from MGM flow or auto assign
            if (string.IsNullOrEmpty(application.ConsultantSale))
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(PluginFieldEnum.PhoneNumber, application.Personal.PhoneNumber);

                RequestData requestInfo = new RequestData();
                requestInfo.Function = FunctionAPIEnum.ApplicationMGMF0GetSale;
                requestInfo.Data = FunctionBase.Serialize(data);

                // Call api application gateway get MGMF0 sale
                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                responseCode = responseInfo.ResponseCode;
                application.ConsultantSale = responseInfo.Data;
            }
            if (isReject)
            {
                string note = responseCode == ApplicationStageEnum.Rejected
                    ? "Hệ thống từ chối do cập nhật CMND/CCCD quá số lần quy định."
                    : "Bạn không thỏa điều kiện vay.";

                if (isNewLoan == false)
                {
                    service.UpdateStatus(
                        application.ApplicationGUID,
                        ApplicationStageEnum.Rejected,
                        note);
                }

                application.ApplicationStatus = ApplicationStageEnum.Rejected;
                application.Note = note;

                result = true;
            }
            #region Get Consutant Sale
            // Get ConsultantSale email from MGM flow or auto assign
            LogController.LogDebug($"Get Consutant sale when save loan application {application.ApplicationNumber}");
            if (string.IsNullOrEmpty(application.ConsultantSale))
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(PluginFieldEnum.PhoneNumber, application.Personal.PhoneNumber);

                RequestData requestInfo = new RequestData();
                requestInfo.Function = FunctionAPIEnum.ApplicationMGMF0GetSale;
                requestInfo.Data = FunctionBase.Serialize(data);

                // Call api application gateway get MGMF0 sale
                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                application.ConsultantSale = responseInfo.Data;
                LogController.LogDebug($"Get Consutant sale from F1: {responseInfo.Data}");
            }
            #endregion
            if (FunctionBase.IsNullOrWhiteSpace(loanApplication.ApplicationGUID) == false && result == true && isNFC == true)
            {
                bool resultUpdate = ContactBusiness.UpdateLoanApplicationIDToChipIDData(loanApplication.ApplicationGUID, user.ID);
                if (resultUpdate == false)
                {
                    LogController.LogDebug($"{application.RequestID} Failed to update LoanApplicationID into table ChipIDData");
                }
                else
                {
                    bool UpdateNFCSuccess = ContactBusiness.UpdateIsNFCSuccessToLoanApplication(Guid.Parse(loanApplication.ApplicationGUID), user.ID, isNFC);
                    if (UpdateNFCSuccess == false)
                    {
                        LogController.LogDebug($"{application.RequestID} Failed to update IsNFCSuccess into table LoanApplication");
                    }
                }
                #region Telco Scoring
                if (IsIdentityTelcoScoring && !application.IsRejectedTelcoScoring && string.IsNullOrEmpty(application.TelcoScoringExpireDate))
                {
                    Dictionary<string, object> data = new Dictionary<string, object>();
                    data.Add(PluginFieldEnum.PhoneNumber, user.Profile.PhoneNumber);

                    RequestData requestInfo = new RequestData();
                    requestInfo.RawRequestID = application.ApplicationGUID;
                    requestInfo.RequestID = application.RequestID;
                    requestInfo.Function = "TelcoScoringIdentity";
                    requestInfo.Data = FunctionBase.Serialize(data);

                    ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                    if (responseInfo.ResponseCode == ResponseEnum.Success)
                    {
                        Dictionary<string, object> responseData = FunctionBase.Deserialize<Dictionary<string, object>>(responseInfo.Data);
                        application.IsRequestTelcoScoring = bool.Parse(responseData["IsRequestTelcoScoring"].ToString());
                        application.IsRejectedTelcoScoring = bool.Parse(responseData["IsRejectedTelcoScoring"].ToString());
                        if (application.IsRequestTelcoScoring)
                        {
                            application.TelcoScoring = responseData["TelcoScoring"].ToString();
                            application.CustomerStep = 1;
                        }
                    }
                }
                #endregion
            }

            return result;
        }

        public static bool Finish(string requestID, int userID, string deviceID, out string message)
        {
            bool result = UserAccountBusiness.GetUser(userID, out UserAccountData user);
            if (result == false)
            {
                message = string.Empty;
                return false;
            }

            string applicationGUID = user.Profile.ApplicationGUID;
            return new LoanService(requestID).Finish(applicationGUID, deviceID, out message);
        }

        public static bool Submit(string requestID, int userID, out string message)
        {
            bool result = UserAccountBusiness.GetUser(userID, out UserAccountData user);
            if (result == false)
            {
                message = string.Empty;
                return false;
            }

            string applicationGUID = user.Profile.ApplicationGUID;
            return new LoanService(requestID).Submit(applicationGUID, out message);
        }

        public static bool Upload(string requestID, int userID, ApplicationDocumentData document, out string message)
        {
            message = string.Empty;
            LoanApplicationData response = new LoanApplicationData();
            bool result = UserAccountBusiness.GetUser(userID, out UserAccountData user);
            if (result == false)
            {
                return false;
            }

            string applicationGUID = user.Profile.ApplicationGUID;
            LoanGroupDocumentData loanDocument = new LoanGroupDocumentData(applicationGUID, document);
            result = new LoanService(requestID).Upload(loanDocument, out message, out response);

            //Mapping DocumentType
            MasterDocumentTypeData masterDocumentTypeData = GeneralBusiness.GetDocumentType(document.DocumentType);
            LoanGroupDocumentData loanGroupDocumentData = response.Documents.FirstOrDefault(x => FunctionBase.RemoveUnicode(x.Name).ToLower()
                                                                                              == FunctionBase.RemoveUnicode(masterDocumentTypeData.DocumentTypeName).ToLower());
            loanGroupDocumentData.ToApplicationDocumentData(document);

            return result;
        }

        public static bool CheckCreditHistory(
            string requestID,
            string applicationGUID,
            string fullName,
            string phoneNumber,
            string identityNumber,
            string oldIdentityNumber,
            out string responseCode,
            out string responseMessage)
        {
            return new LoanService(requestID).Validate(
                applicationGUID,
                fullName,
                phoneNumber,
                identityNumber,
                oldIdentityNumber,
                out responseCode,
                out responseMessage);
        }

        public static void StandardizeApplication(ApplicationData application)
        {
            // Fix wrong Code
            if (application.Personal.MaritalStatus == "Other")
            {
                application.Personal.MaritalStatus = "other";
            }

            // Removes Empty References
            List<ApplicationReferenceData> listEmptyReferences = application.References
                .Where(item => FunctionBase.IsNullOrWhiteSpace(item.PhoneNumber))
                .ToList();

            foreach (ApplicationReferenceData item in listEmptyReferences)
            {
                application.References.Remove(item);
            }
        }

        public static bool Validate(ApplicationData application, out string message)
        {
            message = string.Empty;

            if (application.IsLock ||
                string.IsNullOrWhiteSpace(application.ApplicationStatus) == false &&
                FunctionBase.IsInArray(
                    application.ApplicationStatus,
                    ApplicationStageEnum.Pending,
                    ApplicationStageEnum.SendBack) == false)
            {
                message = "Hồ sơ đang xử lý không thể cập nhật.";
                return false;
            }

            switch (application.CustomerStep)
            {
                case 1:
                    return ValidateStep01(application, out message);

                case 2:
                    return ValidateStep02(application, out message);

                case 3:
                    return ValidateStep03(application, out message);

                case 4:
                    return ValidateStep04(application, out message);

                case 5:
                    return ValidateStep05(application, out message);

                case 6:
                    return ValidateStep06(application, out message);

                default:
                    return true;
            }
        }

        public static bool ValidateStep01(ApplicationData application, out string message)
        {
            message = string.Empty;
            ApplicationPersonalData personal = application.Personal;
            if (personal == null ||
                application.Documents == null ||
                application.Documents.Count == 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(personal.FullName) ||
                personal.FullName.Split(' ').Length == 1)
            {
                message = "Họ và Tên không hợp lệ, phải có ít nhất hai từ trở lên.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(personal.IdentityNumber) ||
                FunctionBase.IsInArray(personal.IdentityNumber.Length, 9, 12) == false)
            {
                message = "CMND/CCCD không hợp lệ.";
                return false;
            }

            if (FunctionBase.IsInvalidPhoneNumber(personal.PhoneNumber))
            {
                message = "Số điện thoại không hợp lệ.";
                return false;
            }


            bool isHasAvatar = false;
            bool isHasIdentityCard = false;
            foreach (ApplicationDocumentData document in application.Documents)
            {
                if (document.DocumentType == DocumentTypeEnum.Avatar &&
                    document.DocumentContent != null &&
                    document.DocumentContent.Any(string.IsNullOrWhiteSpace) == false)
                {
                    isHasAvatar = true;
                    continue;
                }

                if (document.DocumentType == DocumentTypeEnum.IdentityCard &&
                    document.DocumentContent != null &&
                    document.DocumentContent.Any(string.IsNullOrWhiteSpace) == false)
                {
                    isHasIdentityCard = true;
                    //continue;
                }
            }

            if (isHasAvatar == false && application?.IsVerifySelfieStep6 == false)
            {
                message = "Vui lòng upload hình ảnh cá nhân.";
                return false;
            }

            if (isHasIdentityCard == false)
            {
                message = "Vui lòng upload hình ảnh CMND/CCCD";
                return false;
            }

            return true;
        }


        public static bool ValidateStep02(ApplicationData application, out string message)
        {
            if (ValidateStep01(application, out message) == false)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(application.ConsultantSale))
            {
                message = "Nhân viên tư vấn không tồn tại.";
                return false;
            }

            ApplicationPersonalData personal = application.Personal;
            if (personal.BirthDay <= 0)
            {
                message = "Ngày sinh không hợp lệ.";
                return false;
            }

            if (application.BusinessCustomerType != BusinessCustomerTypeEnum.FarmerCard && string.IsNullOrWhiteSpace(personal.Email))
            {
                message = "Email không hợp lệ";
                return false;
            }

            if (string.IsNullOrWhiteSpace(personal.IssuePlace))
            {
                message = "Nơi cấp không hợp lệ.";
                return false;
            }

            if (FunctionBase.GetDate(personal.IssueDate.ToString(), out DateTime issueDate) == false ||
                FunctionBase.CalculateAge(issueDate) > 15)
            {
                message = "Ngày cấp không hợp lệ. Không được quá 15 năm.";
                return false;
            }

            return true;
        }

        public static bool ValidateStep03(ApplicationData application, out string message)
        {
            if (ValidateStep02(application, out message) == false)
            {
                return false;
            }
            return true;
        }

        public static bool ValidateStep04(ApplicationData application, out string message)
        {
            if (ValidateStep03(application, out message) == false)
            {
                return false;
            }

            bool isHasWorkplaceDocument = false;
            bool isHasTelcoDocument = true; //true is not required
            bool isHasIncomeDocument = false;

            foreach (ApplicationDocumentData document in application.Documents)
            {
                if (IsHasDocument(document, DocumentTypeEnum.Workplace))
                {
                    isHasWorkplaceDocument = true;
                    continue;
                }

                if (IsHasDocument(document, DocumentTypeEnum.Telco))
                {
                    isHasTelcoDocument = true;
                    continue;
                }

                if (IsHasDocument(document, DocumentTypeEnum.Income))
                {
                    isHasIncomeDocument = true;
                    //continue;
                }
            }

            switch (application.CustomerCategory)
            {
                case CustomerCategoryEnum.Student:
                    if (isHasWorkplaceDocument == false)
                    {
                        message = "Bạn vui lòng upload Chứng từ Giấy xác nhận sinh viên.";
                        return false;
                    }

                    if (isHasIncomeDocument == false)
                    {
                        message = "Bạn vui lòng upload Chứng từ đang học tại trường.";
                        return false;
                    }
                    break;

                default:
                    if (isHasWorkplaceDocument == false)
                    {
                        message = "Bạn vui lòng upload Chứng từ công tác.";
                        return false;
                    }
                    break;
            }

            if (isHasTelcoDocument == false)
            {
                message = "Bạn vui lòng upload hình ảnh SMS 1414.";
                return false;
            }

            return true;
        }

        public static bool ValidateStep05(ApplicationData application, out string message)
        {
            if (ValidateStep04(application, out message) == false)
            {
                return false;
            }
            bool isHasSpouseReference = false;
            List<string> phones = new List<string>();
            foreach (ApplicationReferenceData reference in application.References)
            {
                MasterRelationshipData relationship =
                    GeneralBusiness.GetRelationship(reference.Relationship);

                if (relationship == null)
                {
                    message = "Vui lòng bổ sung thông tin mối quan hệ của người tham chiếu.";
                    return false;
                }

                if (FunctionBase.IsInvalidReferencePhone(reference.PhoneNumber))
                {
                    message = $"Số điện thoại người tham chiếu không hợp lệ. ({relationship.DisplayName})";
                    return false;
                }

                if (phones.Contains(reference.PhoneNumber))
                {
                    message = $"Số điện thoại người tham chiếu không được giống nhau. ({relationship.DisplayName})";
                    return false;
                }

                phones.Add(reference.PhoneNumber);


                if (relationship.RelationshipCode == "Spouse")
                {
                    isHasSpouseReference = true;
                }
            }

            if (application.Personal.MaritalStatus == "Married" &&
                isHasSpouseReference == false)
            {
                message = "Vui lòng cung cấp thông tin người tham chiếu 1 là Vợ/Chồng";
                return false;
            }

            return true;
        }

        public static bool ValidateStep06(ApplicationData application, out string message)
        {
            if (ValidateStep05(application, out message) == false)
            {
                return false;
            }

            if (application.Card.RequestLimit <= 0)
            {
                message = "Bạn vui lòng chọn hạn mức tín dụng.";
                return false;
            }

            bool isHasIncomeDocument = false;
            foreach (ApplicationDocumentData document in application.Documents)
            {
                if (IsHasDocument(document, DocumentTypeEnum.Income))
                {
                    isHasIncomeDocument = true;
                }
            }

            if (application.CustomerCategory != CustomerCategoryEnum.Staff &&
                application.Card.RequestLimit >= 25000000 &&
                isHasIncomeDocument == false)
            {
                message = "Bạn chỉ được chọn hạn mức từ 25 triệu trở lên khi đã cung cấp chứng từ thu nhập.";
                return false;
            }

            return true;
        }

        private static bool IsHasDocument(ApplicationDocumentData document, string documentType)
        {
            return document.DocumentType == documentType &&
                document.DocumentContent != null &&
                document.DocumentContent.Count > 0 &&
                document.DocumentContent.Any(string.IsNullOrWhiteSpace) == false;
        }

        public static bool CheckIsVerifyEmail(int accountID, string email)
        {
            bool getUserResult = UserAccountBusiness.GetUser(accountID, out UserAccountData user);
            if (getUserResult == false)
            {
                return false;
            }

            if (user.Profile.Email == email && user.Profile.IsVerifyEmail)
            {
                return true;
            }

            return false;
        }

        public static bool VerifyEmail(string requestID, string email, int accountID, out string message)
        {
            message = string.Empty;

            try
            {
                if (UserAccountBusiness.GetUser(accountID, out UserAccountData user) == false)
                {
                    message = string.Empty;
                    return false;
                }

                if (user.Profile.Email == email && user.Profile.IsVerifyEmail)
                {
                    message = "Email này đã được xác thực trước đó";
                    return false;
                }

                if (UserAccountBusiness.CheckIsEmailExist(email, user.Profile.PhoneNumber))
                {
                    message = "Email đã tồn tại trên hồ sơ khác";
                    return false;
                }

                if (LoanApplicationContext.CountVerifyTimes(accountID, EmailSendingLimit, EmailSendingLockTime, out string description) == false)
                {
                    message = description;
                    return false;
                }

                //generate email GUID
                string emailGUID = Guid.NewGuid().ToString();

                //Create Confirm URL
                string websiteURL = GenerateConfirmURL(email, accountID, emailGUID);

                VerifyEmailManagement existedItem = LoanApplicationContext.GetVerifyEmailMangement(accountID);
                if (existedItem != null)
                {
                    LoanApplicationContext.UpdateStatusExpired(existedItem);
                }
                LoanApplicationContext.AddOrUpdateVerifyEmailManagement(new VerifyEmailManagement(), accountID, true);

                DateTime currentTime = DateTime.Now;
                if (SendEmailAWS(email, websiteURL) == false)
                {
                    message = "Gửi email xác thực không thành công";
                    return false;
                }

                VerifyEmailManagement verifyEmailManagement = new VerifyEmailManagement();
                verifyEmailManagement.SenderEmail = AWSSenderEmail;
                verifyEmailManagement.ReceiverEmail = email;
                verifyEmailManagement.AccountID = accountID;
                verifyEmailManagement.CreatedAt = currentTime;
                verifyEmailManagement.IsExpired = false;
                verifyEmailManagement.EmailGUID = emailGUID;
                verifyEmailManagement.Source = SourceTypeEnum.CustomerMobile;

                if (!LoanApplicationContext.AddOrUpdateVerifyEmailManagement(verifyEmailManagement, accountID, false))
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

        private static string GenerateConfirmURL(string email, int accountID, string emailGUID)
        {
            string websiteURL = Website_URL_ValidateEmail;
            UriBuilder uriBuilder = new UriBuilder(websiteURL);
            NameValueCollection query = HttpUtility.ParseQueryString(uriBuilder.Query);
            query["Email"] = email;
            query["AccountID"] = accountID.ToString();
            query["EmailGUID"] = emailGUID;
            query["Source"] = SourceTypeEnum.CustomerMobile.ToString();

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
    }
}