select cust.customer_number AS CIFNumber,
       TO_CHAR(card.id) AS CardID,
       TO_CHAR(trans.udate) AS TransDate,
       TO_CHAR(trans.time) AS TransTime
from Replicate_user.Fe_Curr_Trans trans
JOIN Replicate_user.Bo_Iss_Card card ON card.Card_Mask = trans.hpan
JOIN Replicate_user.Bo_Prd_Customer cust ON cust.ID = card.customer_id
where trans.resp = '904'
      AND trans.udate = :TransDate
      AND trans.time >= :TimeFrom 
      AND trans.time < :TimeTo