namespace Plugins.CreditVerificationGateway.Models.DataModels
{
    public class ODSContextResponse<T>
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
