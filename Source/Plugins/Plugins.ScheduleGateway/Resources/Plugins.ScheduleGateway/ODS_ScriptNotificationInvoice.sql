SELECT TO_CHAR(customer_number) CIFNumber
, mobile_number PhoneNumber
, 'SMS_INVOICE_' || account_number MessageType
, '' MessageTitle
, N'TK ' || account_number ||' co du no ' || TO_CHAR(total_amount_due,'FM999G999G999') || 'VND.QK vui long thanh toan tu ' || TO_CHAR(min_amount_due,'FM999G999G999') || 'VND truoc 15h ngay ' || TO_CHAR(due_date, 'dd/mm') || '.LH 19006515' MessageContent
, TO_NUMBER(TO_CHAR(invoice_date, 'yyyymmdd')) DateImport
, 0 IsNotify
, 0 IsRead
FROM SYS_DWH_PRD.GET_SMS_STATEMENT_V 
WHERE indue_overdue='Indue'