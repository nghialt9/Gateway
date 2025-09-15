using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CMSGateway.Functions
{
    public class CMSRenewCardQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            string phoneNumber = GetFieldValue(PluginFieldEnum.PhoneNumber);
            RenewCardResponse card = CardBusiness.GetRenewCardByPhoneNumber(phoneNumber);

            if (card != null)
            {
                ResponseCode = ResponseEnum.Success;
                Content = card;
            }
            else
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}
