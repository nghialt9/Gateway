using System.Collections.Generic;
using System.Linq;

using Oracle.ManagedDataAccess.Client;

using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using static Plugins.CMSGateway.Models.ReplaceCardQueryData;

namespace Plugins.CMSGateway.Providers
{
    public class CardContext : DataContext
    {
        static CardContext()
        {
            System.Data.Entity.Database.SetInitializer<CardContext>(null);
        }

        private CardContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
        }

        private CardContext(string connectionName) : base(connectionName, DataProviderEnum.Oracle)
        {
        }

        private const string SqlQueryCard = @"
            select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_CARD_FNC(:BalanceAccount,:AccountNumber))
        ";

        private const string SqlQueryFasmo = @"
            select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_QUERY_FASMO_FNC(:BalanceAccount,:AccountNumber))
        ";

        public static CardData GetCardByAccountNumber(long accountNumber, bool isHasFasmo = false, bool isProd = false)
        {
            CardData card;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("BalanceAccount", accountNumber));
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));

            using (CardContext context = isProd ? new CardContext(ConnectionEnum.DatabaseODSProd) : new CardContext())
            {
                if (isHasFasmo)
                {
                    card = context.Database
                        .SqlQuery<CardData>(SqlQueryFasmo, parameters.ToArray())
                        .FirstOrDefault();
                }
                else
                {
                    card = context.Database
                        .SqlQuery<CardData>(SqlQueryCard, parameters.ToArray())
                        .FirstOrDefault();
                }
            }

            return card;
        }

        private const string SqlQueryBalance = "Select SYS_DWH_PRD.get_account_balance_fun(:AccountNumber) from dual";

        public static string QueryBalance(string accountNumber)
        {
            string result;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));

            using (CardContext context = new CardContext())
            {
                result = context.Database
                    .SqlQuery<string>(SqlQueryBalance, parameters.ToArray())
                    .FirstOrDefault();
            }

            return result;
        }


        private const string SqlUpdateCardStatusOnBackOffice = @"
            UPDATE
	            MAIN.ISS_CARD_INSTANCE 
            SET
	            STATUS = :CardStatus
            WHERE
	            STATE = 'CSTE0200'
            AND ID IN
            (
	            SELECT
		            MAX(ID) 
	            FROM
		            MAIN.ISS_CARD_INSTANCE 
	            WHERE
		            CARD_ID = :CardID
	            GROUP BY CARD_ID
            )
        ";

        private const string SqlUpdateCardStatusOnFrontEnd = @"
            UPDATE 
	            SVISTA.CREF_TAB 
            SET 
	            CD_CAPT = :CardStatus 
            WHERE 
	            CARD_ID = :CardID
            AND MEM_NO IN (
	            SELECT 
		            MAX(MEM_NO) 
	            FROM
		            SVISTA.CREF_TAB
	            WHERE 
		            CARD_ID = :CardIDQuery
	            GROUP BY CARD_ID
            )
        ";

        public static bool UpdateCardStatus(long cardID, string cardStatus)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardStatus", cardStatus));
            parameters.Add(new OracleParameter("CardID", cardID));

            bool result = UpdateCardStatusOnBackOffice(parameters);
            if (result)
            {
                int status = int.Parse(FunctionBase.ExtractRight(cardStatus, 4));
                parameters = new List<object>();
                parameters.Add(new OracleParameter("CardStatus", status));
                parameters.Add(new OracleParameter("CardID", cardID));
                parameters.Add(new OracleParameter("CardIDQuery", cardID));

                result = UpdateCardStatusOnFrontEnd(parameters);
            }

            return result;
        }

        private static bool UpdateCardStatusOnBackOffice(List<object> parameters)
        {
            using (CardContext context = new CardContext(ConnectionEnum.CMSBO))
            {
                int result = context.Database
                    .ExecuteSqlCommand(SqlUpdateCardStatusOnBackOffice, parameters.ToArray());
                return result > 0;
            }
        }

        private static bool UpdateCardStatusOnFrontEnd(List<object> parameters)
        {
            using (CardContext context = new CardContext(ConnectionEnum.CMSFE))
            {
                int result = context.Database
                    .ExecuteSqlCommand(SqlUpdateCardStatusOnFrontEnd, parameters.ToArray());
                return result > 0;
            }
        }

        private const string SqlGetPINCountInfo = @"
				select sys_dwh_prd.reset_pin_crd_func(:CardID) from dual";

        public static PINCountQueryData GetPINCountInfo(string cardID)
        {
            string resultQuery;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardID", cardID));

            using (CardContext provider = new CardContext())
            {
                resultQuery = provider.Database
                    .SqlQuery<string>(SqlGetPINCountInfo, parameters.ToArray())
                    .FirstOrDefault();
            }
            PINCountQueryData pinCountData = FunctionBase.Deserialize<PINCountQueryData>(resultQuery);
            if (pinCountData != null && pinCountData.MemNumber > 0)
            {
                return pinCountData;
            }
            LogController.LogInfo($"GetPINCountInfo of cardID {cardID} error: {resultQuery}");
            return null;
        }

        private const string SqlGetLockUnlockCardInfo = @"
			select sys_dwh_prd.get_fe_crd_status_func(:CardID) from dual";

        public static LockUnlockCardQueryData GetLockUnlockCardInfo(string cardID)
        {
            string resultQuery;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardID", cardID));

            using (CardContext provider = new CardContext())
            {
                resultQuery = provider.Database
                    .SqlQuery<string>(SqlGetLockUnlockCardInfo, parameters.ToArray())
                    .FirstOrDefault();
            }
            LockUnlockCardQueryData lockUnlockCardData = FunctionBase.Deserialize<LockUnlockCardQueryData>(resultQuery);
            if (lockUnlockCardData != null && lockUnlockCardData.MemNumber > 0)
            {
                return lockUnlockCardData;
            }
            LogController.LogInfo($"GetLockUnlockCardInfo of cardID {cardID} error: {resultQuery}");
            return null;
        }

        private const string SqlGetReplaceCardInfo = @"
              select sys_dwh_prd.get_crd_replace_fee_func(:CardID) from dual
		";

        public static ReplaceCardQueryData GetReplaceCardInfo(string cardID)
        {
            string resultQuery;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardID", cardID));

            using (CardContext provider = new CardContext())
            {
                resultQuery = provider.Database
                    .SqlQuery<string>(SqlGetReplaceCardInfo, parameters.ToArray())
                    .FirstOrDefault();
            }
            ReplaceCardQueryData replaceCardData = FunctionBase.Deserialize<ReplaceCardQueryData>(resultQuery);
            if (replaceCardData != null && replaceCardData.CardID > 0)
            {
                replaceCardData.Addresses = GetAddressesInfo(cardID);
                return replaceCardData;
            }
            LogController.LogInfo($"GetReplaceCardInfo of cardID {cardID} error: {resultQuery}");
            return null;
        }

        private const string SqlGetAddressesInfo = @"
			select * from table(SYS_DWH_PRD.EXT_CMSGATEWAY_GET_ADDRESS_INFO_FNC(:CardID))
		";
        public static List<AddressData> GetAddressesInfo(string cardID)
        {
            List<AddressData> addresses;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardID", cardID));

            using (CardContext provider = new CardContext())
            {
                addresses = provider.Database
                    .SqlQuery<AddressData>(SqlGetAddressesInfo, parameters.ToArray())
                    .ToList();
            }

            return addresses;
        }

        public static List<CardData> GetListCardByAccountNumber(long accountNumber)
        {
            List<CardData> cards;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("BalanceAccount", accountNumber));
            parameters.Add(new OracleParameter("AccountNumber", accountNumber));

            using (CardContext context = new CardContext())
            {
                cards = context.Database
                    .SqlQuery<CardData>(SqlQueryCard, parameters.ToArray())
                    .ToList();
            }

            return cards;
        }

        private const string SqlRenewCard = @"
			select sys_dwh_prd.EXT_TCT_OPES(:PhoneNumber) FROM dual
        ";
        /// <summary>
        /// Lấy thông tin renew card
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        public static RenewCardResponse GetRenewCardByPhoneNumber(string phoneNumber)
        {
            RenewCardResponse result = new RenewCardResponse();
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("PhoneNumber", phoneNumber));

            using (CardContext context = new CardContext())
            {
                string card = context.Database
                    .SqlQuery<string>(SqlRenewCard, parameters.ToArray())
                    .FirstOrDefault();
                if (!string.IsNullOrEmpty(card))
                {
                    RenewCardDataResponse renewCard = FunctionBase.Deserialize<RenewCardDataResponse>(card);
                    result.FullName = renewCard.FullName;
                    result.DateOfBirth = renewCard.DateOfBirth.ToString("dd/MM/yyyy");
                    result.IdentityNumber = renewCard.IdentityNumber;
                    result.PermanentAddress = renewCard.PermanentAddress;
                    result.CardId = renewCard.CardId;
                    result.CardStatus = renewCard.CardStatus;
                    result.ReissueReason = renewCard.ReissueReason;
                    result.MemNumber = renewCard.MemNumber;
                }
            }

            return result;
        }
    }
}