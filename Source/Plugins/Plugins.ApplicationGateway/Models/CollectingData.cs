using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableCollecting)]
    public class CollectingData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CollectingID { get; set; }
        public string LoanApplicationID { get; set; }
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

        public string UniversityName { get; set; }
        public string UniversityCode { get; set; }
        public string StudentCode { get; set; }
        public string GradeCode { get; set; }
        public string StatusStudy { get; set; }
        public int EntryYear { get; set; }
        public string TermYear { get; set; }
        public string Course { get; set; }
        public string Faculty { get; set; }
        public string Major { get; set; }
        public string TrainingType { get; set; }
        public int ScoreScale { get; set; }

        public decimal GPALastSemester { get; set; }
        public decimal AcademicRankLatestMonth { get; set; }
        public decimal AccumulatedAverageMark { get; set; }
        public int NumberRegisteredCredits { get; set; }
        public int DateEntryGroup { get; set; }
        public int DateEntryParty { get; set; }
        public string UniversityWebsiteLink { get; set; }

        public string DocumentStudentInfo { get; set; }
        public string DocumentScoreTable { get; set; }
        public string DocumentInfoTable { get; set; }

        public long DateTimeCreate { get; set; }
    }
}