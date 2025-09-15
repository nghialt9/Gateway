using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Attributes;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMF0IntroduceUserFunction : MasterFunction
    {
        public override void Execute()
        {
            string fullName = GetFieldValue("FullName");
            string phoneNumber = GetFieldValue("PhoneNumber");
            string organization = GetFieldValue("Organization");
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;

            object data = new
            {
                FullName = fullName,
                PhoneNumber = phoneNumber,
                Organization = organization,
                MGMCode = customerProfile.PhoneNumber
            };

            bool result = MGM2Business.MemberIntroduce(
                RequestID,
                data,
                out object content,
                out ResponseCode,
                out Description);

            Content = content;

            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
