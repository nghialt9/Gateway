using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Functions
{
    public class LoanApplicationCreateFunction : MasterFunction
    {
        protected new ApplicationRequestData RequestContent;

        public override void Execute()
        {
            if (RequestContent == null)
            {
                return;
            }

            if (FunctionBase.IsInvalidPhoneNumber(RequestContent.PersonalInfo.PhoneNumber))
            {
                Description = DescriptionEnum.PhoneValidate;
                return;
            }

            if (FunctionBase.IsInvalidIdentityNumber(RequestContent.PersonalInfo.IdentityNumber))
            {
                Description = "CMND/CCCD không đúng định dạng";
                return;
            }

            RequestContent.RequestID = RequestID;
            bool result = ApplicationBusiness.CreateLoanApplication(
                RequestContent,
                out Description);

            if (result && FunctionBase.IsAllNullOrWhiteSpace(Description))
            {
                Dictionary<string, string> content = new Dictionary<string, string>();
                content.Add(nameof(ApplicationData.ApplicationGUID), RequestContent.LoanApplicationId.ToString("D"));
                content.Add(nameof(ApplicationData.ApplicationNumber), RequestContent.ApplicationNumber);

                Content = content;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}