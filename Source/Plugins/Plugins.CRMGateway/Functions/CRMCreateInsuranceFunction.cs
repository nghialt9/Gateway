using Plugins.CRMGateway.Business;
using Plugins.CRMGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CRMGateway.Functions
{
    public class CRMCreateInsuranceFunction : MasterFunction
    {
        protected new InsuranceRequestData RequestContent;
        public override void Execute()
        {
            bool result;
            InsuranceData insurance;

            if (RequestContent == null)
            {
                return;
            }

            #region validation
            if (ValidateNull(RequestContent.Name, "Name"))
                return;

            if (ValidateNull(RequestContent.Gender, "Gender"))
                return;

            if (ValidateNull(RequestContent.Birthday, "Birthday"))
                return;
            else if (ValidateInvalidDate(RequestContent.Birthday, "Date"))
                return;

            if (ValidateNull(RequestContent.IdentityCardNumber, "Identity card number"))
                return;

            if (ValidateNull(RequestContent.Phone, "Phone"))
                return;

            if (ValidateNull(RequestContent.OTPType, "OTPType"))
                return;
            else if (RequestContent.OTPType == "email" && ValidateNull(RequestContent.Email, "Email"))
                return;

            if (ValidateNull(RequestContent.RegisteredAddressCity, "Registered address city"))
                return;

            if (ValidateNull(RequestContent.RegisteredAddressDistrict, "Registered address district"))
                return;

            if (ValidateNull(RequestContent.RegisteredAddressStreet, "Registered address street"))
                return;

            if (ValidateNull(RequestContent.ResidentialAddressCity, "Residential address city"))
                return;

            if (ValidateNull(RequestContent.ResidentialAddressDistrict, "Residential address district"))
                return;

            if (ValidateNull(RequestContent.ResidentialAddressStreet, "Residential address street"))
                return;

            if (ValidateNull(RequestContent.CLC, "CLC"))
                return;

            if (ValidateNull(RequestContent.IdentityCardIssuedAt, "Identity card issued at"))
                return;

            if (ValidateNull(RequestContent.IdentityCardIssuedDate, "Identity card issued date"))
                return;
            else if (ValidateInvalidDate(RequestContent.IdentityCardIssuedDate, "Date"))
                return;
            else if (ValidateInvalidDateTime(RequestContent.ConfirmDate, "Date"))
                return;

            // Helper method to validate null values
            bool ValidateNull(string value, string propertyName)
            {
                if (FunctionBase.IsNullOrWhiteSpace(value))
                {
                    Description = $"{propertyName} cannot be null";
                    return true;
                }
                return false;
            }

            // Helper method to validate invalid dates
            bool ValidateInvalidDate(string value, string propertyName)
            {
                if (FunctionBase.IsInvalidDate(value, "MM/dd/yyyy"))
                {
                    Description = $"{propertyName} is not valid";
                    return true;
                }
                return false;
            }

            // Helper method to validate invalid dates time
            bool ValidateInvalidDateTime(string value, string propertyName)
            {
                if (FunctionBase.IsInvalidDate(value, "yyyy/MM/dd HHmmss"))
                {
                    Description = $"{propertyName} is not valid";
                    return true;
                }
                return false;
            }

            #endregion

            result = CRMBusiness.InsertInsuranceRequestData(
                   Request.RequestID,
                   RequestContent,
                   out insurance,
                   out Description);

            if (result)
            {
                Content = insurance;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}
