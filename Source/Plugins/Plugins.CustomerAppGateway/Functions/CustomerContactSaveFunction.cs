using System.Collections.Generic;
using System.Threading;
using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class CustomerContactSaveFunction : MasterFunction
    {
        protected new List<ContactReq> RequestContent;

        public override void Execute()
        {
            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }

            if (RequestContent == null ||
                RequestContent.Count == 0)
            {
                return;
            }
            Thread t = new Thread(() =>
            {
                bool result = UserAccountBusiness.SaveContacts(
                customerProfile.UserID,
                customerProfile.PhoneNumber,
                RequestContent);
            });
            t.Start();
            ResponseCode = ResponseEnum.Success;
        }
    }
}