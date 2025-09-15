SELECT 
	CIFNumber,	
	OriginalID,
	TO_NUMBER(TO_CHAR(DateTimeOriginal, 'YYYYmmddHH24MISS')) AS DateTimeOriginal,
	Message,
	MessageType,
	SystemType,
	PhoneNumber,
	DebitCredit,
	Username
FROM
(
SELECT 
customer.CUSTOMER_NUMBER CIFNumber
, '' PhoneNumber
, trans.UTRNNO OriginalID
, TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss') DateTimeOriginal
, CASE WHEN trans.TRANS_TYPE = 700 THEN N'Trân trọng thông báo ' || 
              TO_CHAR(TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss'), 'dd/MM HH24:MI:SS') || CHR(10) || 
              N'VietCredit đã giải ngân cho Quý khách ' || TO_CHAR(trans.REQAMT,'FM999G999G999') || N' VND qua ATM' || CHR(10) || 
              N'Để được hỗ trợ gọi 19006515'
WHEN trans.TRANS_TYPE = 548 THEN N'Trân trọng thông báo ' || 
              TO_CHAR(TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss'), 'dd/MM HH24:MI:SS') || CHR(10) || 
              N'VietCredit đã giải ngân cho Quý khách ' || TO_CHAR(trans.REQAMT,'FM999G999G999') || N' VND qua APP' || CHR(10) || 
              N'Để được hỗ trợ gọi 19006515'
ELSE N'Trân trọng thông báo ' || 
              TO_CHAR(TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss'), 'dd/MM HH24:MI:SS') || CHR(10) || 
              N'Quý khách đã thực hiện giao dịch ' || TO_CHAR(trans.REQAMT,'FM999G999G999') || N' VND' || CHR(10) || 
              N'Dư nơ hiện tại ' || TO_CHAR((SELECT ABS(SUM(balance.BALANCE))
FROM REPLICATE_USER.BO_ACC_ACCOUNT account JOIN REPLICATE_USER.BO_ACC_BALANCE balance ON account.ID=balance.ACCOUNT_ID 
WHERE trans.ACCT1=account.ACCOUNT_NUMBER
AND balance.BALANCE_TYPE NOT IN ('BLTP1001','BLTP0001','BLTP1015','BLTP0002','BLTP1014','BLTP1008')),'FM999G999G999') || N' VND' || CHR(10) || 
              N'Hạn mức còn lại ' ||  TO_CHAR(trans.ACCTBAL,'FM999G999G999') || N' VND' || CHR(10) || 
              N'Để được hỗ trợ gọi 19006515' END Message
, CASE WHEN trans.TRANS_TYPE = 700 THEN 'Withdraw'
WHEN trans.TRANS_TYPE = 548 THEN 'Disbursement'
ELSE 'Purchase' END MessageType
, 'CMS_FE' SystemType
, 'D' DebitCredit
, notification.DELIVERY_ADDRESS Username
FROM REPLICATE_USER.FE_CURR_TRANS trans
JOIN REPLICATE_USER.FE_TRANSACTION types ON trans.TRANS_TYPE=types.TRANS_TYPE
JOIN REPLICATE_USER.BO_ACC_ACCOUNT account ON trans.ACCT1=account.ACCOUNT_NUMBER
JOIN REPLICATE_USER.BO_PRD_CUSTOMER customer ON account.CUSTOMER_ID=customer.ID
INNER JOIN REPLICATE_USER.BO_NTF_CUSTOM_EVENT notification
		                    ON 
			                    notification.CUSTOMER_ID = customer.ID
		                    AND notification.Status = 'NTES0010'
WHERE 1=1
AND types.TRANS_CLASS IN ('DEBIT')
AND trans.REVERSAL=0
AND TO_CHAR(trans.UDATE) || LPAD(TO_CHAR(trans.TIME), 6, '0') BETWEEN :DateFrom AND :DateTo
AND trans.RESP=-1

UNION ALL 

SELECT 
customer.CUSTOMER_NUMBER CIFNumber
, '' PhoneNumber
, trans.UTRNNO OriginalID
, TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss') DateTimeOriginal
, CASE WHEN trans.TRANS_TYPE != 700 AND trans.TRANS_TYPE != 548 THEN N'Trân trọng thông báo ' || 
              TO_CHAR(TO_DATE(TO_CHAR(trans.UDATE) || ' ' || LPAD(TO_CHAR(trans.TIME), 6, '0'), 'yyyymmdd hh24miss'), 'dd/MM HH24:MI:SS') || CHR(10) || 
              N'Giao dịch của Quý khách đã bị hủy ' || TO_CHAR(trans.REQAMT,'FM999G999G999') || N' VND' || CHR(10) || 
              N'Dư nơ hiện tại ' || TO_CHAR((SELECT ABS(SUM(balance.BALANCE))
FROM REPLICATE_USER.BO_ACC_ACCOUNT account JOIN REPLICATE_USER.BO_ACC_BALANCE balance ON account.ID=balance.ACCOUNT_ID 
WHERE trans.ACCT1=account.ACCOUNT_NUMBER
AND balance.BALANCE_TYPE NOT IN ('BLTP1001','BLTP0001','BLTP1015','BLTP0002','BLTP1014','BLTP1008')),'FM999G999G999') || N' VND' || CHR(10) || 
              N'Hạn mức còn lại ' ||  TO_CHAR(trans.ACCTBAL,'FM999G999G999') || N' VND' || CHR(10) || 
              N'Để được hỗ trợ gọi 19006515' END Message
, CASE WHEN trans.TRANS_TYPE = 700 THEN 'Reversal_Withdraw'
WHEN trans.TRANS_TYPE = 548 THEN 'Reversal_Disbursement'
ELSE 'Reversal_Purchase' END MessageType
, 'CMS_FE' SystemType
, 'C' DebitCredit
, notification.DELIVERY_ADDRESS Username
FROM REPLICATE_USER.FE_CURR_TRANS trans
JOIN REPLICATE_USER.FE_TRANSACTION types ON trans.TRANS_TYPE=types.TRANS_TYPE
JOIN REPLICATE_USER.BO_ACC_ACCOUNT account ON trans.ACCT1=account.ACCOUNT_NUMBER
JOIN REPLICATE_USER.BO_PRD_CUSTOMER customer ON account.CUSTOMER_ID=customer.ID
INNER JOIN REPLICATE_USER.BO_NTF_CUSTOM_EVENT notification
		                    ON 
			                    notification.CUSTOMER_ID = customer.ID
		                    AND notification.Status = 'NTES0010'
WHERE 1=1
AND types.TRANS_CLASS IN ('DEBIT')
AND trans.REVERSAL=1
AND TO_CHAR(trans.UDATE) || LPAD(TO_CHAR(trans.TIME), 6, '0') BETWEEN :DateReversalFrom AND :DateReversalTo
AND trans.RESP=-1
) Result