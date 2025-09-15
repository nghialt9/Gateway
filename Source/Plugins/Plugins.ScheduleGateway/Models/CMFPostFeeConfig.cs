using System.ComponentModel.DataAnnotations;

namespace Plugins.ScheduleGateway.Models
{
    public class CMFPostFeeConfig
    {
        [Key]
        public int Id { get; set; }
        public string ProductCondition { get; set; }
        public string ProductIdList { get; set; }
        public string FeeCondition { get; set; }
        public string FeeAmount { get; set; }
        public double FeeValue { get; set; }
    }
}
