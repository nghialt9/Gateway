using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;

namespace Plugins.CMSGateway.Functions
{
    public class CMSECOMOnOffQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.IsOn = FunctionBase.ToBoolean(GetFieldValue(ECOMEnum.IsOn));
            eCOMData.Maker = GetFieldValue(ECOMEnum.Maker);

            if(ECOMBusiness.ECOMOnOffQuery(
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