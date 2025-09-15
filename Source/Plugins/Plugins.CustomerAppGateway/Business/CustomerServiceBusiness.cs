using System;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using Plugins.CustomerAppGateway.Models;
using System.Collections.Generic;
using System.Threading;
using ServiceGateway.Library.Global;
using Plugins.CustomerAppGateway.Providers;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CustomerServiceBusiness
    {
        private static readonly Semaphore SemaphoreUpload =
            new Semaphore(1, 10, FunctionBase.GetGUID());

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
                string ticketType = CustomerServiceEnum.TicketTypeUnLockCard;
                bool saveTicket = false;
                if (isLock)
                {
                    ticketType = CustomerServiceEnum.TicketTypeLockCard;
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
                    CreateTicketFromVappRequestData createTicketLockCardData = new CreateTicketFromVappRequestData();
                    createTicketLockCardData.TicketType = ticketType;
                    createTicketLockCardData.CIFNumber = cifNumber;
                    createTicketLockCardData.AccountNumber = accountNumber;
                    createTicketLockCardData.Subject = "APP - Khóa thẻ tạm thời";
                    createTicketLockCardData.FieldDetail = $"Khóa thẻ - {lockCardReason}";
                    createTicketLockCardData.Note = note;
                    createTicketLockCardData.CardStatusChange = $"{cardStatus}-{CardStatusEnum.TemporaryBlockedByClient}";

                    saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketLockCardData, out outcome, out responseCode, out description );
                    if (saveTicket == true)
                    {
                        responseCode = string.Empty;
                        description = string.Empty;
                        return CMSBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.TemporaryBlockedByClient, memNumber);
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
                bool getLastTicketLockCard = CRMBusiness.GetTicket(requestID, cifNumber, CustomerServiceEnum.TicketTypeLockCard, out TicketData lastTicketLockCard, out responseCode, out description);
                if (!getLastTicketLockCard || lastTicketLockCard == null)
                {
                    LogController.LogTrace(requestID, $"Failed to get last status when lockcard to unlock");
                    return false;
                }

                string lastStatusBeforeLock = lastTicketLockCard.CardStatusChange.Split('-')[0];

                responseCode = string.Empty;
                description = string.Empty;

                CreateTicketFromVappRequestData createTicketData = new CreateTicketFromVappRequestData();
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
                        if (CMSBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.NotActivate, memNumber))
                        {
                            return CMSBusiness.ActivateCard(requestID, cardID, memNumber);
                        }
                        LogController.LogTrace(requestID, $"Failed to UpdateCardStatus from 20 --> 12");
                        return false;
                    }
                    if (lastStatusBeforeLock == CardStatusEnum.ForcedPINChange)
                    {
                        return CMSBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.NotActivate, memNumber);
                    }
                    return CMSBusiness.ChangeCardStatus(requestID, cardID, lastStatusBeforeLock, memNumber);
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

        public static bool ReplaceCard(
            string requestID,
            string cardID,
            string memNumber,
            string deliveryAddress,
            string note,
            bool isNewPIN,
            string cifNumber,
            string accountNumber,
            string plasticType,
            out object outcome,
            out string responseCode,
            out string description)
        {
            outcome = null;
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                CreateTicketFromVappRequestData createTicketData = new CreateTicketFromVappRequestData();
                createTicketData.TicketType = CustomerServiceEnum.TicketTypeReplaceCard;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.AccountNumber = accountNumber;
                createTicketData.Subject = "APP - Cấp lại thẻ";
                createTicketData.FieldDetail = "APP - Cấp lại thẻ theo nhu cầu KH";
                createTicketData.Note = note;
                createTicketData.Description = $"Địa chỉ nhận thẻ: {deliveryAddress}";
                createTicketData.PlasticType = plasticType;

                bool saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketData, out outcome, out responseCode, out description );
                if (saveTicket == true)
                {
                    return CMSBusiness.ChangeCardStatus(requestID, cardID, CardStatusEnum.Lost, memNumber);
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

        public static bool ResetPINCount(
            string requestID,
            string cardID,
            string memNumber,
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
                responseCode = string.Empty;
                description = string.Empty;

                CreateTicketFromVappRequestData createTicketData = new CreateTicketFromVappRequestData();
                createTicketData.TicketType = CustomerServiceEnum.TicketTypeResetPINCount;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.AccountNumber = accountNumber;
                createTicketData.Subject = "APP - RESET SỐ LẦN SAI PIN";
                createTicketData.FieldDetail = "Reset số lần sai PIN - Do sai PIN 3 lần";
                createTicketData.Note = note;

                bool saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketData, out outcome, out responseCode, out description );
                if (saveTicket == true)
                {
                    return CMSBusiness.ResetPINCount(requestID, cardID, memNumber);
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

        public static bool UpdatePIN(
            string requestID,
            string rawRequestID,
            string accountNumber,
            string cifNumber,
            string pinOld,
            string pinNew,
            out object outcome,
            out string responseCode,
            out string description)
        {
            outcome = null;
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                CreateTicketFromVappRequestData createTicketData = new CreateTicketFromVappRequestData();
                createTicketData.TicketType = CustomerServiceEnum.TicketTypePINUPDATE;
                createTicketData.AccountNumber = accountNumber;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.Subject = "APP - Thay đổi PIN";
                createTicketData.FieldDetail = "Thay đổi PIN";
                bool saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketData, out outcome, out responseCode, out description);
                if (saveTicket)
                {
                    return CMSBusiness.UpdatePIN(requestID, rawRequestID, accountNumber, pinOld, pinNew , out description);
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

        public static bool UpdateCustomerInfo(
            string requestID,
            CustomerUpdateInfoRequestData requestData,
            List<DocumentData> documents,
            string cifNumber,
            string accountNumber,
            out object outcome,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;
            outcome = null;

            bool result = UploadDocuments(cifNumber, documents);
            if (result == false)
            {
                LogController.LogTrace(requestID, "Upload S3 failure.");
                return false;
            }

            try
            {
                CreateTicketFromPortalData createTicketData = new CreateTicketFromPortalData();
                createTicketData.TicketType = CustomerServiceEnum.TicketTypeUpdateCustomerInfo;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.AccountNumber = accountNumber;
                createTicketData.Subject = "APP - Cập nhật thông tin KH";
                createTicketData.FieldDetail = "APP - Cập nhật thông tin KH";
                createTicketData.IsLivenessCheck = requestData.IsLivenessCheck;
                createTicketData.LivenessCheckRequestID = requestData.LivenessCheckRequestID;
                createTicketData.LivenessCheckType = requestData.LivenessCheckType;
                createTicketData.Name = requestData.FullName;
                createTicketData.Email = requestData.Email;
                createTicketData.Sex = requestData.Sex;
                createTicketData.PermanentAddress = requestData.PermanentAddress;
                createTicketData.ResidentialAddress = requestData.ResidentialAddress;
                createTicketData.OfficeAddress = requestData.OfficeAddress;
                createTicketData.IDCard = requestData.IDCard;
                createTicketData.IDCardPlace = requestData.IDCardPlace;
                createTicketData.IDCardCreatedDate = requestData.IDCardCreatedDate;
                createTicketData.DOB = requestData.DOB;
                createTicketData.Documents = documents;
                createTicketData.DeviceID = requestData.DeviceID;
                createTicketData.Latitude = requestData.Latitude;
                createTicketData.Longitude = requestData.Longitude;
                createTicketData.CurrentAddress = requestData.CurrentAddress;
                createTicketData.IsHasCard = requestData.IsHasCard;
                createTicketData.PhoneNumber = requestData.PhoneNumber;

                bool saveTicket = CRMBusiness.CreateTicketFromPortal(requestID, createTicketData, out outcome, out responseCode, out description);
                if (saveTicket == true)
                {
                    //Update Email Profile.
                    if (UserAccountContext.UpdateProfileEmail(requestData.Email, cifNumber, out string guid) == false)
                    {
                        LogController.LogTrace(requestID, "Update Email Profile Fail");
                        return false;
                    }

                    //Update LoanApplication Email
                    if (LoanApplicationContext.UpdateEmailLoanApplication(guid, requestData.Email) == false)
                    {
                        LogController.LogTrace(requestID, "Update Email LoanApplication Fail");
                        return false;
                    }
                    return true;
                }
                else
                {
                    LogController.LogTrace(requestID, $"CreateTicketFromPortal with error: {responseCode} - {description}");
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

        public static bool CreateEmbossedInfo(
            string requestID,
            CustomerEmbossedInfoRequestData requestData,
            List<DocumentData> documents,
            string cifNumber,
            out string responseCode,
            out string description)
        {
            responseCode = string.Empty;
            description = string.Empty;

            try
            {
                CreateTicketFromVappRequestData createTicketData = new CreateTicketFromVappRequestData();
                createTicketData.TicketType = CustomerServiceEnum.TicketTypeEmbossedInfo;
                createTicketData.CIFNumber = cifNumber;
                createTicketData.AccountNumber = requestData.AccountNumber;
                createTicketData.Documents = documents;
                createTicketData.DeviceID = requestData.DeviceID;
                createTicketData.Longitude = requestData.Longitude;
                createTicketData.Latitude = requestData.Latitude;
                createTicketData.CurrentAddress = requestData.CurrentAddress;
                createTicketData.Subject = "APP - Phiếu nhận thẻ";
                createTicketData.FieldDetail = "Phiếu nhận thẻ - KH nhận sai thông tin thẻ";

                bool saveTicket = CRMBusiness.CreateTicketFromVAPP(requestID, createTicketData, out _, out responseCode, out description);
                if (saveTicket == true)
                {
                    return true;
                }
                else
                {
                    LogController.LogTrace(requestID, $"CreateTicketFromVAPP with error: {responseCode} - {description}");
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

        private static Thread SpawnThreadUpload(ThreadStart threadStart)
        {
            SemaphoreUpload.WaitOne();
            return new Thread(threadStart);
        }

        private static bool UploadDocuments(string cifNumber, List<DocumentData> documents)
        {
            bool result = true;
            CountdownEvent countdownEvent = new CountdownEvent(documents.Count);

            foreach (DocumentData document in documents)
            {
                Thread thread = SpawnThreadUpload(() =>
                {
                    bool uploadResult = UploadDocument(cifNumber, document);
                    if (uploadResult == false)
                    {
                        result = false;
                    }

                    countdownEvent.Signal();
                });
                thread.Start();
            }

            countdownEvent.Wait();
            return result;
        }

        private static bool UploadDocument(string cifNumber, DocumentData document)
        {
            try
            {
                if (!string.IsNullOrEmpty(document.DocumentContent))
                {
                    string fileName =
                        $"Tickets/{cifNumber}_{document.DocumentType}_{FunctionBase.GetGUID()}.{FileExtensionEnum.JPG}";
                    bool result = AmazonBusiness.UploadImage(fileName, document.DocumentContent, out string imageUrl);
                    document.DocumentURL = imageUrl;
                    document.DocumentContent = string.Empty;

                    return result;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
            finally
            {
                SemaphoreUpload.Release();
            }
        }
    }
}