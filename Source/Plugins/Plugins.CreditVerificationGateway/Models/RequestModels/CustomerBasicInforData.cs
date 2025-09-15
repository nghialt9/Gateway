namespace Plugins.CreditVerificationGateway.Models.RequestModels
{
    public class CustomerBasicInforData
    {
        private readonly ICustomerBasicInforValidatorData _validator;
        public CustomerBasicInforData()
        {
            _validator = new CustomerBasicInforValidator();
        }

        public string IdentifyCard { get; set; }
        public string OldIdentifyCard { get; set; }
        public string PhoneNumber { get; set; }

        public bool IsValid(out string message)
        {
            return _validator.IsValid(IdentifyCard, OldIdentifyCard, PhoneNumber, out message);
        }

        public string GetValidValue()
        {
            return _validator.GetValidValue(IdentifyCard, OldIdentifyCard, PhoneNumber);
        }
    }
}
