namespace Plugins.ApplicationGateway.Models
{
    public class CollectingRequestData
    {
        public string LoanApplicationID { get; set; }
        public PersonalInfo PersonalInfo { get; set; }
        public StudentInfo StudentInfo { get; set; }
        public StudyInfo StudyInfo { get; set; }
        public DocumentInfo DocumentInfo { get; set; }
    }

    public class PersonalInfo
    {
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string Gender { get; set; }
        public int BirthDay { get; set; }
        public string PhoneNumber { get; set; }
        public string CurrentAddress { get; set; }
        public string RegisteredAddress { get; set; }
        public string Email { get; set; }
        public string HealthInsuranceNumber { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string MotherFullName { get; set; }
        public string FatherFullName { get; set; }
        public string ReferencePhoneNumber { get; set; }
    }

    public class StudentInfo
    {
        public string UniversityName { get; set; }
        public string UniversityCode { get; set; }
        public string StudentCode { get; set; }

        /// <summary>
        /// Mã Lớp
        /// </summary>
        public string GradeCode { get; set; }

        /// <summary>
        /// Tình trạng học
        /// </summary>
        public string StatusStudy { get; set; }

        /// <summary>
        /// Niên Khóa
        /// </summary>
        public string TermYear { get; set; }

        /// <summary>
        /// Năm nhập học
        /// </summary>
        public int EntryYear { get; set; }

        /// <summary>
        /// Khóa học
        /// </summary>
        public string Course { get; set; }

        /// <summary>
        /// Khoa
        /// </summary>
        public string Faculty { get; set; }

        /// <summary>
        /// Nghành học
        /// </summary>
        public string Major { get; set; }

        /// <summary>
        /// Loại hình đào tạo
        /// </summary>
        public string TrainingType { get; set; }

        /// <summary>
        /// Thang điểm
        /// </summary>
        public int ScoreScale { get; set; } // default -1
    }

    public class StudyInfo
    {
        public decimal GPALastSemester { get; set; } // default -1
        public decimal AcademicRankLatestMonth { get; set; }  // default -1
        public decimal AccumulatedAverageMark { get; set; } // default -1
        public int NumberRegisteredCredits { get; set; }  // default -1
        /// <summary>
        /// Ngày vào Đoàn
        /// </summary>
        public int DateEntryGroup { get; set; }
        /// <summary>
        /// Ngày vào Đảng
        /// </summary>
        public int DateEntryParty { get; set; }
        public string UniversityWebsiteLink { get; set; }
    }

    public class DocumentInfo
    {
        public string DocumentStudentInfo { get; set; }
        public string DocumentScoreTable { get; set; }
        public string DocumentInfoTable { get; set; }
    }
}