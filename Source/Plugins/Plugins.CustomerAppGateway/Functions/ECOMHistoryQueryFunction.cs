using Plugins.CustomerAppGateway.Business;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using System.Collections.Generic;
using System.Linq;

namespace Plugins.CustomerAppGateway.Functions
{
    public class ECOMHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.FromDate = GetFieldValue(ECOMEnum.FromDate);
            eCOMData.ToDate = GetFieldValue(ECOMEnum.ToDate);

            if (CMSECOMBusiness.ECOMHistoryQuery(
                RequestID,
                eCOMData,
                out List<RestrictionsHistoryGroupData> restrictionsHistoryGroupData, 
                out ResponseCode, 
                out Description))
            {
                Content = restrictionsHistoryGroupData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}