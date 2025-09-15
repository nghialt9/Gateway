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
repayment.cif_number CIFNumber
, '' PhoneNumber
, repayment.opr_id OriginalID
, repayment.oper_date DateTimeOriginal
, TO_CHAR(repayment.oper_date, 'dd/MM HH24:MI') || N' Cám ơn bạn đã thanh toán ' || TO_CHAR(repayment.payment_amount,'FM999G999G999') || N'VND.' || CASE WHEN repayment.indue_overdue = 'Indue' THEN N' Hạn mức còn lại ' || TO_CHAR(repayment.available_balance,'FM999G999G999') ELSE N' Tổng nợ còn lại ' || TO_CHAR(repayment.total_amount_due,'FM999G999G999') END || 'VND. LH 19006515' Message
, 'Payment' MessageType
, 'CMS_BO' SystemType
, 'C' DebitCredit
, repayment.mobile_number Username
FROM SYS_DWH_PRD.RPT_SMS_CARD_LOAN_REPAYMENT_REALTIME_V repayment
WHERE repayment.posting_date BETWEEN :DateStart AND :DateEnd

UNION ALL

SELECT
repayment.cif_number CIFNumber
, repayment.mobile_number PhoneNumber
, repayment.opr_id OriginalID
, repayment.oper_date DateTimeOriginal
, TO_CHAR(repayment.oper_date, 'dd/MM HH24:MI') || N' Cam on ban da thanh toan ' || TO_CHAR(repayment.payment_amount,'FM999G999G999') || N'VND.' || CASE WHEN repayment.indue_overdue = 'Indue' THEN N' Han muc con lai ' || TO_CHAR(repayment.available_balance,'FM999G999G999') ELSE N' Tong no con lai ' || TO_CHAR(repayment.total_amount_due,'FM999G999G999') END || 'VND. LH 19006515' Message
, 'SMS_Payment' MessageType
, 'CMS_BO' SystemType
, 'C' DebitCredit
, repayment.mobile_number Username
FROM SYS_DWH_PRD.RPT_SMS_CARD_LOAN_REPAYMENT_REALTIME_V repayment
WHERE repayment.mobile_number IS NOT NULL
AND repayment.posting_date BETWEEN :DateStart AND :DateEnd
) Result