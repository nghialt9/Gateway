namespace Plugins.CustomerAppGateway.Enum
{
    public static class PluginFieldEnum
    {
        public static string UserID = "UserID";
        public static string UserName = "UserName";
        public static string Password = "Password";
        public static string CIFNumber = "CIFNumber";
        public static string IdentityNumber = "IdentityNumber";
        public static string AccountNumber = "AccountNumber";
        public static string PhoneNumber = "PhoneNumber";
        public static string Avatar = "Avatar";
        public static string ImageAvatar = "ImageAvatar";
        public static string Documents = "Documents";
        public const string LoanType = "LoanType";

        public const string FullName = "FullName";
        public const string IsHasCard = "IsHasCard";

        /// <summary>The card last 4 numbers</summary>
        public static string CardLastNumber = "CardLastNumber";
        public static string ActionCode = "ActionCode";
        public static string TokenCode = "TokenCode";
        public static string OTPNumber = "OTPNumber";
        public const string OTPTimeOut = "OTPTimeOut";

        public static string PasswordOld = "PasswordOld";
        public static string PINOld = "PINOld";
        public static string PINNew = "PINNew";
        public static string DateFrom = "DateFrom";
        public static string DateTo = "DateTo";

        public static string BranchName = "BranchName";
        public static string BranchType = "BranchType";
        public static string Street = "Street";
        public static string City = "City";
        public static string District = "District";
        public static string PageIndex = "PageIndex";
        public static string PageCount = "PageCount";
        public static string YearMonth = "YearMonth";
        public static string Keyword = "Keyword";

        public static string NotificationID = "NotificationID";
        public static string NotificationType = "NotificationType";

        public static string DeviceID = "DeviceID";
        public static string DeviceOSVersion = "DeviceOSVersion";
        public static string DeviceModel = "DeviceModel";
        public static string IsEnable = "IsEnable";
        public static string SecurityType = "SecurityType";

        public static string TokenFirebase = "TokenFirebase";

        public static string Code = "Code";
        public static string Color = "Color";

        public const string AppVersionName = "AppVersionName";
        public const string AppVersionCode = "AppVersionCode";
        public const string DevicePlatform = "DevicePlatform";

        public const string TicketID = "TicketID";
        public const string Title = "Title";
        public const string Content = "Content";
        public const string ShortDescription = "ShortDescription";
        public const string IsMockLocation = "IsMockLocation";
        public const string IsJailBroken = "IsJailBroken";

        public const string CardID = "CardID";
        public const string CallingID = "CallingID";
        public const string Rating = "Rating";
        public const string Note = "Note";
        public const string ID = "ID";
        public const string MemNumber = "MemNumber";
        public const string IsLock = "IsLock";
        public const string CardStatus = "CardStatus";
        public const string Reason = "Reason";
        public const string TicketType = "TicketType";
        public const string Subject = "Subject";
        public const string FieldDetail = "FieldDetail";
        public const string CardStatusChange = "CardStatusChange";
        public const string Description = "Description";
        public const string IsNewPIN = "IsNewPIN";
        public const string DeliveryAddress = "DeliveryAddress";
        public const string PlasticType = "PlasticType";
        public const string IsLivenessCheck = "IsLivenessCheck";
        public const string LivenessCheckRequestID = "LivenessCheckRequestID";
        public const string LivenessCheckType = "LivenessCheckType";
        public const string Name = "Name";
        public const string Email = "Email";
        public const string Sex = "Sex";
        public const string PermanentAddress = "PermanentAddress";
        public const string ResidentialAddress = "ResidentialAddress";
        public const string OfficeAddress = "OfficeAddress";
        public const string IDCard = "IDCard";
        public const string IDCardPlace = "IDCardPlace";
        public const string DOB = "DOB";
        public const string IDCardCreatedDate = "IDCardCreatedDate";
        public const string Latitude = "Latitude";
        public const string Longitude = "Longitude";
        public const string CurrentAddress = "CurrentAddress";
        public const string QuickNote = "QuickNote";
        public const string IsCustomerRating = "IsCustomerRating";
        public const string CardReasonLiquidation = "CardReasonLiquidation";
        public const string ExternalCode = "ExternalCode";

        // For Adjust integrate
        public static string Platform = "Platform";
        public static string DeviceADID = "DeviceADID";
        public static string DeviceADIDBackup = "DeviceADIDBackup";
        public static string AdjustADID = "AdjustADID";
        public const string TopLimit = "TopLimit";
        public const string IsRegisteredCard = "IsRegisteredCard";
        public static string IsSupportNFC = "IsSupportNFC";

        public const string TicketGUID = "TicketGUID";
        public const string ResponseStatus = "ResponseStatus";
        public const string Notes = "Notes";

        public const string EContractCode = "EContractCode";
        public const string DisbursementID = "DisbursementID";

        // For Card delivery
        public static string OrderCode = "OrderCode";
        public static string RatingValue = "RatingValue";
        public static string RatingNote = "RatingNote";

        public static string EmployeeID = "EmployeeID";

        public static string TelcoScoring = "TelcoScoring";

        // For Credo Lab 
        public static string LoanApplicationID = "LoanApplicationID";

        // SMS OTP ON-OFF
        public static string OTPSMSStatus = "OTPSMSStatus";
        public static string FromDate = "FromDate";
        public static string ToDate = "ToDate";

        public const string CustomerUpdateInfoCheckPhoneNumberContent = "CustomerUpdateInfoCheckPhoneNumberContent";

        public const string AcceptType = "AcceptType";
        public const string IsChecked = "IsChecked";
        public const string Channel = "Channel";

        // Request OTP Update Customer Info 
        public const string IsCheckEmail = "IsCheckEmail";
        public const string CardType = "CardType";
        public const string IsVerify = "IsVerify";

        // Get link upload s3 ExpireMinutes
        public const string ExpireMinutes = "ExpireMinutes";
        public const string TotalLink = "TotalLink";
        public const string FileExtension = "FileExtension";

        // CMS Promotion
        public const string StartDate = "StartDate";
        public const string EndDate = "EndDate";
        public const string ModId = "ModId";

        public static string ReloadCacheDatas = "ReloadCacheDatas";

        // Get Bank account (bản việt)
        public static string AccountNo = "AccountNo";
        public static string BankCode = "BankCode";
        public static string IsHasFasmo = "IsHasFasmo";

        //Query History Ticket
        public static string TicketHistoryType = "TicketHistoryType";

        public static string CustAddress = "CustAddress";
        public static string CustDob = "CustDob";
        public static string CustID = "CustID";
        public static string CustName = "CustName";
        public static string CustPhone = "CustPhone";
        public static string AgreementNo = "AgreementNo";
    }
}