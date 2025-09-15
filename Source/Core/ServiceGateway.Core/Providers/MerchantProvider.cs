using System.Collections.Generic;
using System.Data;
using ServiceGateway.Core.Models;
using ServiceGateway.Core.Tables;

namespace ServiceGateway.Core.Providers
{
    internal class MerchantProvider : DataProvider
    {
        public List<MerchantCredentialData> QueryListCredentials(string applicationGUID)
        {
            Connector.AddParameter(ApplicationTable.ApplicationGUID, SqlDbType.VarChar, applicationGUID);
            Connector.ExecuteProcedure<MerchantCredentialData, List<MerchantCredentialData>>
                ("dbo.Merchant_SP_QueryListCredentials", out List<MerchantCredentialData> result);
            return result;
        }

        public List<MerchantData> QueryListMerchants()
        {
            Connector.ExecuteProcedure<MerchantData, List<MerchantData>>
                ("dbo.Merchant_SP_QueryListMerchants", out List<MerchantData> result);
            return result;
        }

        public MerchantData QueryMerchant(string merchantID)
        {
            Connector.AddParameter("MerchantID", SqlDbType.Int, int.Parse(merchantID));
            Connector.ExecuteProcedure("dbo.Merchant_SP_QueryListMerchants", out MerchantData result);
            return result;
        }


        public List<MerchantRequestData> LoadCacheRequest(string beginDate)
        {
            int.TryParse(beginDate, out int date);
            Connector.AddParameter("Date", SqlDbType.Int, date);
            Connector.ExecuteProcedure<MerchantRequestData, List<MerchantRequestData>>(
                "dbo.Merchant_SP_LoadCacheRequest",
                out List<MerchantRequestData> result);
            return result;
        }
    }
}