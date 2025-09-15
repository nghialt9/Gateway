using Plugins.CreditVerificationGateway.Enums;
using ServiceGateway.Library.Global;

namespace Plugins.CreditVerificationGateway.Models.RequestModels
{
    public class CreditInformationData
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string IdentifyCard { get; set; }
        public string OldIdentifyCard { get; set; }
        public string MainFullAddress { get; set; }
        public string DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }

        public string Partner { get; set; }

        public bool IsValid(out string message)
        {
            if (!PartnerEnum.IsValid(Partner))
            {
                message = "Partner is not valid";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(FullName))
            {
                message = "FullName can not be empty";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(Gender))
            {
                message = "Gender can not be empty";
                return false;
            }

            if (Gender != "M" && Gender != "F")
            {
                message = "Gender must be M or F";
                return false;
            }

            if (FunctionBase.IsInvalidIdentityNumber(IdentifyCard))
            {
                message = "IdentifyCard is not valid";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(MainFullAddress))
            {
                message = "MainFullAddress can not be empty";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(DateOfBirth))
            {
                message = "DateOfBirth can not be empty";
                return false;
            }

            if (FunctionBase.IsInvalidPhoneNumber(PhoneNumber))
            {
                message = "PhoneNumber is not valid";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
