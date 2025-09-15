SELECT 
	Notifications.FULL_NAME As FullName,
	Notifications.CIF_NUMBER As CIFNumber,
	Notifications.ACCOUNT_NUMBER As AccountNumber,
	Notifications.MOBILE_NUMBER As PhoneNumber,
	Notifications.DAILY_MAD As MinAmountDue,
	Notifications.PD As PaymentDue,
	To_Number(To_Char(Notifications.NGAY_GUI_SMS, 'yyyyMMdd')) As DateNotify
FROM
	SYS_DWH_PRD.RPT_COLL_DAILY_PD1_3_5 Notifications 
WHERE
	PD = :PD 
	AND Notifications.ACCOUNT_NUMBER > :AccountNumber
	AND Notifications.CIF_NUMBER IS NOT NULL
ORDER BY Notifications.ACCOUNT_NUMBER
FETCH FIRST 100 ROWS ONLY