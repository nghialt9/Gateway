using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ECOMOffFunction : MasterFunction
    {
        public override void Execute()
        {
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.IsOn = false;

            CustomerProfileData customerProfile = Request.Session as CustomerProfileData;
            if (customerProfile == null)
            {
                return;
            }
            eCOMData.Maker = customerProfile.FullName;

            if (CMSECOMBusiness.ECOMOnOffQuery(
                RequestID,
                eCOMData,
                out ResponseCode, 
                out Description))
            {
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}