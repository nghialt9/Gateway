using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CMSBusiness
    {
        public static bool QueryCustomerByCIFNumber(
            string requestID,
            string cifNumber,
            out CustomerAccountData content,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            return TryQueryCustomer(
                requestID, data,
                out content,
                out responseCode, out description);
        }

        public static bool QueryCustomerByPhoneNumber(
            string requestID,
            string phoneNumber,
            out CustomerAccountData content,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.PhoneNumber, phoneNumber);

            return TryQueryCustomer(
                requestID, data,
                out content,
                out responseCode, out description);
        }

        private static bool TryQueryCustomer(
            string requestID,
            object data,
            out CustomerAccountData customerAccount,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            customerAccount = result ? FunctionBase.Deserialize<CustomerAccountData>(responseInfo.Data) : null;
            return result;
        }

        public static bool QueryCard(
            string requestID,
            string accountNumber,
            string cifNumber,
            bool isHasFasmo,
            out CardData card,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.IsHasFasmo, isHasFasmo.ToString());

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCardQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            card = result ? FunctionBase.Deserialize<CardData>(responseInfo.Data) : null;
            if (card != null)
            {
                bool resTicket = CRMBusiness.GetTicket(
               requestID,
               cifNumber,
               CardLiquidationEnum.TicketTypeCardLiquidation,
               out TicketData ticketData,
               out string resp,
               out string desc);
                if (ticketData != null)
                {
                    switch (ticketData.RequestStatus)
                    {
                        case CardLiquidationEnum.Done03:
                            card.StatusTicket = CardLiquidationEnum.Approved;
                            break;
                        case CardLiquidationEnum.Failure:
                            card.StatusTicket = CardLiquidationEnum.Denied;
                            break;
                        case null:
                        case "":
                            card.StatusTicket = CardLiquidationEnum.Pending;
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    card.StatusTicket = CardLiquidationEnum.NotCreatedYet;
                }
            }
            return result;
        }

        public static bool QueryStatement(
            string requestID,
            string cifNumber,
            string yearMonth,
            out StatementData statement,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.YearMonth, yearMonth);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSStatementQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            statement = result ? FunctionBase.Deserialize<StatementData>(responseInfo.Data) : null;
            return result;
        }

        public static List<TransactionData> SearchTransactions(
            string requestID,
            string accountNumber,
            string dateFrom,
            string dateTo)
        {
            List<TransactionData> transactions = new List<TransactionData>();
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.DateFrom, dateFrom);
            data.Add(PluginFieldEnum.DateTo, dateTo);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSTransactionSearch;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                transactions = FunctionBase.Deserialize<List<TransactionData>>(responseInfo.Data);
            }

            return transactions;
        }

        public static bool RequestPIN(
            string requestID,
            string rawRequestID,
            string accountNumber,
            out string tokenCode,
            out string responseCode,
            out string description)
        {
            return OTPBusiness.SendOTP(
                requestID,
                rawRequestID,
                accountNumber,
                OTPActionEnum.PINReset,
                out tokenCode,
                out int otpTimeout,
                out responseCode,
                out description);
        }

        public static bool ConfirmPIN(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string tokenCode,
            string otpNumber,
            out string responseCode,
            out string description)
        {
            return OTPBusiness.ConfirmOTP(
                requestID,
                rawRequestID,
                accountNumber,
                OTPActionEnum.PINReset,
                tokenCode,
                otpNumber,
                out responseCode,
                out description);
        }

        public static bool ResendPIN(
            string requestID,
            string cifNumber,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSPINResend;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool UpdatePIN(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string pinOld,
            string pinNew,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.PINOld, pinOld);
            data.Add(PluginFieldEnum.PINNew, pinNew);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.RawRequestID = rawRequestID;
            requestInfo.Function = FunctionAPIEnum.CMSPINUpdate;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool LockUnlockCardQuery(
            string requestID,
            string cardID,
            out LockUnlockCardQueryData cardData,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSLockUnlockCardQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            cardData = result ? FunctionBase.Deserialize<LockUnlockCardQueryData>(responseInfo.Data) : null;
            return result;
        }

        public static bool ChangeCardStatus(
            string requestID,
            string cardID,
            string cardStatus,
            string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.CardStatus, cardStatus);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSChangeCardStatus;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool ActivateCard(
            string requestID,
            string cardID,
            string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSActivateCard;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool ReplaceCardQuery(
            string requestID,
            string cardID,
            out ReplaceCardQueryData cardData,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSReplaceCardQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            cardData = result ? FunctionBase.Deserialize<ReplaceCardQueryData>(responseInfo.Data) : null;
            return result;
        }

        public static bool ResetPINCountQuery(
            string requestID,
            string cardID,
            out PINCountQueryData cardData,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSResetPINCountQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            cardData = result ? FunctionBase.Deserialize<PINCountQueryData>(responseInfo.Data) : null;
            return result;
        }

        public static bool ResetPINCount(
            string requestID,
            string cardID,
            string memNumber)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CardID, cardID);
            data.Add(PluginFieldEnum.MemNumber, memNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSResetPINCount;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool CustomerUpdateInfoQuery(
            string requestID,
            string cifNumber,
            out CustomerUpdateInfoQueryData customerInfo,
            out string description)
        {
            customerInfo = new CustomerUpdateInfoQueryData();

            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, CustomerServiceEnum.TicketTypeUpdateCustomerInfo);

            RequestData requestTicket = new RequestData();
            requestTicket.RequestID = requestID;
            requestTicket.Function = FunctionAPIEnum.CRMTicketQuery;
            requestTicket.Data = FunctionBase.Serialize(data);

            ResponseData responseTicket = CoreBusiness.Execute(requestTicket);
            description = responseTicket.Description;

            bool resultTicket = responseTicket.ResponseCode == ResponseEnum.Success;
            if (resultTicket)
            {
                TicketData ticket = FunctionBase.Deserialize<TicketData>(responseTicket.Data);
                PreSignURL(ticket);

                if (ticket.RequestStatus == CRMTicketStatusEnum.New || ticket.RequestStatus == CRMTicketStatusEnum.SendBack)
                {
                    customerInfo.Status = ticket.RequestStatus;

                    if (ticket.RequestStatus == CRMTicketStatusEnum.SendBack)
                    {
                        customerInfo.FullName = ticket.FullName;
                        customerInfo.Birthday = ticket.DOB?.ToString("dd/MM/yyyy");
                        customerInfo.Email = ticket.Email;
                        customerInfo.Gender = ticket.Sex;
                        customerInfo.IDNumber = ticket.IDCard;
                        customerInfo.IDCityOfIssue = ticket.IDCardPlace;
                        customerInfo.IDIssueDate = ticket.IDCardCreatedDate?.ToString("dd/MM/yyyy");
                        customerInfo.IsHasCard = ticket.IsHasCard == null ? false : ticket.IsHasCard.Value;
                        customerInfo.Documents = ticket.Documents;
                        customerInfo.TicketGUID = ticket.TicketGUID;

                        if (!string.IsNullOrEmpty(ticket.OfficeAddress))
                        {
                            var arrayFull = ticket.OfficeAddress.Split(',');
                            System.Array.Reverse(arrayFull);
                            customerInfo.OfficeAddress = new Address();
                            customerInfo.OfficeAddress.AddressCity = arrayFull[0].Trim();
                            customerInfo.OfficeAddress.AddressRegion = arrayFull[1].Trim();
                            var arrayStreet = SubArray(arrayFull, 2);
                            System.Array.Reverse(arrayStreet);
                            customerInfo.OfficeAddress.AddressStreet = string.Join(",", arrayStreet).Trim();
                            customerInfo.OfficeAddress.AddressFull = ticket.OfficeAddress;
                        }

                        if (!string.IsNullOrEmpty(ticket.ResidentialAddress))
                        {
                            var arrayFull = ticket.ResidentialAddress.Split(',');
                            System.Array.Reverse(arrayFull);
                            customerInfo.ResidentialAddress = new Address();
                            customerInfo.ResidentialAddress.AddressCity = arrayFull[0].Trim();
                            customerInfo.ResidentialAddress.AddressRegion = arrayFull[1].Trim();
                            var arrayStreet = SubArray(arrayFull, 2);
                            System.Array.Reverse(arrayStreet);
                            customerInfo.ResidentialAddress.AddressStreet = string.Join(",", arrayStreet).Trim();
                            customerInfo.ResidentialAddress.AddressFull = ticket.ResidentialAddress;
                        }

                        if (!string.IsNullOrEmpty(ticket.PermanentAddress))
                        {
                            var arrayFull = ticket.PermanentAddress.Split(',');
                            System.Array.Reverse(arrayFull);
                            customerInfo.PermanentAddress = new Address();
                            customerInfo.PermanentAddress.AddressCity = arrayFull[0].Trim();
                            customerInfo.PermanentAddress.AddressRegion = arrayFull[1].Trim();
                            var arrayStreet = SubArray(arrayFull, 2);
                            System.Array.Reverse(arrayStreet);
                            customerInfo.PermanentAddress.AddressStreet = string.Join(",", arrayStreet).Trim();
                            customerInfo.PermanentAddress.AddressFull = ticket.PermanentAddress;
                        }

                        if (!string.IsNullOrEmpty(ticket.PhoneNumber))
                        {
                            customerInfo.PhoneNumber = ticket.PhoneNumber;
                        }
                    }

                    return true;
                }
            }

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerUpdateInfoQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            description = responseInfo.Description;

            bool resultInfo = responseInfo.ResponseCode == ResponseEnum.Success;
            if (resultInfo)
            {
                Dictionary<string, string> dicCustomerData = FunctionBase.Deserialize<Dictionary<string, string>>(responseInfo.Data);
                customerInfo = FunctionBase.Deserialize<CustomerUpdateInfoQueryData>(responseInfo.Data);
                string mobileNumber = dicCustomerData["MobileNUmber"];
                if (!string.IsNullOrEmpty(mobileNumber))
                {
                    customerInfo.PhoneNumber = mobileNumber;
                }
            }
            return resultInfo;
        }

        public static T[] SubArray<T>(this T[] array, int offset)
        {
            int length = array.Length - offset;
            T[] result = new T[length];
            System.Array.Copy(array, offset, result, 0, length);
            return result;
        }

        private static void PreSignURL(TicketData ticket)
        {
            if (ticket != null)
            {
                foreach (DocumentData document in ticket.Documents)
                {
                    if (string.IsNullOrWhiteSpace(document.DocumentURL))
                    {
                        continue;
                    }

                    AmazonBusiness.GetPreSignedUrl(document.DocumentURL, out string preSignedUrl);
                    document.DocumentURL = preSignedUrl;
                }
            }
        }

        //Thanh lý thẻ
        public static bool CardLiquidation(
            string requestID,
            string accountNumber,
            string cifNumber,
            string note,
            string desc,
            out string responseCode,
            out string description)
        {
            CardData card = new CardData();
            bool resCard = QueryCard(requestID, accountNumber, cifNumber, isHasFasmo: false, out card, out responseCode, out description);
            if (resCard)
            {
                if (card == null)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Thông tin thẻ không tồn tại";
                    LogController.LogTrace(requestID, $"Card information does not exist");
                    return false;
                }

                if (card.TotalAmountDue > 0)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Tổng dư nợ của QK > 0, QK vui lòng thanh toán hết tổng dư nợ trước khi thực hiện yêu cầu";
                    LogController.LogTrace(requestID, $"Total outstanding balance is greater than 0: {card?.TotalAmountDue}");
                    return false;
                }

                if (card.CardStatus == CardStatusEnum.WarmCard
                    || card.CardStatus == CardStatusEnum.NotPermit
                    || card.CardStatus == CardStatusEnum.TemporaryBlockedByClient
                    || card.AccountStatus == AccountStatusEnum.DebtSale)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Yêu cầu của QK chưa thực hiện được, vui lòng liện hệ tổng đài 19006515 để được hỗ trợ";
                    LogController.LogTrace(requestID, $"Card status not valid {card?.CardStatus}");
                    return false;
                }

                if (card.AccountStatus == AccountStatusEnum.Close)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Yêu cầu của QK không thực hiện được, do thẻ của QK đã được thanh lý";
                    LogController.LogTrace(requestID, $"Account status not valid {card?.AccountStatus}");
                    return false;
                }

                if (card.StatusTicket == CardLiquidationEnum.Pending)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Yêu cầu của Quý khách đang được xử lý, xin vui lòng đợi thông báo từ VietCredit hoặc liên hệ 19006515 để được hổ trợ. Xin cảm ơn";
                    LogController.LogTrace(requestID, "Ticket has not been processed ");
                    return false;
                }

                if (card.StatusTicket == CardLiquidationEnum.Approved)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Quý khách đã gửi yêu cầu thành công, yêu cầu của QK sẽ được thực hiện từ 3 đến 5 ngày làm việc, Vui lòng đợi thông báo từ VietCredit hoặc liên hệ 19006515 để được hỗ trợ.";
                    LogController.LogTrace(requestID, "Ticket has been approved");
                    return false;
                }


                if (card.AccountStatus == AccountStatusEnum.Activate
                    || card.AccountStatus == AccountStatusEnum.CreditsOnly
                    || card.AccountStatus == AccountStatusEnum.Inactivate
                    || card.AccountStatus == AccountStatusEnum.WriteOff
                    || card.AccountStatus == AccountStatusEnum.DebtRestructuring)
                {
                    ResponseData responseInfo = new ResponseData();
                    bool result;

                    string subject = CustomerServiceEnum.SubjectCardLiquidation;
                    string fieldDetail = CustomerServiceEnum.FieldDetailCardLiquidation;
                    string ticketType = CustomerServiceEnum.TicketTypeCardLiquidation;
                    //bool resSendNotify;
                    if (card.CardStatus == CardStatusEnum.Activate || card.CardStatus == CardStatusEnum.CardNotActive || card.CardStatus == CardStatusEnum.SendOrForcedPinChange)
                    {
                        card.CardStatus = CardStatusEnum.PermanentBlockedByClient;
                        //Update CMS card status -> 21
                        ChangeCardStatus(requestID, card.CardID.ToString(), card.CardStatus, card.MemNumber.ToString());
                    }

                    if (card.CardStatus == CardStatusEnum.Activate
                        || card.CardStatus == CardStatusEnum.CardNotActive
                        || card.CardStatus == CardStatusEnum.SendOrForcedPinChange
                        || card.CardStatus == CardStatusEnum.PermanentBlockedByClient
                        || card.CardStatus == CardStatusEnum.DoNotHnor
                        || card.CardStatus == CardStatusEnum.Lost
                        || card.CardStatus == CardStatusEnum.StolenCapture
                        || card.CardStatus == CardStatusEnum.CallSecurity
                        || card.CardStatus == CardStatusEnum.InvalidCard
                        || card.CardStatus == CardStatusEnum.InstantCardPersonificationWaiting
                        || card.CardStatus == CardStatusEnum.FraudPrvention)
                    {
                        responseInfo = CreateTicketFromVapp(requestID, accountNumber, cifNumber, subject, fieldDetail, note, ticketType, card.CardStatus, desc);
                        responseCode = responseInfo.ResponseCode;
                        description = responseInfo.Description;
                        result = responseCode == ResponseEnum.Success;
                        if (!result)
                        {
                            LogController.LogTrace(requestID, $"Send ticket failed!");
                        }
                        //resSendNotify = SendNotification(requestID, cifNumber, result);
                        return result;
                    }

                    responseCode = ResponseEnum.BadRequest;
                    description = "Trạng thái thẻ không hợp lệ";
                    LogController.LogTrace(requestID, $"Card status not valid {card?.CardStatus}");
                    return false;
                }

                responseCode = ResponseEnum.BadRequest;
                description = "Trạng thái tài khoản không hợp lệ";
                LogController.LogTrace(requestID, $"Account status not valid {card?.AccountStatus}");
                return false;
            }
            responseCode = ResponseEnum.BadRequest;
            description = "Thông tin thẻ không tồn tại";
            LogController.LogTrace(requestID, $"Card information does not exist");
            return false;
        }

        //Tạo ticket CRM
        public static ResponseData CreateTicketFromVapp(
            string requestID, string accountNumber, string cifNumber, string subject, string fieldDetail,
            string note, string ticketType, string cardStatusChange, string description)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.Subject, subject);
            data.Add(PluginFieldEnum.FieldDetail, fieldDetail);
            data.Add(PluginFieldEnum.CardReasonLiquidation, note);
            data.Add(PluginFieldEnum.TicketType, ticketType);
            data.Add(PluginFieldEnum.CardStatusChange, cardStatusChange);
            data.Add(PluginFieldEnum.Description, description);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            return responseInfo;
        }

        //Lấy thông tin ticket
        public static bool GetTicket(
            string requestID,
            string cifNumber,
            string ticketType,
            out TicketData ticket,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);
            }

            return result;
        }
    }
}