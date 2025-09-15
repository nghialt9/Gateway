using Plugins.CMSGateway.Business;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Model.Enum;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using System.Collections.Generic;

namespace Plugins.CMSGateway.Functions
{
    public class CMSECOMHistoryQueryFunction : MasterFunction
    {
        public override void Execute()
        {
            ECOMData eCOMData = new ECOMData();
            eCOMData.CardID = GetFieldValue(ECOMEnum.CardID);
            eCOMData.MemNumber = FunctionBase.ConvertToInteger(GetFieldValue(ECOMEnum.MemNumber));
            eCOMData.FromDate = GetFieldValue(ECOMEnum.FromDate);
            eCOMData.ToDate = GetFieldValue(ECOMEnum.ToDate);

            if (int.TryParse(eCOMData.FromDate, out int fromDateResult) == false ||
                int.TryParse(eCOMData.ToDate, out int toDateResult) == false ||
                toDateResult < fromDateResult )
            {
                return;
            }
            else
            {
                eCOMData.FromDate = fromDateResult.ToString();
                eCOMData.ToDate = toDateResult.ToString();
            }

            if (ECOMBusiness.ECOMHistoryQuery(
                RequestID,
                eCOMData,
                out List<RestrictionsHistoryData> restrictionsHistoryData,
                out ResponseCode,
                out Description))
            {
                Content = restrictionsHistoryData;
                ResponseCode = ResponseEnum.Success;
            }
        }
    }
}