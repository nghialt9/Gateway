using Oracle.ManagedDataAccess.Client;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Enum;
using ServiceGateway.Core.Providers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Providers
{
    public class CardContext : DataContext
    {
        private CardContext() : base(ConnectionEnum.DataWarehouse, DataProviderEnum.Oracle)
        {
            this.Database.CommandTimeout = 60;
        }

        private static readonly string ScriptCasDataQuery = @"
                select 
                        application_number as ApplicationNumber,
                        customer_number as CustomerNumber,
                        id_number as IdNumber,
                        id_issue_date as IdIssueDate,
                        cst_id_issue_place as CstIdIssuePlace,
                        surname,
                        first_name as FirstName,
                        birthday,
                        gender,
                        address_type_svap as AddressTypeSvap,
                        delivery_address_mobile_no as DeliveryAddressMobileNo,
                        email,
                        card_delivery_address_region as CardDeliveryAddressRegion,
                        card_delivery_address_city as CardDeliveryAddressCity,
                        card_delivery_address_street as CardDeliveryAddressStreet,
                        card_delivery_address_postal_code as CardDeliveryAddressPostalCode,
                        card_delivery_address_region_code as CardDeliveryAddressRegionCode,
                        cycle_start_date as CycleStartDate,
                        shift_length as ShiftLength,
                        payment_date AS PaymentDate,
                        payment_parameter_value as PaymentParameterValue,
                        mobile_no_cnttprmc as MobileNoCnttprmc,
                        mobile_no_cnttntfc as MobileNoCnttntfc,
                        region_adtplgla as RegionAdtplgla,
                        city_adtplgla as CityAdtplgla,
                        street_adtplgla as StreetAdtplgla,
                        postal_code_adtplgla as PostalCodeAdtplgla,
                        region_code_adtplgla as RegionCodeAdtplgla,
                        region_adtphome as RegionAdtphome,
                        city_adtphome as CityAdtphome,
                        street_adtphome as StreetAdtphome,
                        postal_code_adtphome as PostalCodeAdtphome,
                        region_code_adtphome as RegionCodeAdtphome,
                        region_adtpbsna as RegionAdtpbsna,
                        city_adtpbsna as CityAdtpbsna,
                        street_adtpbsna as StreetAdtpbsna,
                        postal_code_adtpbsna as PostalCodeAdtpbsna,
                        region_Code_adtpbsna AS RegionCodeAdtpbsna 
                        from table(SYS_DWH_PRD.EXT_CMSGATEWAY_GET_CAS_APPL_OB_INFO_FNC(:ApplicationNumber))";

        public static CasData QueryCasData(string applicationNumber)
        {
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (CardContext context = new CardContext())
            {
                return context.Database
                    .SqlQuery<CasData>(ScriptCasDataQuery, parameters.ToArray())
                    .FirstOrDefault();
            }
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

        private const string SqlGetCardType = @"
			SELECT
                CardInstances.SEQ_NUMBER MemNumber,
                CardInstances.BLANK_TYPE_ID CardBlankType
            FROM 
                REPLICATE_USER.BO_ISS_CARD_INSTANCE CardInstances
            WHERE CardInstances.CARD_ID = :CardID
            ORDER BY CardInstances.BLANK_TYPE_ID, CardInstances.SEQ_NUMBER DESC
		";

        public static CardData GetCardType(string cardID)
        {
            CardData cardData;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("CardID", cardID));

            using (CardContext provider = new CardContext())
            {
                cardData = provider.Database
                    .SqlQuery<CardData>(SqlGetCardType, parameters.ToArray()).FirstOrDefault();
            }

            return cardData;
        }

        private const string SqldopApplicationSyncData = @"
			SELECT
                IDE.IDENTIFICATION_NUMBER IdentityNumber,
                PN.PHONE_NUMBER PhoneNumber,
                PI.FULL_NAME FullName,
                TO_CHAR(PI.DATE_OF_BIRTH, 'yyyyMMddHH24miss') AS Birthday,
                TO_CHAR(LA.CREATION_TIME_STAMP, 'yyyyMMddHH24miss') AS CreateDate,
                TO_CHAR(LA.LAST_UPDATED_TIME_STAMP, 'yyyyMMddHH24miss') AS LastUpdateDate,
                AC.STATUS AccountStatus,
                AC.ACCOUNT_NUMBER AccountNumber,
                LA.APPLICATION_NUMBER ApplicationNumber
            FROM REPLICATE_USER_V5_5.f1_LOAN_APPLICATION LA
            JOIN REPLICATE_USER_V5_5.F1_PARTY P
                ON LA.ID = P.LOAN_APPLICATION_FK
            JOIN REPLICATE_USER_V5_5.F1_CUSTOMER C
                ON P.CUSTOMER = C.ID
            JOIN REPLICATE_USER_V5_5.F1_PERSON_INFO PI
                ON PI.ID = C.PERSON_INFO
            JOIN REPLICATE_USER_V5_5.F1_IDENTIFICATION_DETAIL IDE
                ON IDE.CUSTOMER_FK = C.ID
            JOIN REPLICATE_USER_V5_5.F1_ADDRESS AD
                ON C.CONTACT_INFO = AD.CONTACT_INFO_FK
                AND AD.ADDRESS_TYPE = 2590
            JOIN REPLICATE_USER_V5_5.F1_PHONE_NUMBER PN
                ON PN.ADDRESS_FK = AD.ID
            LEFT JOIN REPLICATE_USER.BO_APP_APPLICATION APPS
                ON LA.APPLICATION_NUMBER = APPS.APPL_NUMBER
            LEFT JOIN REPLICATE_USER.BO_APP_OBJECT AO
                ON APPS.ID = AO.APPL_ID
                AND AO.ENTITY_TYPE = 'ENTTACCT'
            LEFT JOIN REPLICATE_USER.BO_ACC_ACCOUNT AC
                ON AO.OBJECT_ID = AC.ID
            WHERE LA.APPLICATION_NUMBER = :ApplicationNumber
            ORDER BY AC.ID DESC
		";

        public static DOPApplicationSyncData GetApplicationSyncData(string applicationNumber)
        {
            DOPApplicationSyncData dopApplicationSyncData;
            List<object> parameters = new List<object>();
            parameters.Add(new OracleParameter("ApplicationNumber", applicationNumber));

            using (CardContext provider = new CardContext())
            {
                dopApplicationSyncData = provider.Database
                    .SqlQuery<DOPApplicationSyncData>(SqldopApplicationSyncData, parameters.ToArray()).FirstOrDefault();
            }

            return dopApplicationSyncData;
        }
    }
}
