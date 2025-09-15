using System.Collections.Generic;

using Plugins.ApplicationGateway.Business;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CustomerValidateFunction : MasterFunction
    {
        public override void Execute()
        {
            string identityNumber = GetFieldValue("IdentityNumber");
            string phoneNumber = GetFieldValue("PhoneNumber");

            phoneNumber = FunctionBase.FormatPhoneNumber(phoneNumber);
            if (FunctionBase.IsInvalidIdentityNumber(identityNumber) ||
                FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                return;
            }

            bool result = ApplicationBusiness.IsDuplicate(
                string.Empty, 
                identityNumber, 
                phoneNumber, 
                out string description,
                out string message);


            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("IsDuplicate", result);
            dictionary.Add("Message", message);

            ResponseCode = ResponseEnum.Success;
            Content = dictionary;
            Description = description;
        }
    }
}