using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class MGMLeadSaveFunction : MasterFunction
    {
        protected new MGMRequestData RequestContent;

        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null || 
                RequestContent?.Leads == null ||
                RequestContent.Leads.Count == 0)
            {
                return;
            }

            foreach (MGMLeadRequestData lead in RequestContent.Leads)
            {
                if (FunctionBase.IsInvalidPhoneNumber(lead.PhoneNumber))
                {
                    Description = $"Số điện thoại {lead.PhoneNumber} không hợp lệ.";
                    return;
                }

                if (MGMBusiness.IsExist(lead.PhoneNumber))
                {
                    Description = $"Số điện thoại {lead.PhoneNumber} đã tồn tại.";
                    return;
                }
            }

            MGMBusiness.UpdateProfile(customerProfile, RequestContent.MGM);
            bool result = MGMBusiness.SaveLeads(customerProfile, RequestContent.Leads);
            if (result)
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}