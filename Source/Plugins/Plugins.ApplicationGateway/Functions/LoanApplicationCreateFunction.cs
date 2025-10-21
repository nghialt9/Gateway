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
                Description = DescriptionEnum.IdentityNumberValidate;
                return;
            }

            if (Guid.TryParse(RequestContent.ApplicationGUID, out Guid id) == false || id == Guid.Empty)
            {
                Description = DescriptionEnum.ApplicationGUIDvalidate;
                return;
            }

            RequestContent.LoanApplicationId = id;
            RequestContent.RequestID = RequestID;

            bool result = true;
            LoanApplicationData applicationData = ApplicationBusiness.GetLoanApplication(RequestContent.LoanApplicationId);

            if (applicationData != null)
            {
                RequestContent.IsExistDatabase = true;

                if (FunctionBase.IsNullOrWhiteSpace(applicationData.SubmittedApplicationNumber) == false)
                {
                    RequestContent.ApplicationNumber = applicationData.SubmittedApplicationNumber;
                    goto End;
                }
            }

            result = ApplicationBusiness.CreateLoanApplication(RequestContent, out ResponseCode, out Description);

            End:
            if (result && FunctionBase.IsAllNullOrWhiteSpace(Description))
            {
                Dictionary<string, string> content = new Dictionary<string, string>();
                content.Add(nameof(ApplicationData.ApplicationGUID), RequestContent.ApplicationGUID);
                content.Add(nameof(ApplicationData.ApplicationNumber), RequestContent.ApplicationNumber);

                Content = content;
                ResponseCode = ResponseEnum.Success;
                Description = string.Empty;
            }
        }
    }
}