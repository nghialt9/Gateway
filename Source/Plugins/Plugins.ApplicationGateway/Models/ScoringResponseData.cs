namespace Plugins.ApplicationGateway.Models
{
    public class ScoringResponseData
    {
        public string ApplicationNumber { get; set; }
        public double Score { get; set; }
        public string ScoreCategory { get; set; }
        public string Results { get; set; }
        public string SchemeCode { get; set; }
        public double ScoreCreditLimit { get; set; }
        public long StatusCode { get; set; }
        public string StatusDescription { get; set; }
    }
}
