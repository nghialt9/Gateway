using ServiceGateway.Library.Global;

namespace Plugins.CreditVerificationGateway.Models.RequestModels
{
    public interface ICustomerBasicInforValidatorData
    {
        bool IsValid(string identifyCard, string oldIdentifyCard, string phoneNumber, out string message);
        string GetValidValue(string identifyCard, string oldIdentifyCard, string phoneNumber);
    }

    public class CustomerBasicInforValidator : ICustomerBasicInforValidatorData
    {
        public bool IsValid(string identifyCard, string oldIdentifyCard, string phoneNumber, out string message)
        {
            if (FunctionBase.IsAllNullOrWhiteSpace(identifyCard, oldIdentifyCard, phoneNumber))
            {
                message = "At least one of IdentifyCard, OldidentifyCard, or PhoneNumber must be provided.";
                return false;
            }

            if (!FunctionBase.IsNullOrWhiteSpace(identifyCard) && FunctionBase.IsInvalidIdentityNumber(identifyCard))
            {
                message = "IdentifyCard is not valid.";
                return false;
            }

            if (!FunctionBase.IsNullOrWhiteSpace(oldIdentifyCard) && FunctionBase.IsInvalidIdentityNumber(oldIdentifyCard))
            {
                message = "OldIdentifyCard is not valid.";
                return false;
            }

            if (!FunctionBase.IsNullOrWhiteSpace(phoneNumber) && FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                message = "PhoneNumber is not valid.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        public string GetValidValue(string identifyCard, string oldIdentifyCard, string phoneNumber)
        {
            if (!FunctionBase.IsInvalidIdentityNumber(identifyCard))
            {
                return identifyCard;
            }

            if (!FunctionBase.IsInvalidIdentityNumber(oldIdentifyCard))
            {
                return oldIdentifyCard;
            }

            if (!FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                return phoneNumber;
            }

            return string.Empty;
        }
    }
}
