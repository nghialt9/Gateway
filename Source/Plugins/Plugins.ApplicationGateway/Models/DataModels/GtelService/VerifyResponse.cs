namespace Plugins.ApplicationGateway.Models.DataModels.GtelService
{
    public class VerifyResponse
    {
        public string transaction_code { get; set; }
        public bool is_valid_id_card { get; set; }
        public VerifyResponseResponds responds { get; set; }
        public string signature { get; set; }
    }

    public class VerifyResponseResponds
    {
        public int exitcode { get; set; }
        public bool result { get; set; }
        public string message { get; set; }
        public string responseId { get; set; }
    }
}
