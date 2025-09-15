SELECT
  Customers.Customer_Number AS CIFNumber,
  CardTypes.Code AS CardTypeCode,
  NVL(
    json_value(DataForm.data_json_string, '$.SyncVCAS.Source_Type'),
    json_value(DataForm.data_json_string, '$.Source_Type')
  ) AS SourceCode,
  NVL(
    json_value(DataForm.data_json_string, '$.SyncVCAS.POS_Code_vCAS'),
    json_value(DataForm.data_json_string, '$.POS_Code_vCAS')
  ) AS BranchCode               
FROM
  REPLICATE_USER.BO_PRD_CUSTOMER Customers  
INNER JOIN
  REPLICATE_USER.F1_PARTY F1Partys
    ON TO_CHAR(F1Partys.CUSTOMER) = Customers.Customer_Number
INNER JOIN
  REPLICATE_USER.F1_LOAN_APPLICATION F1Applications
    ON  F1Applications.ID = F1Partys.LOAN_APPLICATION_FK
    AND F1Partys.PARTY_ROLE = 0
INNER JOIN
  REPLICATE_USER.F1_app_PROCESSING_STEP_DATA STAGE
    ON STAGE.APPLICATION_ID = F1Applications.ID
INNER JOIN 
	REPLICATE_USER.F1_CUSTOMER F1Cus 
	ON 	F1Cus.ID = F1Partys.CUSTOMER

INNER JOIN 
	REPLICATE_USER.F1_CREDIT_CARD_DETAIL Cards 
	ON 	Cards.PARTY_ID = F1Partys.ID
	INNER JOIN 
	REPLICATE_USER.F1_CREDIT_CARD_TYPE CardTypes 
	ON 	CardTypes.ID = Cards.CC_TYPE
INNER JOIN 
  REPLICATE_USER.F1_LOAN_APP_FORM_DATA_MAPS Forms
    ON Forms.LOAN_APPLICATION = F1Applications.ID
INNER JOIN
  REPLICATE_USER.F1_PERSISTENT_FORM_DATA DataForm
    ON  DataForm.ID = Forms.APP_FORM_DATA_MAPS
    AND Forms.APP_FORM_DATA_MAPS_KEY = 'ModelSyncVCAS'
WHERE 
  STAGE.Stage_Name = 'CARD_MANAGEMENT_SYSTEM'
  AND STAGE.CREATION_TIME_STAMP > SYSDATE - 24/24