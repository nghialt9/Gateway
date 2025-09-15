using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.Card;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Business
{
    public static class CMSBusiness
    {
        public static bool RegisterCard(ApplicationData application, out string message, out string accountNumber)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = application.RequestID;
            requestInfo.Function = FunctionAPIEnum.CMSCardRegister;
            requestInfo.Data = FunctionBase.Serialize(application);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            accountNumber = string.Empty;
            message = responseInfo.Description;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                CardRegisterResponseData content =
                    FunctionBase.Deserialize<CardRegisterResponseData>(responseInfo.Data);

                application.CardEndNumber = FunctionBase.ExtractRight(content.CardNumber, 4);
                accountNumber = application.AccountNumber = content.AccountNumber;
                application.CardId = content.CardId;
            }
            return result;
        }

        public static bool SyncDataBoToFE(string requestID, string cardId, out string message)
        {
            object data = new
            {
                CardID = cardId
            };

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSSyncBOToFE;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            message = responseInfo.Description;
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool GetCustomerInfo(
            string requestID,
            string phoneNumber,
            out CustomerAccountData customerAccount)
        {
            customerAccount = null;

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.PhoneNumber, phoneNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCustomerQuery;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                customerAccount = FunctionBase.Deserialize<CustomerAccountData>(responseInfo.Data);
            }

            return result;
        }

        public static bool GetRestrictions(string requestID, string cardId, string memNumber, out RestrictionData restrictionData)
        {
            restrictionData = null;
            object data = new
            {
                CardId = cardId,
                MemNumber = memNumber
            };

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSRestrictionsQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                restrictionData = FunctionBase.Deserialize<RestrictionData>(responseInfo.Data);
            }

            return result;
        }

        public static bool LockUnlockCard(
                string requestID,
                string cardID,
                string cardStatus,
                string memNumber,
                bool isLock,
                string lockCardReason,
                string cifNumber,
                string accountNumber,
                string note,
                out object outcome,
                out string responseCode,
                out string description)
        {
            outcome = null;
            try
            {
                string ticketType = TicketTypeEnum.TicketTypeUnLockCard;
                bool saveTicket = false;
                if (isLock)
                {
                    ticketType = TicketTypeEnum.TicketTypeLockCard;
                }

                // Check number of request lock or unlock a day
                bool getTicket = CRMBusiness.NumberOfLockUnlockRequest(requestID, cifNumber, ticketType,
                    out NumberLockUnlockCardData numberOfRequest, out responseCode, out description);
                if (getTicket)
                {
                    if (numberOfRequest != null && numberOfRequest.NumberOfRequest >= 10)
                    {
                        responseCode = ResponseEnum.BadRequest;
                        description = "KH chỉ được phép khóa thẻ/mở khóa thẻ 10 lần trong 1 ngày";
                        return false;
                    }
                }

                responseCode = string.Empty;
                description = string.Empty;
                // Lock Card Flow
                if (isLock)
                {
                    CreateTicketRequestData createTicketLockCardData = new CreateTicketRequestData();
                    createTicketLockCardData.TicketType = ticketType;
                    createTicketLockCardData.CIFNumber = cifNumber;
                    createTicketLockCardData.AccountNumber = accountNumber;
                    createTicketLockCardData.Subject = "APP - Khóa thẻ tạm thời";
                    createTicketLockCardData.FieldDetail = $"Khóa thẻ - {lockCardReason}";
                    createTicketLockCardData.Note = note;
                    createTicketLockCardData.CardStatusChange = $"{cardStatus}-{CardStatusEnum.TemporaryBlockedByClient}";

                    saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketLockCardData, out outcome, out responseCode, out description);
                    if (saveTicket == true)
                    {
                        responseCode = string.Empty;
                        description = string.Empty;
                        return CardBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.TemporaryBlockedByClient, memNumber);
                    }
                    else
                    {
                        LogController.LogTrace(requestID, $"CRMCreateTicketFromVapp with error: {responseCode} - {description}");
                        return false;
                    }
                }

                // Unlock Card Flow
                if (numberOfRequest.IsLockedByCustomer == false)
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Thẻ bị khóa bởi VietCredit. KH không thể thực hiện mở khóa thẻ. Vui lòng liên hệ TĐ 19006515";
                    LogController.LogTrace(requestID, $"Card was locked by VietCredit. Customer can not unlock");
                    return false;
                }
                bool getLastTicketLockCard = CRMBusiness.GetTicket(requestID, cifNumber, TicketTypeEnum.TicketTypeLockCard, out TicketData lastTicketLockCard, out responseCode, out description);
                if (!getLastTicketLockCard || lastTicketLockCard == null)
                {
                    LogController.LogTrace(requestID, $"Failed to get last status when lockcard to unlock");
                    return false;
                }

                string lastStatusBeforeLock = lastTicketLockCard.CardStatusChange.Split('-')[0];

                responseCode = string.Empty;
                description = string.Empty;

                CreateTicketRequestData createTicketData = new CreateTicketRequestData();
                createTicketData.TicketType = ticketType;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.AccountNumber = accountNumber;
                createTicketData.Subject = "APP - Mở khóa thẻ";
                createTicketData.FieldDetail = "Mở khóa thẻ - Do KH có nhu cầu sử dụng";
                createTicketData.Note = note;
                createTicketData.CardStatusChange = $"{CardStatusEnum.TemporaryBlockedByClient}-{lastStatusBeforeLock}";

                saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketData, out outcome, out responseCode, out description);
                if (saveTicket == true)
                {
                    responseCode = string.Empty;
                    description = string.Empty;
                    if (lastStatusBeforeLock == CardStatusEnum.Activate)
                    {
                        // If card status before lock is 00. Can't update status from 20 --> 00. Must change status from 20 --> 12, after that activate card to change from 12 --> 00
                        if (CardBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.NotActivate, memNumber))
                        {
                            return CardBusiness.ActivateCard(requestID, cardID, memNumber);
                        }
                        LogController.LogTrace(requestID, $"Failed to UpdateCardStatus from 20 --> 12");
                        return false;
                    }
                    if (lastStatusBeforeLock == CardStatusEnum.ForcedPINChange)
                    {
                        return CardBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.NotActivate, memNumber);
                    }
                    return CardBusiness.ChangeCardStatus(requestID, cardID, lastStatusBeforeLock, memNumber);
                }
                else
                {
                    LogController.LogTrace(requestID, $"CRMCreateTicketFromVapp with error: {responseCode} - {description}");
                    return false;
                }
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                return false;
            }
        }

        public static bool GetCMSCard(
            string requestID,
            string accountNumber,
            out DOPApplicationSyncData dopApplicationSyncData)
        {
            dopApplicationSyncData = null;

            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.AccountNumber, accountNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CMSCardQuery;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                dopApplicationSyncData = FunctionBase.Deserialize<DOPApplicationSyncData>(responseInfo.Data);
            }

            return result;
        }
    }
}