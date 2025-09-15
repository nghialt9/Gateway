SELECT
	-- GENERAL
	Applications.APPLICATION_NUMBER AS ApplicationNumber,
	TO_CHAR(FROM_TZ(Applications.CREATION_TIME_STAMP, 'UTC') AT TIME ZONE 'Asia/Saigon', 'yyyyMMdd') AS DateTimeCreate,
	
	-- PERSONAL
	Customers.ID AS CIFNumber,
	CardInfos.ACCOUNT_NUMBER AS AccountNumber,
	--Persons.FULL_NAME AS FullName,
	--Identifications.IDENTIFICATION_NUMBER AS IdentityNumber,
	--Phones.PHONE_NUMBER AS PhoneNumber,
	CardInfos.FullName,
	CardInfos.IdentityNumber,
	CardInfos.PhoneNumber,
	TO_CHAR(FROM_TZ(Persons.DATE_OF_BIRTH, 'UTC') AT TIME ZONE 'Asia/Saigon', 'dd/MM/yyyy') AS BirthDay,
	Emails.EMAIL_ADDRESS AS Email,
	TO_CHAR(FROM_TZ(Identifications.ISSUE_DATE, 'UTC') AT TIME ZONE 'Asia/Saigon', 'dd/MM/yyyy') AS IssueDate,
	IdentificationPlaces.ISSUE_PLACE AS IssuePlace,
	Gender.CODE AS Gender,
	HomeAddress.DISTRICT_NAME AS DistrictName,
	HomeAddress.CITY_NAME AS CityName,
	HomeAddress.FULL_ADDRESS || ', ' || HomeAddress.DISTRICT_NAME || ', ' || HomeAddress.CITY_NAME AS HomeFullAddress,
	AlternativeAddress.FULL_ADDRESS || ', ' || AlternativeAddress.DISTRICT_NAME || ', ' || AlternativeAddress.CITY_NAME AS AlternativeFullAddress,
	NVL(HomeAddress.TOTAL_YEARS, 0) AS TotalYearInResident,
	NVL(HomeAddress.TOTAL_MONTHS, 0) AS TotalMonthInResident,
	NVL(Customers.NUMBER_OF_DEPENDENTS, 0) AS NumberOfDependents,
	TO_NUMBER(NVL(Customers.YEARS_IN_TOTAL_OCCUPATION, '0'))	AS TotalYearOccupation,
	TO_NUMBER(NVL(Customers.MONTHS_IN_TOTAL_OCCUPATION, '0'))	AS TotalMonthOccupation,
	HouseType.NAME AS HouseType,
	Education.NAME AS Education,
	MartialStatus.NAME AS MartialStatus,
	
	-- COMPANY / SCHOOL
	Employers.EMPLOYER_NAME AS CompanyName,
	CompanyAddress.PHONE_NUMBER AS CompanyPhoneNumber,
	Industries.NAME AS CompanyIndustry,
	CompanyType.NAME AS CompanyType,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.Employer_Status.Labour_Contract_Type') LabourContractType,
	FLOOR((NVL(Financials.TTANI_BASE_VALUE, 0) - NVL(Financials.TTAEX_BASE_VALUE, 0)) / 12 / 1000) * 1000 AS NetIncome,
	CompanyAddress.FULL_ADDRESS || ', ' || CompanyAddress.DISTRICT_NAME || ', ' || CompanyAddress.CITY_NAME AS CompanyFullAddress,
	NVL(Companies.YEARS_IN_OCCUPATION, 0) AS TotalYearExperience,
	NVL(Companies.MONTHS_IN_OCCUPATION, 0) AS TotalMonthExperience,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.NewIncomeFields.EmployeeDepartment') CompanyDepartment,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.NewIncomeFields.SalaryDay') SalaryDay,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.Additional_Fields.Salary_Payment_Method') SalaryPaymentMethod,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.Customer_Details.Employment_Level') EmploymentLevel,
	TO_NUMBER(NVL(JSON_VALUE(Fields.DATA_JSON_STRING, '$.NewIncomeFields.OtherIncome'), '0')) AS OtherIncome,
	
	-- CARD DEVLIVERY
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.Customer_Details.Card_Delivery_Address') DeliveryAddress,
	
	-- CARD INFO
	Cards.EMBOSSED_NAME AS EmbossingName,
	CardInfos.CardNumber,
	CardTypes.DESCRIPTION AS CardTypeName,
	CardTypes.Code AS CardTypeCode,
	BillingDueDay.description AS PaymentDay,
	Cards.DLIMIT_BASE_VALUE AS RequestLimit,
	Cards.ACLIMIT_BASE_VALUE AS CreditLimit,
	CMS.InterestRate,
	JSON_VALUE(Fields.DATA_JSON_STRING, '$.Embossed_Card_Details.Embossed_Card') EmbossedCard,
	
	-- SALE
	SaleInfo.SourceType,
	SaleInfo.SaleEmail,
	SaleInfo.BranchName,
	SaleInfo.BranchCode,
	TO_CHAR(SaleInfo.RegionCode) as RegionCode,
	REPLACE(sys_dwh_prd.API_DATA_INTERGRATION_PKG.GETMONTHTEMPLATE(), '@', TO_NCHAR(CardInfos.CardEffectiveTime)) CardEffectiveTime
FROM
	REPLICATE_USER.F1_LOAN_APPLICATION Applications
	
INNER JOIN 
	REPLICATE_USER.F1_LOAN_APP_FORM_DATA_MAPS Forms 
	ON Forms.LOAN_APPLICATION = Applications.ID
	
INNER JOIN 
	REPLICATE_USER.F1_PERSISTENT_FORM_DATA Fields 
	ON 	Fields.ID = Forms.APP_FORM_DATA_MAPS
	AND Forms.APP_FORM_DATA_MAPS_KEY = 'ModelAdditionalFields'
            
LEFT JOIN (
	SELECT
		Forms.LOAN_APPLICATION AS ApplicationNumber,
		FieldCustom.CUSTOME_ITEM_LABEL AS EmploymentLevel
	FROM 
		REPLICATE_USER.F1_LOAN_APP_FORM_DATA_MAPS Forms
		
	INNER JOIN 
		REPLICATE_USER.F1_PERSISTENT_FORM_DATA Fields 
		ON 	Fields.ID = Forms.APP_FORM_DATA_MAPS
		AND Forms.APP_FORM_DATA_MAPS_KEY = 'ModelCompanyInfo'
		
	INNER JOIN 
		ODS_USER.F1_FIELD_CUSTOM_OPTIONS FieldCustom 
		ON JSON_VALUE(Fields.DATA_JSON_STRING,	'$.thong_tin_khach_hang.chuc_vu') = FieldCustom.CUSTOME_ITEM_VALUE
) CompanyExtensions 
	ON CompanyExtensions.ApplicationNumber = Applications.ID
						
INNER JOIN 
	REPLICATE_USER.F1_PARTY Partys 
	ON 	Partys.LOAN_APPLICATION_FK = Applications.ID
	AND Partys.PARTY_ROLE = 0
	
INNER JOIN 
	REPLICATE_USER.F1_CUSTOMER Customers 
	ON 	Customers.ID = Partys.CUSTOMER
	
INNER JOIN 
	REPLICATE_USER.F1_IDENTIFICATION_DETAIL Identifications 
	ON 	Identifications.CUSTOMER_FK = Customers.ID
	
INNER JOIN 
	REPLICATE_USER.F1_PHONE_NUMBER Phones 
	ON 	Phones.CONTACT_INFO_FK = Customers.CONTACT_INFO
	
INNER JOIN 
	REPLICATE_USER.F1_OCCUPATION_INFO Companies 
	ON 	Companies.CUSTOMER_FK_NS = Customers.ID
	
INNER JOIN 
	REPLICATE_USER.F1_CREDIT_CARD_DETAIL Cards 
	ON 	Cards.PARTY_ID = Partys.ID
	
INNER JOIN 
	REPLICATE_USER.F1_CREDIT_CARD_APPLICATION CreditCards 
	ON 	CreditCards.ID = Cards.CREDIT_CARD_APPLICATION
	
INNER JOIN 
	REPLICATE_USER.F1_CREDIT_CARD_TYPE CardTypes 
	ON 	CardTypes.ID = Cards.CC_TYPE
	
LEFT JOIN 
	REPLICATE_USER.F1_TEMP_EMPLOYER Employers 
	ON 	Employers.ID = Companies.TEMP_EMPLOYER
	
LEFT JOIN (
	SELECT
		Education.CUSTOMER_FK,
		GenericParameters.NAME
	FROM
		REPLICATE_USER.F1_GENERIC_PARAMETER GenericParameters
	INNER JOIN 
		REPLICATE_USER.F1_EDUCATIONAL_DETAIL Education 
		ON 	Education.QUALIFICATION_TYPE = GenericParameters.ID
) Education 
	ON 	Education.CUSTOMER_FK = Customers.ID
	
LEFT JOIN (
	SELECT
		Forms.LOAN_APPLICATION,
		Cities.CITY_NAME AS ISSUE_PLACE
	FROM
		REPLICATE_USER.F1_LOAN_APP_FORM_DATA_MAPS Forms
		
	INNER JOIN 
		REPLICATE_USER.F1_PERSISTENT_FORM_DATA Fields ON
		Fields.ID = Forms.APP_FORM_DATA_MAPS
		AND Forms.APP_FORM_DATA_MAPS_KEY = 'ModelAdditionalFields'
		
	LEFT JOIN 
		REPLICATE_USER.F1_CITY Cities 
		ON  Cities.ID = SUBSTR(JSON_VALUE(Fields.data_json_string, '$.Additional_Fields.Identification_City_of_Issue'), 27, 7) 
) IdentificationPlaces 
	ON  IdentificationPlaces.LOAN_APPLICATION = Applications.ID

LEFT JOIN (
	SELECT
		Addresses.CONTACT_INFO_FK,
		Addresses.ACCOMODATION_TYPE,
		Addresses.YEARS_IN_CURRENT_CITY AS TOTAL_YEARS,
		Addresses.MONTHS_IN_CURRENT_CITY AS TOTAL_MONTHS,
		Cities.CITY_NAME AS CITY_NAME,
		Areas.AREA_NAME AS DISTRICT_NAME,
		Addresses.ADDRESS_LINE1 AS FULL_ADDRESS
	FROM
		REPLICATE_USER.F1_CUSTOMER Customers
	INNER JOIN 
		REPLICATE_USER.F1_ADDRESS Addresses 
		ON  Addresses.CONTACT_INFO_FK = Customers.CONTACT_INFO
		
	INNER JOIN REPLICATE_USER.F1_CITY Cities 
		ON 	Cities.ID = Addresses.CITY
		
	INNER JOIN REPLICATE_USER.F1_AREA Areas 
		ON 	Areas.ID = Addresses.AREA
		
	INNER JOIN REPLICATE_USER.F1_GENERIC_PARAMETER AddressType 
		ON 	AddressType.ID = Addresses.ADDRESS_TYPE
		AND AddressType.DTYPE = 'AddressType'
		AND AddressType.CODE = 'ResidentialAddress'
	WHERE
		Customers.ID = :CIFNumber
) HomeAddress 
	ON 	HomeAddress.CONTACT_INFO_FK = Customers.CONTACT_INFO
	
LEFT JOIN (
	SELECT
		Addresses.CONTACT_INFO_FK,
		Cities.CITY_NAME AS CITY_NAME,
		Areas.AREA_NAME AS DISTRICT_NAME,
		Addresses.ADDRESS_LINE1 AS FULL_ADDRESS
	FROM
		REPLICATE_USER.F1_CUSTOMER Customers
	INNER JOIN 
		REPLICATE_USER.F1_ADDRESS Addresses 
		ON Addresses.CONTACT_INFO_FK = Customers.CONTACT_INFO
		
	INNER JOIN 
		REPLICATE_USER.F1_CITY Cities 
		ON 	Cities.ID = Addresses.CITY
		
	INNER JOIN 
	REPLICATE_USER.F1_AREA Areas 
		ON 	Areas.ID = Addresses.AREA
		
	INNER JOIN 
		REPLICATE_USER.F1_GENERIC_PARAMETER AddressType 
		ON 	AddressType.ID = Addresses.ADDRESS_TYPE
		AND AddressType.DTYPE = 'AddressType'
		AND AddressType.CODE = 'PermanentAddress'
	WHERE
		Customers.ID = :CIFNumber
) AlternativeAddress 
	ON 	AlternativeAddress.CONTACT_INFO_FK = Customers.CONTACT_INFO
	
LEFT JOIN (
	SELECT
		Addresses.CONTACT_INFO_FK,
		Cities.CITY_NAME AS CITY_NAME,
		Areas.AREA_NAME AS DISTRICT_NAME,
		Addresses.ADDRESS_LINE1 AS FULL_ADDRESS,
		NVL(CompanyPhones.STD_CODE, '') || REPLACE(REPLACE(REPLACE(TRIM(NVL(CompanyPhones.PHONE_NUMBER, '')), ' ', ''), '-', ''), '+84', '') AS PHONE_NUMBER
	FROM
		REPLICATE_USER.F1_CUSTOMER Customers
	INNER JOIN 
		REPLICATE_USER.F1_ADDRESS Addresses 
		ON 	Addresses.CONTACT_INFO_FK = Customers.CONTACT_INFO
		
	INNER JOIN REPLICATE_USER.F1_CITY Cities 
		ON 	Cities.ID = Addresses.CITY
		
	INNER JOIN 
		REPLICATE_USER.F1_AREA Areas 
		ON 	Areas.ID = Addresses.AREA
		
	INNER JOIN 
		REPLICATE_USER.F1_GENERIC_PARAMETER AddressType 
		ON 	AddressType.ID = Addresses.ADDRESS_TYPE
		AND AddressType.DTYPE = 'AddressType'
		AND AddressType.CODE = 'OfficeAddress'
		
	LEFT JOIN 
		REPLICATE_USER.F1_PHONE_NUMBER CompanyPhones 
		ON 	CompanyPhones.ADDRESS_FK = Addresses.ID
	WHERE
		Customers.ID = :CIFNumber
) CompanyAddress
	ON 	CompanyAddress.CONTACT_INFO_FK = Customers.CONTACT_INFO
	
LEFT JOIN 
	REPLICATE_USER.F1_EMAIL_INFO Emails 
	ON 	Emails.CONTACT_INFO_FK = Customers.CONTACT_INFO
	AND Emails.EMAIL_ADDRESS IS NOT NULL
	
LEFT JOIN 
	REPLICATE_USER.F1_INDUSTRY Industries 
	ON 	Industries.ID = Companies.INDUSTRY
	
LEFT JOIN 
	REPLICATE_USER.F1_FINANCIAL_INFORMATION Financials 
	ON 	Financials.ID = Customers.FINANCIAL_INFORMATION
	
LEFT JOIN 
	REPLICATE_USER.F1_FINANCIAL_DETAIL FinancialDetails 
	ON 	FinancialDetails.FINANCIAL_INFO_FK_OID = Financials.ID
	
INNER JOIN 
	REPLICATE_USER.F1_PERSON_INFO Persons 
	ON 	Persons.ID = Customers.PERSON_INFO
	
LEFT JOIN 
	REPLICATE_USER.F1_GENERIC_PARAMETER Gender 
	ON 	Gender.ID = Persons.GENDER
	
LEFT JOIN 
	REPLICATE_USER.F1_GENERIC_PARAMETER MartialStatus 
	ON 	MartialStatus.ID = Persons.MARITAL_STATUS
	
LEFT JOIN 
	REPLICATE_USER.F1_GENERIC_PARAMETER HouseType 
	ON 	HouseType.ID = HomeAddress.ACCOMODATION_TYPE
	
LEFT JOIN 
	REPLICATE_USER.F1_GENERIC_PARAMETER CompanyType 
	ON 	CompanyType.ID = Companies.TYPE_OF_COMPANY
	
LEFT JOIN 
	REPLICATE_USER.F1_GENERIC_PARAMETER BillingDueDay 
	ON 	BillingDueDay.ID = Cards.BILLING_DUE_DAY
	
INNER JOIN (
	SELECT * FROM (
		SELECT cards.*
        FROM
        (SELECT
            TO_NUMBER(Customers.CUSTOMER_NUMBER) AS CIFNumber,
            Persons.SURNAME || ' ' || Persons.FIRST_NAME As FullName,
            Identities.ID_NUMBER As IdentityNumber,
            Notifications.DELIVERY_ADDRESS As PhoneNumber,
            cref.CREF_NO AS CardNumber,
            Accounts.CUSTOMER_ID,
            Accounts.ACCOUNT_NUMBER,
            ROUND(MONTHS_BETWEEN (Instances.EXPIR_DATE, Instances.START_DATE)) CardEffectiveTime,
            COUNT(*) OVER (PARTITION BY Accounts.ACCOUNT_NUMBER) CARD_COUNT
        FROM
            REPLICATE_USER.BO_PRD_CUSTOMER Customers
        
        INNER JOIN 
            REPLICATE_USER.BO_NTF_CUSTOM_EVENT Notifications
            ON 	Notifications.CUSTOMER_ID = Customers.ID
            AND Notifications.Status = 'NTES0010'
        
        INNER JOIN 
            REPLICATE_USER.BO_COM_PERSON Persons
            ON  Persons.ID = Customers.OBJECT_ID
        
        INNER JOIN 
            REPLICATE_USER.BO_COM_ID_OBJECT Identities
            ON 	Identities.OBJECT_ID = Persons.ID
        
        INNER JOIN 
            REPLICATE_USER.BO_ACC_ACCOUNT Accounts 
            ON 	Accounts.CUSTOMER_ID = Customers.ID
        
        INNER JOIN REPLICATE_USER.BO_ISS_CARD Cards 
            ON 	Cards.CUSTOMER_ID = Accounts.CUSTOMER_ID
            AND Cards.CONTRACT_ID = Accounts.CONTRACT_ID
            
        INNER JOIN REPLICATE_USER.BO_ISS_CARD_INSTANCE Instances
            ON Cards.ID = Instances.CARD_ID
            
        INNER JOIN REPLICATE_USER.FE_CREF_TAB cref
            ON Cards.ID = cref.CARD_ID
        WHERE
            Customers.CUSTOMER_NUMBER = TO_CHAR(:CIFNumber)
        ORDER BY
            Identities.ID DESC,
            Notifications.ID DESC,
            Cards.ID DESC) cards
        INNER JOIN
        (SELECT
            Accounts.ACCOUNT_NUMBER,
            COUNT(*) ACCOUNT_COUNT
        FROM 
            REPLICATE_USER.BO_PRD_CUSTOMER Customers
        INNER JOIN 
            REPLICATE_USER.BO_ACC_ACCOUNT Accounts 
            ON 	Accounts.CUSTOMER_ID = Customers.ID
        INNER JOIN
            REPLICATE_USER.FE_CARD_ACCT_TAB CardAccounts
            ON CardAccounts.ACCT_NO=Accounts.ACCOUNT_NUMBER
        WHERE 
            Customers.CUSTOMER_NUMBER = TO_CHAR(:CIFNumber)
        GROUP BY Accounts.ACCOUNT_NUMBER
        ) accounts
        ON cards.ACCOUNT_NUMBER=accounts.ACCOUNT_NUMBER
        AND cards.CARD_COUNT=accounts.ACCOUNT_COUNT
	) Result
	WHERE RowNum = 1
) CardInfos 
	ON 	CardInfos.CIFNumber = Customers.ID
	
LEFT JOIN (
	SELECT 
		Applications.ID AS LOAN_APPLICATION,
		NVL(
			json_value(Fields.data_json_string, '$.SyncVCAS.Source_Type'),
			json_value(Fields.data_json_string, '$.Source_Type')
		) AS SourceType,
		NVL(
			json_value(Fields.data_json_string, '$.SyncVCAS.Email_vCAS'),
			json_value(Fields.data_json_string, '$.Email_vCAS')
		) As SaleEmail,
		Organizations.NAME AS BranchName,
		Organizations.BRANCH_CODE AS BranchCode,
		Region.REGION_CDE AS RegionCode
	FROM 
		REPLICATE_USER.F1_LOAN_APPLICATION Applications
		
	INNER JOIN 
		REPLICATE_USER.F1_LOAN_APP_FORM_DATA_MAPS Forms
		ON Forms.LOAN_APPLICATION = Applications.ID
			
	INNER JOIN
		REPLICATE_USER.F1_PERSISTENT_FORM_DATA Fields
		ON  Fields.ID = Forms.APP_FORM_DATA_MAPS
		AND Forms.APP_FORM_DATA_MAPS_KEY = 'ModelSyncVCAS'   
		
	LEFT JOIN 
		REPLICATE_USER.F1_ORGANIZATION Organizations
		ON  Organizations.BRANCH_CODE = NVL(
			JSON_VALUE(Fields.DATA_JSON_STRING, '$.SyncVCAS.POS_Code_vCAS'),
			JSON_VALUE(Fields.DATA_JSON_STRING, '$.POS_Code_vCAS'))
				
	LEFT JOIN		
		SYS_DWH_PRD.DW_F1_POS_REGION_DIM Region
		ON Region.BRANCH_CDE = Organizations.BRANCH_CODE
) SaleInfo
	ON  SaleInfo.LOAN_APPLICATION = Applications.ID

LEFT JOIN (
	SELECT
		TO_NUMBER(Customers.CUSTOMER_NUMBER) AS CIFNumber,
		TO_NUMBER(FeeTier.PERCENT_RATE) AS InterestRate
	FROM
		REPLICATE_USER.BO_PRD_CUSTOMER Customers
		
	INNER JOIN 
		REPLICATE_USER.BO_PRD_CONTRACT Contracts
		ON 	Contracts.ID = Customers.CONTRACT_ID
		
	INNER JOIN 
		REPLICATE_USER.BO_PRD_PRODUCT Products 
		ON 	Products.ID = Contracts.PRODUCT_ID
		
	INNER JOIN 
		REPLICATE_USER.BO_PRD_ATTRIBUTE_VALUE ProductAttributes 
		ON 	ProductAttributes.OBJECT_ID = Products.ID
		AND ProductAttributes.ATTR_ID = 10000378
		
		-- CRD_INTEREST_RATE
	INNER JOIN 
		REPLICATE_USER.BO_FCL_FEE_TIER FeeTier 
		ON 	FeeTier.FEE_ID = To_Number(SubStr(ProductAttributes.ATTR_VALUE, 11, 8))
	WHERE
		Customers.CUSTOMER_NUMBER = TO_CHAR(:CIFNumber)
	AND RowNum = 1
	ORDER BY
		ProductAttributes.REGISTER_TIMESTAMP DESC 
) CMS
	ON  CMS.CIFNumber = Customers.ID
	
WHERE
	Customers.ID = :CIFNumber
AND ROWNUM = 1