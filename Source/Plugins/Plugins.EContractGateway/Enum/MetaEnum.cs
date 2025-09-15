namespace Plugins.EContractGateway.Enum
{
    public class MetaEnum
    {
        // Meta fields
        public const string ApplicationNumber = "VC_SOHIEU";
        public const string DateTimeCreate = "VC_NGAYNOPHOSO";

        public const string FullName = "VC_HOTEN";
        public const string Email = "VC_EMAIL";
        public const string BirthDay = "VC_NGAYTHANGNAM";
        public const string PhoneNumber = "VC_SDTDD";
        public const string EmbossingName = "VC_TEN_ITT";
        public const string IdentityNumber = "VC_CMND-CCCD";
        public const string OldIdentityNumber = "VC_CMND-CCCD_CU";
        public const string IssueDate = "VC_NGAYCAP";
        public const string IssuePlace = "VC_NOICAP";
        public const string Gender = "VC_GIOITINH";
        public const string HomeFullAddress = "VC_DCSS_HIENTAI";
        public const string AlternativeFullAddress = "VC_DC_HOKHAU";
        public const string TotalInResident = "VC_TG_CUTRU";
        public const string NumberOfDependents = "VC_SONGUOI_PTTC";
        public const string HouseType = "VC_LOAINHAO";
        public const string Education = "VC_TRINHDOHOCVAN";
        public const string MartialStatus = "VC_TT_HONNHAN";
        public const string RequestLimit = "VC_HMTDT_DENGHI";
        public const string PaymentDay = "VC_NTT_DUNOTHE";
        public const string RequestReason = "VC_PV_TIEUDUNG";
        public const string BranchName = "VC_DONVITIEPNHAN";
        public const string SaleEmail = "VC_EMAIL_NVTV";
        public const string CreditLimit = "VC_DYC_HANMUCTINDUNG";
        public const string InterestRate = "VC_LAISUAT_TTDPD";
        public const string DeliveryAddress = "VC_DCNT";
        public const string CountryName = "VC_QUOCTICH";
        public const string CreditLimitText = "VC_HMCV_BANG_CHU";
        public const string Day = "VC_NGAY";
        public const string Month = "VC_THANG";
        public const string Year = "VC_NAM";

        // Student
        public const string CollegeName = "VC_TENTRUONG";
        public const string StudentID = "VC_MASOSINHVIEN";
        public const string TimeStudyAtSchool = "VC_THOIGIAN_THTT";
        public const string CollegeFullAddress = "VC_DC_TRUONG";
        public const string SubventionDate = "VC_NGAYNHAN_PCL";
        public const string SubventionValue = "VC_TIEN_PCHT";
        public const string OtherStudentIncome = "VC_THUNHAPKHAC";
        public const string SubventionMethod = "VC_HINHTHUCNHAN_PCL";

        public const string ContactFatherName = "VC_LH_CHA";
        public const string ContactFatherPhone = "VC_SDT_CHA";
        public const string ContactMotherName = "VC_LH_ME";
        public const string ContactMotherPhone = "VC_SDT_ME";
        public const string ContactOtherName = "VC_LH_BAN";
        public const string ContactOtherPhone = "VC_SDT_BAN";

        // Self Employed
        public const string BusinessPremisesName = "VC_TEN_CSKD";
        public const string BusinessPremisesPhone = "VC_SDT_CSKD";
        public const string BusinessPremisesProduct = "VC_SANPHAM_KDC";
        public const string BusinessCertificate = "VC_GIAYCHUNGNHAN";
        public const string LabourContractType = "VC_TTSH_DIADIEM";
        public const string SelfEmployedIncome = "VC_THUNHAPHANGTHANG";
        public const string BusinessPremisesRealAddress = "VC_DIADIEM_KDTT";
        public const string SelfEmployedExperience = "VC_SONAM_KNKD";
        public const string SelfEmployedCurrentExperience = "VC_THOIGIAN_KDTDDHT";

        // Company
        public const string CompanyName = "VC_TEN_DVCT";
        public const string CompanyPhone = "VC_SDT_NCT";
        public const string CompanyFullAddress = "VC_DIACHI_CT";
        public const string CompanyDepartment = "VC_BOPHAN_CT";
        public const string SalaryDay = "VC_NGAYNHANLUONG";
        public const string NetEmployeeIncome = "VC_TN_HANGTHANG";
        public const string OtherEmployeeIncome = "VC_THUNHAPKHAC_DVCT";
        public const string TotalCurrentExperience = "VC_THOIGIANCONGTAC_DVHT";
        public const string TotalExperience = "VC_TSN_LAMVIEC";
        public const string SalaryPaymentMethod = "VC_LH_THUNHAP";
        public const string SalaryPaymentType = "VC_HT_NHANLUONG";
        public const string SalaryPaymentMethodType = "VC_LHTN-HTNL";
        public const string EmploymentLevel = "VC_CHUCVU";
        public const string ContractType = "VC_LH_HOPDONG";
        public const string CompanyType = "VC_LHCT-HTGV";

        // Insurance
        public const string InsuranceCompany = "VC_CTY_BAO_HIEM";

        // Reference
        public const string ReferenceName1 = "VC_LH_T1";
        public const string ReferenceName2 = "VC_LH_T2";
        public const string ReferenceName3 = "VC_LH_T3";

        public const string ReferencePhone1 = "VC_SDT_LH_T1";
        public const string ReferencePhone2 = "VC_SDT_LH_T2";
        public const string ReferencePhone3 = "VC_SDT_LH_T3";

        public const string ReferenceRelationship1 = "VC_MQH_T1";
        public const string ReferenceRelationship2 = "VC_MQH_T2";
        public const string ReferenceRelationship3 = "VC_MQH_T3";

        // Non Insurance
        public const string BusinessPremisesProductOrCompanyDepartment = "VC_MATHANG_KDC_BOPHAN_CT";
        public const string EmbossedInfo = "VC_TT_THE_NHANH";

        #region Disbursement

        /// <summary> Phương thức cho vay </summary>
        public const string PtChoVay = "VC_PT_GIAI_NGAN";

        /// <summary> Thời hạn duy trì hạn mức </summary>
        public const string ThDuyTriHanMuc = "VC_TH_DUY_TRI_HAN_MUC";

        /// <summary> Mục đích sử dụng vốn </summary>
        public const string MucDichSdVon = "VC_MUC_DICH_SD_VON";

        /// <summary> Nguồn trả nợ </summary>
        public const string NguonTraNo = "VC_NGUON_TRA_NO";

        /// <summary> Địa chỉ thường trú </summary>
        public const string PermanentAddress = "TMP_DCTT";

        /// <summary> Kỳ hạn </summary>
        public const string Term = "VC_GN_KY_HAN";

        /// <summary> Số tài khoản </summary>
        public const string BankAccountNumber = "VC_GN_STK_NGAN_HANG";

        /// <summary>
        /// Số tiền giải ngân
        /// </summary>
        public const string DisbursementAmount = "VC_GN_SO_TIEN";

        public const string BankName = "VC_GN_NGAN_HANG";

        public const string NameOfAccountHolder = "VC_GN_CHU_TAI_KHOAN";

        /// <summary>
        /// Mục đích giải ngân
        /// </summary>
        public const string DisbursementPurpose = "VC_GN_MUC_DICH";

        /// <summary>
        /// Hạn mức cho vay
        /// </summary>
        public const string AvaiableLimitAmount = "VC_GN_HAN_MUC_CHO_VAY";

        /// <summary>
        /// Số tiền giải ngân
        /// </summary>
        public const string RequestCreditAmount = "VC_GN_SO_TIEN";

        #endregion
    }
}