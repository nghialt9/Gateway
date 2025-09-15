using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Plugins.ApplicationGateway.Tables;

namespace Plugins.ApplicationGateway.Models
{
    [Table(ApplicationTable.TableStudentBatches)]
    public class StudentBatchData
    {
        [Key]
        public int StudentBatchId { get; set; }
        public int ImportId { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string IdentifyCard { get; set; }
        public string MainFullAddress { get; set; }
        public string DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsDeleted { get; set; }
        public int IsPCBResult { get; set; }
        public string PCBWorstStatus3 { get; set; }
        public string PCBWorstStatus6 { get; set; }
        public string PCBWorstStatus12 { get; set; }
        public string PCBWorstStatus24 { get; set; }
        public string Message { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
