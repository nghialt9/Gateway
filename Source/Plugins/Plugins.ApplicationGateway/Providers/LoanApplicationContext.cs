using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceStack;

namespace Plugins.ApplicationGateway.Providers
{
    public class LoanApplicationContext : DataContext
    {
        private LoanApplicationContext() : base(ConnectionEnum.VCAS)
        {
        }

        public DbSet<LoanApplicationData> Applications { get; set; }
        public DbSet<CreditGatewayData> CreditGatewayDatas { get; set; }
        public DbSet<StudentBatchData> StudentBatchDatas { get; set; }
        public DbSet<UserAccountData> UserAccounts { get; set; }
        public DbSet<UserProfileData> UserProfiles { get; set; }
        public DbSet<LoanApplicationDocumentData> LoanApplicationDocumentDatas { get; set; }
        public DbSet<LoanApplicationGroupDocumentData> LoanApplicationGroupDocumentDatas { get; set; }
        public DbSet<LoanApplicationDocumentPathData> LoanApplicationDocumentPathDatas { get; set; }
        public DbSet<LoanApplicationReferenceData> ReferenceDatas { get; set; }
        public DbSet<VerifyEmailManagement> VerifyEmailManagement { get; set; }
        public DbSet<ApplicationDocumentBackup> ApplicationDocumentBackups { get; set; }

        public static bool InsertBackupDockument(List<ApplicationDocumentBackup> applicationDocumentBackups)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    context.ApplicationDocumentBackups.AddRange(applicationDocumentBackups);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LogController.LogError("InsertBackupDockument error:" + ex);
            }

            return true;
        }

        public static bool InsertApplication(LoanApplicationData application)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                context.Applications.Add(application);
                context.SaveChanges();
            }

            return true;
        }

        public static CreditGatewayData GetInfoFromCreditGateway(string phoneNumber, string identityCardNumber)
        {
            try
            {
                using (LoanApplicationContext provider = new LoanApplicationContext())
                {
                    return provider.CreditGatewayDatas
                        .Where(x => x.PhoneNumber == phoneNumber && x.IdentityCardNumber == identityCardNumber)
                        .OrderByDescending(x => x.CreatedAt)
                        .FirstOrDefault();
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Get Info From Credit Gateway error:" + exception);
                return null;
            }
        }

        public static bool UpdatePCBResult(int studentBatchID, int approveStatus, PCBResponseData pcbDataResponse)
        {
            try
            {
                using (LoanApplicationContext provider = new LoanApplicationContext())
                {
                    StudentBatchData studentItem = provider.StudentBatchDatas.Find(studentBatchID);
                    if (studentItem != null)
                    {
                        studentItem.IsPCBResult = approveStatus;
                        studentItem.PCBWorstStatus3 = pcbDataResponse.WorstStatus3;
                        studentItem.PCBWorstStatus6 = pcbDataResponse.WorstStatus6;
                        studentItem.PCBWorstStatus12 = pcbDataResponse.WorstStatus12;
                        studentItem.PCBWorstStatus24 = pcbDataResponse.WorstStatus24;
                        studentItem.ModifiedAt = DateTime.Now;
                        studentItem.Message = pcbDataResponse.ErrorDescription ?? string.Empty;
                        provider.SaveChanges();
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Update PCB Result error:" + exception);
                return false;
            }
        }

        private static readonly string ScriptInsertCreditGateway = @"
                INSERT INTO [dbo].[CreditGateway]
		        (
                    [ID],
			        [AccountQuery],
			        [PhoneNumber],
			        [IdentityCardNumber],
			        [IsUseOCR],
			        [CurrentAddress],
			        [IdentityCardFrontImage],
			        [IdentityCardBackImage],
			        [CustomerImage],
			        [OCRIdentityCardNumber],
			        [PCBWorstStatus],
			        [PCBWorstStatus3],
			        [PCBWorstStatus6],
			        [PCBWorstStatus12],
			        [PCBWorstStatus24],
			        [PCBResult],
			        [PCBDateTimeCreateFirst],
			        [CreatedAt],
			        [Channel]
		        )
		        SELECT
                    [ID] = @ID,
			        [AccountQuery] = @AccountQuery,
			        [PhoneNumber] = @PhoneNumber,
			        [IdentityCardNumber] = @IdentityCardNumber,
			        [IsUseOCR] = @IsUseOCR,
			        [CurrentAddress] = @CurrentAddress,
                    [IdentityCardFrontImage] = '',
			        [IdentityCardBackImage] = '',
			        [CustomerImage] = '',
			        [OCRIdentityCardNumber] = '',
			        [PCBWorstStatus] = @PCBWorstStatus,
			        [PCBWorstStatus3] = @PCBWorstStatus3,
			        [PCBWorstStatus6] = @PCBWorstStatus6,
			        [PCBWorstStatus12] = @PCBWorstStatus12,
			        [PCBWorstStatus24] = @PCBWorstStatus24,
			        [PCBResult] = @PCBResult,
			        [PCBDateTimeCreateFirst] = GETDATE(),
			        [CreatedAt] = GETDATE(),
			        [Channel]  = @Channel";

        private static readonly string ScriptCheckEmailExisted = @"
                    select COUNT(*) from LoanApplication With(NoLock)
                    where 1 = 1 
                    and PersonalInfo_Email = @Email
                    and PersonalInfo_PhoneNumber != @Phone
                    and PersonalInfo_IsVerifyEmail = 1";
        public static bool InsertPCBResultToCreditGateway(StudentBatchData item, PCBResponseData data)
        {
            try
            {
                List<object> parameters = new List<object>();
                parameters.Add(new SqlParameter("ID", Guid.NewGuid()));
                parameters.Add(new SqlParameter("AccountQuery", item.PhoneNumber));
                parameters.Add(new SqlParameter("PhoneNumber", item.PhoneNumber));
                parameters.Add(new SqlParameter("IdentityCardNumber", item.IdentifyCard));
                parameters.Add(new SqlParameter("IsUseOCR", false));
                parameters.Add(new SqlParameter("CurrentAddress", item.MainFullAddress));
                parameters.Add(new SqlParameter("PCBWorstStatus", data.WorstStatus ?? string.Empty));
                parameters.Add(new SqlParameter("PCBWorstStatus3", data.WorstStatus3 ?? string.Empty));
                parameters.Add(new SqlParameter("PCBWorstStatus6", data.WorstStatus6 ?? string.Empty));
                parameters.Add(new SqlParameter("PCBWorstStatus12", data.WorstStatus12 ?? string.Empty));
                parameters.Add(new SqlParameter("PCBWorstStatus24", data.WorstStatus24 ?? string.Empty));
                parameters.Add(new SqlParameter("PCBResult", data?.ApproveStatus != null && data?.ApproveStatus == PCBStatusEnum.Approved));
                parameters.Add(new SqlParameter("Channel", "ONLINE"));

                using (LoanApplicationContext provider = new LoanApplicationContext())
                {
                    try
                    {
                        provider.Database.ExecuteSqlCommand(ScriptInsertCreditGateway, parameters.ToArray());
                    }
                    catch (Exception exception)
                    {
                        LogController.LogError("Execute Insert To Credit Gateway error:" + exception);
                        return false;
                    }

                    return true;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Insert PCB Result To Credit Gateway error:" + exception);
                return false;
            }
        }

        public static bool GetStudentBatchesByImportId(int importID, out List<StudentBatchData> response)
        {
            try
            {
                using (LoanApplicationContext provider = new LoanApplicationContext())
                {
                    List<StudentBatchData> studentItem = provider.StudentBatchDatas.Where(x => x.ImportId == importID && x.Message != string.Empty).ToList();

                    if (studentItem.Count > 0)
                    {
                        studentItem.ForEach(s => s.IsDeleted = true);
                        provider.SaveChanges();
                    }

                    response = provider.StudentBatchDatas.Where(x => x.ImportId == importID && x.Message == string.Empty).ToList();
                }

                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError("Search error:" + exception);
                response = null;
                return false;
            }
        }

        public static bool IsLoanApplicationExistByID(string guidId)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    return context.Applications.Any(a => a.Id.ToString() == guidId);
                }
            }
            catch (Exception exception)
            {
                LogController.LogError("Call IsLoanApplicationExistByID error:" + exception);
                return false;
            }
        }

        public static List<LoanApplicationData> GetListApplicationPre(int record)
        {
            DateTime now = DateTime.Now.AddHours(-1);
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                // Query list applications in vCAS
                List<LoanApplicationData> listApplications = context.Applications
                    .Where(item => item.CustomerStep == 1
                        && item.ModifiedAt < now
                        && item.Status == VCASStateEnum.Pending
                        && string.IsNullOrEmpty(item.CurrentAddress) == false
                        && item.AssignStatus != ScheduleEnum.Confirmed)
                    .Take(record)
                    .OrderByDescending(p => p.ModifiedAt)
                    .ToList();
                return listApplications;
            }
        }

        public static bool UpdateAutoAssign(Guid applID, string assignStatus, string assignSale, DateTime assignDate)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationData application = context.Applications
                    .FirstOrDefault(item => item.Id == applID);
                if (application != null)
                {
                    application.AssignStatus = assignStatus;
                    application.AssignSale = assignSale;
                    application.DateTimeAssign = assignDate;
                }
                context.SaveChanges();
            }
            return true;
        }

        public static LoanApplicationData GetLoanApplicationByPhoneNumber(string phoneNumber)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationData application = context.Applications.AsNoTracking()
                    .Include(item => item.References).AsNoTracking()
                    .Include("GroupDocuments.Documents.DocumentPaths").AsNoTracking()
                    .FirstOrDefault(item => item.PhoneNumber == phoneNumber && item.Status == VCASStateEnum.Approved);
                return application;
            }
        }

        public static UserAccountData GetAccountByUserName(string userName)
        {
            UserAccountData userAccount;
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                userAccount = context.UserAccounts
                    .Include(item => item.Profile)
                    .FirstOrDefault(item => item.UserName == userName
                        && item.Profile.SellerType == 1
                        && item.Profile.Type == 3);
            }
            return userAccount;
        }

        public static string GetLoanApplicationNumber(string phoneNumber)
        {
            string result = string.Empty;
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationData application = context.Applications
                     .FirstOrDefault(item => item.PhoneNumber == phoneNumber
                     && string.IsNullOrEmpty(item.SubmittedApplicationNumber) == false);
                if (application != null)
                {
                    result = application.SubmittedApplicationNumber;
                }
            }
            return result;
        }

        private static readonly List<int> Stages = new List<int>
        {
            VCASStateEnum.Deleted,
            VCASStateEnum.Cancel
        };

        public static bool IsDuplicate(
            LoanApplicationData loanApplication,
            out string message)
        {
            message = string.Empty;

            List<LoanApplicationData> applications;
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                applications = context.Applications
                    .Where(
                        app =>
                            (
                                app.IdentityCardNumber == loanApplication.IdentityCardNumber ||
                                app.PhoneNumber == loanApplication.PhoneNumber
                            ) &&
                            app.Id != loanApplication.Id &&
                            Stages.Contains(app.Status) == false)
                    .OrderByDescending(app => app.ModifiedAt)
                    .ThenByDescending(app => app.CreatedAt)
                    .ToList();
            }

            //Empty info in VCAS
            if (applications.Count == 0)
            {
                bool isCASDuplicate = IsCASDuplicate(loanApplication, out message, out DateTime? outTime);

                if (isCASDuplicate)
                {
                    string remainMessage = string.Empty;
                    TimeSpan remainTime;

                    if (outTime.HasValue &&
                        outTime.Value != DateTime.MinValue)
                    {
                        remainTime = TimeSpan.FromTicks(outTime.Value.Subtract(DateTime.Now).Ticks);
                        remainMessage = $" Có thể tạo mới sau {Math.Floor(remainTime.TotalDays)} ngày {remainTime.Hours} giờ {remainTime.Minutes + 1} phút";
                    }

                    message = $"{message}{remainMessage}.";
                    return true;
                }
            }

            foreach (LoanApplicationData application in applications)
            {
                if (IsDuplicateExpire(application, out string additionMessage) == false)
                {
                    message = application.IdentityCardNumber == loanApplication.IdentityCardNumber ?
                        "CMND / CCCD đã được sử dụng" :
                        "Số điện thoại đã được sử dụng";
                    message += $". {additionMessage}";

                    return true;
                }
            }

            // All application found are expired
            return false;
        }

        public static bool IsDuplicateExpire(LoanApplicationData application, out string message)
        {
            double totalDays;
            TimeSpan remainTime;
            DateTime progressDate;
            message = string.Empty;

            string appInfo = string.IsNullOrWhiteSpace(application.SubmittedApplicationNumber) == false
                ? application.SubmittedApplicationNumber
                : application.FullName;

            switch (application.Status)
            {
                // Status 0
                // Compare (CreatedAt + configExpireDay) with Now
                case VCASStateEnum.Pending:
                    totalDays = DuplicateConfigEnum.DayExpirePending;
                    progressDate = application.CreatedAt.GetValueOrDefault().AddDays(totalDays);
                    break;

                // Status 1
                // Compare (LastSubmittedTime + configExpireDay) with Now
                case VCASStateEnum.Inprogress:
                    totalDays = DuplicateConfigEnum.DayExpireInProgress;
                    progressDate = application.LastSubmittedTime.GetValueOrDefault().AddDays(totalDays);
                    break;

                // Status 4
                // Compare (Modify + expireConfigDay) with Now
                case VCASStateEnum.SendBack:
                    totalDays = DuplicateConfigEnum.DayExpireSendBack;
                    progressDate = application.LastUpdateStageTime.GetValueOrDefault().AddDays(totalDays);
                    break;

                // Status 5
                // Compare (Last Stage Updated + expireConfigDay) with Now
                case VCASStateEnum.Rejected:
                    if (application.LastUpdateStageTime == null ||
                        string.IsNullOrWhiteSpace(application.DecisionCode) ||
                        application.DecisionCode.StartsWith("R"))
                    {
                        totalDays = 0;
                        progressDate = DateTime.Now;
                        break;
                    }

                    totalDays = DuplicateConfigEnum.DayExpireReject;
                    progressDate = application.LastUpdateStageTime.GetValueOrDefault().AddDays(totalDays);
                    break;

                case VCASStateEnum.Approved:
                    if (IsCASDuplicate(application, out _, out DateTime? outTime) == false)
                    {
                        return true;
                    }

                    if (outTime.HasValue)
                    {
                        totalDays = 1; //for false below condition
                        progressDate = outTime.Value;
                        break;
                    }

                    totalDays = 0;
                    progressDate = DateTime.Now;
                    break;

                // Other => Duplicated
                default:
                    //Old rule
                    //Not in upper case => default duplicated
                    totalDays = 0;
                    progressDate = DateTime.Now;
                    break;
            }

            if (totalDays <= 0)
            {
                message = $"Trùng với hồ sơ [{appInfo}] - trạng thái [{application.Status}].";
                return false;
            }

            // Estimate time
            remainTime = progressDate - DateTime.Now;
            bool isExpire = remainTime.TotalDays < 0;

            message = isExpire
                ? ""
                : $"Trùng với hồ sơ [{appInfo}] - trạng thái [{application.Status}] - có thể tạo mới sau {Math.Floor(remainTime.TotalDays):00} ngày {remainTime.Hours:00} giờ {(remainTime.Minutes + 1):00} phút.";

            return isExpire;
        }

        public static bool IsCASDuplicate(LoanApplicationData application, out string message, out DateTime? accoutCloseDate)
        {
            message = string.Empty;

            bool isCASDuplicate = IsDuplicate(
                application.SubmittedApplicationNumber,
                application.IdentityCardNumber,
                application.PhoneNumber,
                out string casReason,
                out string casMessage,
                out accoutCloseDate);

            //Duplicate in CAS
            if (isCASDuplicate)
            {
                message = $"{casReason} {casMessage}";
                return true;
            }

            //Other case
            //Include case APPROVED (CAS) + card CANCEL (CMS)
            return false;
        }

        public static bool IsDuplicate(
            string applicationNumber,
            string identityNumber,
            string phoneNumber,
            out string reason,
            out string message,
            out DateTime? accountCloseDate)
        {
            reason = string.Empty;
            message = string.Empty;
            accountCloseDate = null;

            // CAS (ODS)
            List<ApplicationDuplicateData> applications =
                ODSContext.GetDuplicateData(identityNumber, phoneNumber);

            if (applications.Count == 0)
            {
                return false;
            }

            foreach (ApplicationDuplicateData application in applications)
            {
                double totalDays;
                switch (application.StageName)
                {
                    case F1StageEnum.Approve:
                    case F1StageEnum.Complete:

                        if (application.AccountStatus == AccountStatusEnum.Active ||
                            application.AccountStatus == AccountStatusEnum.DeActive ||
                            application.AccountStatus == AccountStatusEnum.CreditOnly)
                        {
                            reason = "Khách hàng đã có thẻ trên hệ thống";
                            message = "Bạn không thỏa điều kiện vay";
                            return true;
                        }

                        if (application.AccountStatus == AccountStatusEnum.WriteOff)
                        {
                            reason = "Khách hàng không trả nợ và đã bị khóa thẻ";
                            message = "Bạn không thỏa điều kiện vay";
                            return true;
                        }

                        totalDays = DuplicateConfigEnum.DayExpireCardCancel;
                        if (application.AccountStatus == AccountStatusEnum.Close &&
                            application.AccountCloseDate.HasValue &&
                            (DateTime.Now - application.AccountCloseDate.Value).TotalDays <= totalDays)
                        {
                            reason = "Khách hàng đã hủy thẻ trước đây, và số tháng hủy thẻ chưa thỏa điều kiện";
                            message = "Bạn không thỏa điều kiện vay";
                            accountCloseDate = application.AccountCloseDate.Value.AddDays(totalDays);
                            return true;
                        }

                        break;

                    case F1StageEnum.Reject:
                        if (application.SubStageName == F1StageEnum.SubReject)
                        {
                            if (application.DecisionCode.StartsWith("D") == false)
                            {
                                // Code R or Other (not define)
                                reason = "Khách hàng nằm trong danh sách blacklist";
                                message = "Bạn không thỏa điều kiện vay";
                                return true;
                            }

                            totalDays = DuplicateConfigEnum.DayExpireReject;
                            if ((DateTime.Now - application.StageDateTime).TotalDays <= totalDays)
                            {
                                reason = "Khách hàng bị từ chối trước đây, và số tháng bị từ chối chưa thỏa điều kiện";
                                message = "Bạn không thỏa điều kiện vay";
                                accountCloseDate = application.StageDateTime.AddDays(totalDays);
                                return true;
                            }
                        }

                        break;

                    case F1StageEnum.SendBack:
                        if (applicationNumber == application.ApplicationNumber)
                        {
                            continue;
                        }

                        totalDays = DuplicateConfigEnum.DayExpireSendBack;
                        if ((DateTime.Now - application.StageDateTime).TotalDays <= totalDays)
                        {
                            reason = "Hồ sơ đang ở bước sendback";
                            message = "Bạn vui lòng bỗ sung lại hồ sơ";
                            accountCloseDate = application.StageDateTime.AddDays(totalDays);
                            return true;
                        }
                        break;

                    default:

                        if (application.StageName != F1StageEnum.Cancel)
                        {
                            reason = "Hồ sơ đang ở bước thẩm định";
                            message = "Bạn đã nộp hồ sơ trước đây, vui lòng đợi kết quản phản hồi từ VietCredit";
                            return true;
                        }
                        break;
                }
            }

            return false;
        }

        public static bool UpdateApplication(LoanApplicationData application)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationData source = context.Applications
                    .Include(item => item.References)
                    .Include(item => item.GroupDocuments)
                    .FirstOrDefault(item => item.Id == application.Id);

                if (source == null)
                {
                    return false;
                }

                bool isRequireUpdate = false;

                // UPDATE REFERENCES
                if (application.References.Count > 0)
                {
                    if (source.References == null)
                    {
                        source.References = new List<LoanApplicationReferenceData>();
                    }
                    else
                    {
                        context.ReferenceDatas.RemoveRange(source.References);
                        source.References.Clear();
                    }

                    isRequireUpdate = true;
                    source.References.AddRange(application.References);
                }

                // UPDATE DOCUMENTS
                if (application.GroupDocuments.Count > 0)
                {
                    if (source.GroupDocuments == null)
                    {
                        source.GroupDocuments = new List<LoanApplicationGroupDocumentData>();
                    }
                    else
                    {
                        List<LoanApplicationDocumentData> applicationDocumentDatas = source.GroupDocuments.SelectMany(x => x.Documents).ToList();
                        List<LoanApplicationDocumentPathData> loanApplicationDocumentPaths = applicationDocumentDatas.SelectMany(x => x.DocumentPaths).ToList();

                        context.LoanApplicationDocumentPathDatas.RemoveRange(loanApplicationDocumentPaths);
                        context.LoanApplicationDocumentDatas.RemoveRange(applicationDocumentDatas);
                        context.LoanApplicationGroupDocumentDatas.RemoveRange(source.GroupDocuments);

                        source.GroupDocuments.Clear();
                    }

                    isRequireUpdate = true;
                    source.GroupDocuments.AddRange(application.GroupDocuments);
                }

                // Save References & Documents
                if (isRequireUpdate)
                {
                    context.SaveChanges();
                }


                source.SubmittedApplicationNumber = application.SubmittedApplicationNumber;
                source.CustomerNumber = application.CustomerNumber;

                //PersonalInfo
                source.FullName = application.FullName;
                source.Gender = application.Gender;
                source.BirthdayDay = application.BirthdayDay;
                source.BirthdayMonth = application.BirthdayMonth;
                source.BirthdayYear = application.BirthdayYear;
                source.PhoneNumber = application.PhoneNumber;
                source.IdentityCardNumber = application.IdentityCardNumber;
                source.OldIdentityCardNumber = application.OldIdentityCardNumber;
                source.IdentityCardIssuedDateDay = application.IdentityCardIssuedDateDay;
                source.IdentityCardIssuedDateMonth = application.IdentityCardIssuedDateMonth;
                source.IdentityCardIssuedDateYear = application.IdentityCardIssuedDateYear;
                source.IdentityCardIssuedAt = application.IdentityCardIssuedAt;
                source.Email = application.Email;
                source.Education = application.Education;
                source.NumberOfDependents = application.NumberOfDependents;
                source.MaritalStatus = application.MaritalStatus;
                source.ResidentHouseType = application.ResidentHouseType;
                source.ResidentTimeYear = application.ResidentTimeYear;
                source.ResidentTimeMonth = application.ResidentTimeMonth;
                source.CoupleIncome = application.CoupleIncome;

                //address
                source.RegisteredAddressStreet = application.RegisteredAddressStreet;
                source.RegisteredAddressWard = application.RegisteredAddressWard;
                source.RegisteredAddressDistrict = application.RegisteredAddressDistrict;
                source.RegisteredAddressCity = application.RegisteredAddressCity;

                source.ResidentialAddressStreet = application.ResidentialAddressStreet;
                source.ResidentialAddressWard = application.ResidentialAddressWard;
                source.ResidentialAddressDistrict = application.ResidentialAddressDistrict;
                source.ResidentialAddressCity = application.ResidentialAddressCity;

                source.JobInfoWorkingAddressStreet = application.JobInfoWorkingAddressStreet;
                source.JobInfoWorkingAddressWard = application.JobInfoWorkingAddressWard;
                source.JobInfoWorkingAddressDistrict = application.JobInfoWorkingAddressDistrict;
                source.JobInfoWorkingAddressCity = application.JobInfoWorkingAddressCity;

                //job info
                source.JobInfoCompanyName = application.JobInfoCompanyName;
                source.JobInfoCompanyType = application.JobInfoCompanyType;
                source.JobInfoCompanyPhoneNumber = application.JobInfoCompanyPhoneNumber;
                source.JobInfoEmploymentLevel = application.JobInfoEmploymentLevel;
                source.JobInfoLabourContractType = application.JobInfoLabourContractType;
                source.JobInfoAverageNetSalary = application.JobInfoAverageNetSalary;
                source.JobInfoLengthOfWorkingTimeYear = application.JobInfoLengthOfWorkingTimeYear;
                source.JobInfoLengthOfWorkingTimeMonth = application.JobInfoLengthOfWorkingTimeMonth;
                source.JobInfoNumberOfExperienceYear = application.JobInfoNumberOfExperienceYear;
                source.JobInfoNumberOfExperienceMonth = application.JobInfoNumberOfExperienceMonth;
                source.SchoolTaxCode = application.SchoolTaxCode;
                source.JobInfoIncomeType = application.JobInfoIncomeType;
                source.JobInfoSalaryType = application.JobInfoSalaryType;
                source.JobInfoSalaryDay = application.JobInfoSalaryDay;
                source.JobInfoDepartment = application.JobInfoDepartment;
                source.JobInfoIndustry = application.JobInfoIndustry;
                source.JobInfoBonus = application.JobInfoBonus;

                //Card info
                source.CardType = application.CardType;
                source.CardDeliveryAddressType = application.CardDeliveryAddressType;
                source.RequestCreditLimit = application.RequestCreditLimit;
                source.DeliveryToCustomerAddress = application.DeliveryToCustomerAddress;
                source.PaymentDueDate = application.PaymentDueDate;

                source.Comment = application.Comment;
                source.ModifiedAt = application.ModifiedAt;
                source.IsRPALink = application.IsRPALink;
                source.IsDocumentAuto = application.IsDocumentAuto;
                source.DeviceID = application.DeviceID;
                source.CreatedBy = 1;

                source.Term = application.Term;

                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateApplication(
            Guid id,
            string appl,
            string cusNum,
            string error,
            string decisionCode = "",
            int status = 0,
            int source = -1,
            bool isNFC = false)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                LoanApplicationData applicationData = context.Applications
                    .FirstOrDefault(item => item.Id == id);

                if (applicationData == null) { return false; }

                if (FunctionBase.IsAllNullOrWhiteSpace(appl) == false)
                {
                    applicationData.SubmittedApplicationNumber = appl;
                    applicationData.Status = VCASStateEnum.Inprogress;
                }

                if (FunctionBase.IsAllNullOrWhiteSpace(cusNum) == false)
                { applicationData.CustomerNumber = cusNum; }

                if (FunctionBase.IsAllNullOrWhiteSpace(error) == false)
                { applicationData.ErrorMessage = error; }

                if (FunctionBase.IsAllNullOrWhiteSpace(decisionCode) == false)
                {
                    applicationData.DecisionCode = decisionCode;
                    applicationData.Note = error;
                }

                if (status > 0) { applicationData.Status = status; }

                if (source != -1)
                {
                    applicationData.Source = source;
                }

                if (isNFC)
                {
                    applicationData.IsNFCSuccess = true;
                }

                applicationData.LastSubmittedTime = DateTime.Now;

                context.SaveChanges();
                return true;
            }
        }

        public static LoanApplicationData GetLoanApplication(Guid id, bool isInclude = false)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    LoanApplicationData application;
                    if (isInclude)
                    {
                        application = context.Applications
                            .Include(item => item.GroupDocuments)
                            .Include(item => item.References)
                            .FirstOrDefault(item => item.Id == id);
                    }
                    else
                    {
                        application  = context.Applications
                            .FirstOrDefault(item => item.Id == id);
                    }
                        
                    return application;
                }
            }
            catch (Exception e)
            {
                LogController.LogError(e);
                return null;
            }
            
        }

        public static LoanApplicationData GetLoanApplicationByAppl(string appl, bool isShortInfor = false)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                if(isShortInfor)
                {
                    LoanApplicationData shortApplication = context.Applications
                        .Include(item => item.References)
                        .FirstOrDefault(item => item.SubmittedApplicationNumber == appl);
                    return shortApplication;
                }

                LoanApplicationData application = context.Applications
                     .Include(item => item.References)
                     .Include("GroupDocuments.Documents.DocumentPaths")
                     .FirstOrDefault(item => item.SubmittedApplicationNumber == appl);
                return application;
            }
        }

        public static bool CountVerifyTimes(string loanApplicationID, int limit, int lockTime, out string description)
        {
            description = string.Empty;

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                int countSendEmail = context.VerifyEmailManagement.Count(f => f.LoanApplicationID == loanApplicationID);

                if (countSendEmail % limit == 0 && countSendEmail != 0)
                {
                    VerifyEmailManagement lastTimeSendItem = context.VerifyEmailManagement.OrderByDescending(f => f.CreatedAt).FirstOrDefault(f => f.LoanApplicationID == loanApplicationID);

                    if (lastTimeSendItem == null || lastTimeSendItem.CreatedAt.AddMinutes(lockTime) < DateTime.Now)
                    {
                        return true;
                    }

                    description = $"Vượt quá số lần xác thực, Vui lòng thử lại sau {lockTime} phút";
                    return false;
                }
            }

            return true;
        }

        public static bool AddOrUpdateVerifyEmailManagement(VerifyEmailManagement verifyEmailManagement, string loanApplicationID, bool isUpdate)
        {
            try
            {
                using (LoanApplicationContext context = new LoanApplicationContext())
                {
                    if (isUpdate)
                    {
                        verifyEmailManagement = context.VerifyEmailManagement.Where(f => f.LoanApplicationID == loanApplicationID).OrderByDescending(t => t.CreatedAt).FirstOrDefault();

                        if (verifyEmailManagement != null)
                        {
                            verifyEmailManagement.IsExpired = true;
                        }
                    }
                    else
                    {
                        context.VerifyEmailManagement.Add(verifyEmailManagement);
                    }
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        public static bool CheckIsEmailExist(string email, string phone)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new SqlParameter("Email", email));
            parameters.Add(new SqlParameter("Phone", phone));

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                int count = context.Database
                    .SqlQuery<int>(ScriptCheckEmailExisted, parameters.ToArray())
                    .FirstOrDefault();
                return count > 0;
            }
        }

        public static VerifyEmailManagement GetVerifyEmailManagement(int accountId)
        {
            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                VerifyEmailManagement res = context.VerifyEmailManagement.AsNoTracking()
                    .Where(m => m.AccountID == accountId)
                    .OrderByDescending(m => m.ID)
                    .FirstOrDefault();
                return res;
            }
        }

        public static bool CheckEmailToCreateLoanApplication(string pEmail)
        {
            string sql = $@"
                select
		                1
	            from
		            LoanApplication (nolock) LA
	            where 
		            PersonalInfo_Email = @pEmail
		            and Status not in ({VCASStateEnum.Rejected}, {VCASStateEnum.Cancel}, {VCASStateEnum.Deleted})
            ";
            SqlParameter[] sqlParamaters = new SqlParameter[]
            {
                    new SqlParameter("@pEmail", pEmail)
            };

            using (LoanApplicationContext context = new LoanApplicationContext())
            {
                var entities = context.Database.SqlQuery<int>(sql, sqlParamaters);
                bool isExistInLoanApplicationWithCondition = entities != null && entities.Any();

                return !isExistInLoanApplicationWithCondition;
            }
        }
    }
}