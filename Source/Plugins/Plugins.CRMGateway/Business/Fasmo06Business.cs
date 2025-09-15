using Plugins.CRMGateway.Enum;
using Plugins.CRMGateway.Models;
using Plugins.CRMGateway.Providers;
using Plugins.CRMGateway.Services;
using PluginsPlugins.CRMGateway.Enum;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;

namespace Plugins.CRMGateway.Business
{
    public static class Fasmo06Business
    {
        private static string ProcessingCode;
        private static string ActionCode;
        private static string FunctionCode;

        private static bool IS_SIMULATOR_FASMO06;
        private static bool IS_SIMULATOR_FASMO06_HOLD_LIMIT_FAILED;
        private static bool IS_SIMULATOR_FASMO06_INQUIRY_FAILED;

        private static string AccountType = "Account";
        private static string CardType = "Card";

        private static string NOTIFICATION_TITLE = "VietCredit Thông báo";
        private static string Fasmo06ApprovedProcessSucceedMessage;
        private static string Fasmo06SendBackProcessMessage;
        private static string Fasmo06RejectProcessMessage;

        private static string NOTIFICATION_TYPE = "Disbursement";

        static Fasmo06Business()
        {
            ProcessingCode = PluginSetting.Get(PluginSettingEnum.DisbursementReversalProcessingCode);
            ActionCode = PluginSetting.Get(PluginSettingEnum.DisbursementReversalActionCode);
            FunctionCode = PluginSetting.Get(PluginSettingEnum.DisbursementReversalFunctionCode);

            IS_SIMULATOR_FASMO06 = PluginSetting.Get<bool>(PluginSettingEnum.IsSimulatorFasmo06);
            IS_SIMULATOR_FASMO06_HOLD_LIMIT_FAILED = PluginSetting.Get<bool>(PluginSettingEnum.IsSimulatorFasmo06_HoldLimitFailed);
            IS_SIMULATOR_FASMO06_INQUIRY_FAILED = PluginSetting.Get<bool>(PluginSettingEnum.IsSimulatorFasmo06_InquiryFailed);

            Fasmo06ApprovedProcessSucceedMessage = PluginSetting.Get(PluginSettingEnum.Fasmo06ApprovedProcessSucceedMessage);
            Fasmo06SendBackProcessMessage = PluginSetting.Get(PluginSettingEnum.Fasmo06SendBackProcessMessage);
            Fasmo06RejectProcessMessage = PluginSetting.Get(PluginSettingEnum.Fasmo06RejectProcessMessage);
        }

        private static void CreateAsyncTask(string requestID, string functionName, ThreadStart thread)
        {
            TaskData registerTask = new TaskData(requestID, functionName, thread);
            TaskController.Enqueue(registerTask);
        }

        private static string GenerateTraceDatetime()
        {
            return DateTime.Now.AddMinutes(1).ToString("s");
        }

        private static bool SendNotification(string requestID, NotificationRequestData notification)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.PhoneNumber, notification.PhoneNumber);
            if (notification.Payload != null)
            {
                data.Add(PluginFieldEnum.Payload, notification.Payload);
            }
            data.Add(PluginFieldEnum.Title, notification.Title);
            data.Add(PluginFieldEnum.Content, notification.Content);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CustomerNotify;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        private static TicketData GetTicketByTicketGUID(string requestID, string ticketGUID)
        {
            try
            {
                TicketData ticket = new TicketContext().GetTicketByTicketGUID(ticketGUID);

                if (ticket == null)
                {
                    LogController.LogTrace(requestID, new
                    {
                        ticketGUID,
                    }, ContentEnum.JSON, "GetTicketByTicketGUID not found");
                }

                return ticket;
            }
            catch (Exception ex)
            {
                LogController.LogError($"GetTicketByTicketGUID error: {ex}");
                return null;
            }
        }

        private static CustomerDisbursementData GetDisbursementByTicketGUID(string requestID, string ticketGUID)
        {
            try
            {
                CustomerDisbursementData rs = DisbursementContext.GetByTicketGUID(ticketGUID);

                if (rs == null)
                {
                    LogController.LogTrace(requestID, new
                    {
                        ticketGUID,
                    }, ContentEnum.JSON, "GetDisbursementByTicketGUID not found");
                }

                return rs;
            }
            catch (Exception ex)
            {
                LogController.LogError($"GetDisbursementByTicketGUID error: {ex}");
                return null;
            }
        }

        private static CustomerDisbursementData GetDisbursementByID(string requestID, int disbursementID)
        {
            try
            {
                CustomerDisbursementData rs = DisbursementContext.GetByDisbursementID(disbursementID);

                if (rs == null)
                {
                    LogController.LogTrace(requestID, new
                    {
                        disbursementID,
                    }, ContentEnum.JSON, "GetDisbursementByID not found");
                }

                return rs;
            }
            catch (Exception ex)
            {
                LogController.LogError($"GetDisbursementByID error: {ex}");
                return null;
            }
        }

        private static bool UpdateDisbursement(string requestID, CustomerDisbursementData disbursement)
        {
            try
            {
                bool resultUpdateDisbursement = DisbursementContext.UpdateCustomerDisbursement(disbursement);

                LogController.LogTrace(requestID, new
                {
                    disbursement,
                }, ContentEnum.JSON, $"UpdateDisbursement " + (resultUpdateDisbursement ? "succeed" : "failed"));

                return resultUpdateDisbursement;
            }
            catch (Exception ex)
            {
                LogController.LogError($"UpdateDisbursement error: {ex}");
                return false;
            }
        }

        private static bool UpdateTicket(string requestID, TicketData ticket)
        {
            try
            {
                bool resultUpdateTicket = new TicketContext().UpdateTicketStatus(ticket);

                LogController.LogTrace(requestID, new
                {
                    ticket,
                }, ContentEnum.JSON, $"UpdateTicket " + (resultUpdateTicket ? "succeed" : "failed"));

                return resultUpdateTicket;
            }
            catch (Exception ex)
            {
                LogController.LogError($"UpdateTicket error: {ex}");
                return false;
            }
        }

        // Call api hold limit
        private static bool HoldLimit(
            string requestID,
            string accountNumber,
            string datetime,
            string trace,
            decimal amount,
            out LendinggwBaseResponseData<LendinggwDisbursementTransferData> holdLimitResponse
        )
        {
            if (IS_SIMULATOR_FASMO06)
            {
                holdLimitResponse = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwDisbursementTransferData>>("{\"ResponseId\":\"5b603a87-79f2-4686-9f43-7f44dc59687e\",\"ResponseTime\":\"2022-05-20T15:04:08.2453248+07:00\",\"Success\":true,\"Code\":\"1\",\"Message\":\"Success\",\"Data\":{\"Status\":0,\"RefNum\":\"000001725986\",\"ErrorCode\":\"SUCCESS\",\"AuthId\":null,\"ErrorDesc\":null}}");
                return true;
            }
            if (IS_SIMULATOR_FASMO06_HOLD_LIMIT_FAILED)
            {
                holdLimitResponse = new LendinggwBaseResponseData<LendinggwDisbursementTransferData>
                {
                    Code = "500",
                    Success = false,
                    Message = "Hold limit failed"
                };
                return false;
            }

            LendinggwService lendinggwService = new LendinggwService(requestID);
            holdLimitResponse = lendinggwService.DisbursementTransfer(accountNumber, datetime, trace, amount);

            return holdLimitResponse.Success;
        }

        // Call api transfer money
        private static bool FundTransfer(
           string requestID,
           string bankAccount,
           string bankCode,
           string description,
           decimal amount,
           out LendinggwBaseResponseData<LendinggwFundTransferData> response)
        {
            if (IS_SIMULATOR_FASMO06)
            {
                response = new LendinggwBaseResponseData<LendinggwFundTransferData>
                {
                    Code = "1",
                    IsTimeOut = false,
                    Message = "success",
                    Data = new LendinggwFundTransferData
                    {
                        SettleDate = "0427",
                        RefRequestID = "VCRE20220427033838"
                    }
                };
                return true;
            }

            LendinggwService lendinggwService = new LendinggwService(requestID);
            response = lendinggwService.FundTransfer(
                accountNo: bankAccount,
                cardNo: "",
                bankCode: bankCode,
                amount: amount,
                description: description
                );

            return response.Success && LendinggwFundTransferData.IsSuccessCode(response.Code);
        }

        // Call api update complete to CMS
        private static bool CompleteDisbursement(
          string requestID,
          string accountNumber,
          string originalDatetime,
          string dateTime,
          string originalTrace,
          string trace,
          string refNum,
          decimal amount,
          out LendinggwBaseResponseData<LendinggwDisbursementCompletionData> response)
        {
            if (IS_SIMULATOR_FASMO06)
            {
                response = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwDisbursementCompletionData>>("{\"ResponseId\":\"38059f2c-71c4-44c4-bdb5-36c62cd6e560\",\"ResponseTime\":\"2022-05-20T14:49:21.7399742+07:00\",\"Success\":true,\"Code\":\"1\",\"Message\":\"Success\",32\"Data\":{\"Status\":0,\"RefNum\":\"000001725949\",\"ErrorCode\":\"SUCCESS\",\"AuthId\":null,\"ErrorDesc\":null}}");
                return true;
            }

            LendinggwService lendinggwService = new LendinggwService(requestID);
            response = lendinggwService.DisbursementCompletion(accountNumber,
                dateTime,
                originalDatetime,
                trace,
                originalTrace,
                refNum,
                amount);

            return response.Success;
        }

        // Call api unblock hold limit when process tranfer failed
        private static bool ReversalDisbursement(
          string requestID,
          string accountNumber,
          string dateTime,
          string processingCode,
          string actionCode,
          string functionCode,
          string trace,
          string refNum,
          decimal amount,
          out LendinggwBaseResponseData<LendinggwReversalDisbursementData> response)
        {
            if (IS_SIMULATOR_FASMO06)
            {
                string fakeResponse = "{\"ResponseId\":\"c2948f15-72c9-415b-8752-71466995ba7e\",\"ResponseTime\":\"2022-05-20T14:50:17.5521166+07:00\",\"Success\":true,\"Code\":\"1\",\"Message\":\"Success\",\"Data\":{\"Status\":0,\"RefNum\":\"000001725949\",\"ErrorCode\":\"SUCCESS\",\"AuthId\":null,\"ErrorDesc\":null}}";

                response = FunctionBase.Deserialize<LendinggwBaseResponseData<LendinggwReversalDisbursementData>>(fakeResponse);
                return response.Success;
            }

            LendinggwService lendinggwService = new LendinggwService(requestID);
            response = lendinggwService.ReversalDisbursement(
                accountNumber,
                dateTime,
                processingCode,
                trace,
                refNum,
                amount,
                actionCode,
                functionCode
            );

            return response.Success;
        }

        private static bool BVBInquiry(
            string requestID,
            string accountNumber,
            string bankCode,
            string bankAccountType,
            out LendinggwBaseResponseData<LendinggwBVBInquiryData> data)
        {
            if (IS_SIMULATOR_FASMO06_INQUIRY_FAILED)
            {
                data = new LendinggwBaseResponseData<LendinggwBVBInquiryData>
                {
                    Code = "500",
                    Success = false,
                    Message = "Inquiry failed"
                };
                return false;
            }

            string accountNo = bankAccountType == AccountType ? accountNumber : "";
            string cardNo = bankAccountType == CardType ? accountNumber : "";

            LendinggwService service = new LendinggwService(requestID);
            data = service.BVBInquiry(accountNo, cardNo, bankCode, "VC get info");

            return data.Success;
        }

        // Function handler after DVKH update ticket
        public static bool DisbursementTicketSyncReceiver(
                string requestID,
                string ticketGUID,
                string ticketNote,
                string ticketCRMStatus,
                out string disbursementTicketSyncReceiverMessage)
        {
            disbursementTicketSyncReceiverMessage = string.Empty;

            if (FunctionBase.IsNullOrWhiteSpace(ticketGUID, ticketCRMStatus))
            {
                disbursementTicketSyncReceiverMessage = "TicketGUID or OutCome is required!";
                return false;
            }

            // Check exist ticket in database
            TicketData ticket = GetTicketByTicketGUID(requestID, ticketGUID);
            if (ticket == null)
            {
                disbursementTicketSyncReceiverMessage = "Ticket not found!";
                return false;
            }

            // Check Outcome param is in list to resolve
            string requestStatus = CRMStatusEnum.GetStatus(ticketCRMStatus);
            bool isValidStatus = new[]
            {
                TicketStatusEnum.Done,
                TicketStatusEnum.SendBack,
                TicketStatusEnum.Failure,
                TicketStatusEnum.FailureAuto
            }
            .Contains(requestStatus);
            if (!isValidStatus)
            {
                disbursementTicketSyncReceiverMessage = "Status(outcome) of ticket is not in supported list!";
                return false;
            }

            CreateAsyncTask(requestID, "DisbursementTicketSyncHandler", () =>
            {
                DisbursementTicketSyncHandler(requestID, ticketGUID, requestStatus, ticketNote);
            });

            return true;
        }

        // Function routing to Handler after DVKH
        private static bool DisbursementTicketSyncHandler(
            string requestID,
            string ticketGUID,
            string ticketRequestStatus,
            string ticketNote)
        {
            try
            {
                RecordNewTicketStatusOnCalledBack(requestID, ticketGUID, ticketRequestStatus, ticketNote);

                bool validationResult = DisbursementTicketSyncValidation(requestID, ticketGUID, 0, out CustomerDisbursementData disbursement);
                if (!validationResult)
                {
                    return false;
                }

                disbursement.Notes = ticketNote ?? string.Empty;
                bool resultUpdateContract = false;
                switch (ticketRequestStatus)
                {
                    case TicketStatusEnum.Done:
                        bool resultQueryContract = EContractBusiness.QueryContract(requestID, disbursement.CIFNumber, out EContractData contract);
                        if (resultQueryContract)
                        {
                            resultUpdateContract = EContractBusiness.UpdateContract(requestID, disbursement.CIFNumber, ticketRequestStatus, ticketNote);
                            LogController.LogTrace(requestID, $"EContractBusiness.UpdateContract {resultUpdateContract} - with ticketRequestStatus {ticketRequestStatus}");
                        }
                        return resultUpdateContract;

                    case TicketStatusEnum.SendBack:
                        disbursement.Status = CustomerDisbursementStepEnum.SendBack;
                        disbursement.Notes = ticketNote ?? string.Empty;
                        return SendBackProcess(requestID, disbursement);

                    case TicketStatusEnum.Failure:
                    case TicketStatusEnum.FailureAuto:
                        disbursement.Notes = ticketNote ?? "Reject";
                        disbursement.Status = CustomerDisbursementStatusEnum.Reject;
                        resultUpdateContract = EContractBusiness.UpdateContract(requestID, disbursement.CIFNumber, ticketRequestStatus, ticketNote);
                        LogController.LogTrace(requestID, $"EContractBusiness.UpdateContract {resultUpdateContract} - with ticketRequestStatus {ticketRequestStatus}");
                        return RejectProcess(requestID, disbursement);

                    default:
                        return false;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError($"DisbursementTicketSyncHandler error {ex}");
                return false;
            }
        }

        public static bool ApprovedProcess(string requestID, CustomerDisbursementData disbursement, bool sendNotification)
        {
            bool approvedProcessResult;

            // Hold hạn mức của Account trên CMS
            approvedProcessResult = HoldLimitProcess(requestID, disbursement);
            LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Hold hạn mức của Account trên CMS {approvedProcessResult}");

            if (!approvedProcessResult)
            {
                CreateAsyncTask(requestID, "SyncTicketStatusForAllSystem", () =>
                {
                    SyncTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
                    SyncCRMTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
                });

                return false;
            }

            // Query account Bản Việt bank
            approvedProcessResult = InquiryProcess(requestID, disbursement);
            LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Query account Bản Việt bank {approvedProcessResult}");

            if (!approvedProcessResult)
            {
                CreateAsyncTask(requestID, "SyncTicketStatusForAllSystem", () =>
               {
                   bool reversalResult = ReversalProcess(requestID, disbursement);
                   LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Query account Bản Việt bank không thành công, gọi reversal {reversalResult}");

                   SyncTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
                   SyncCRMTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
               });

                return false;
            }

            // Gọi Funtransfer thực hiện chuyển khoản
            approvedProcessResult = FuntransferProcess(requestID, disbursement);
            LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Gọi Funtransfer thực hiện chuyển khoản {approvedProcessResult}");

            if (!approvedProcessResult && disbursement.IsFundTimeout)
            {
                CreateAsyncTask(requestID, "FundTransferTimeout", () =>
                {
                    SyncTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);

                    disbursement.StepAPI = CustomerDisbursementStepAPIEnum.FundTransferTimeOut;
                    UpdateDisbursement(requestID, disbursement);
                });

                LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, "Giao dịch ngân hàng timeout, vui lòng check logs");
                return false;
            }

            if (!approvedProcessResult)
            {
                CreateAsyncTask(requestID, "ReversalDisbursement", () =>
                {
                    bool reversalResult = ReversalProcess(requestID, disbursement);
                    LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Gọi Funtransfer thực hiện chuyển khoản không thành công, gọi reversal {reversalResult}");

                    SyncTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
                    SyncCRMTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Processing, out _, out _);
                });

                LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, "Giải ngân thất bại, vui lòng trigger lại tại CMS");
                return false;
            }

            // flow succeed 
            CreateAsyncTask(requestID, "CompleteDisbursement", () =>
            {
                bool completeResult = CompleteProcess(requestID, disbursement);
                LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"Gọi Funtransfer thực hiện chuyển khoản thành công, gọi CompleteProcess {completeResult}");

                if (sendNotification)
                {
                    NotificationRequestData notification = new NotificationRequestData();
                    notification.PhoneNumber = disbursement.CustomerPhone;
                    notification.Title = NOTIFICATION_TITLE;
                    notification.Content = Fasmo06ApprovedProcessSucceedMessage;

                    InsensitiveDictionary<object> payload = new InsensitiveDictionary<object>();
                    payload.Add("NotificationType", NOTIFICATION_TYPE);
                    notification.Payload = payload;

                    bool sendNotiResult = SendNotification(requestID, notification);
                    LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"SendNotification on Funtransfer succeed {sendNotiResult}");
                }

                SyncTicketStatus(requestID, disbursement.TicketGUID, CustomerDisbursementUpdateTicketStatusEnum.Approved, out _, out _);
            });

            return true;
        }

        private static bool SendBackProcess(string requestID, CustomerDisbursementData disbursement)
        {
            DisbursementContext.UpdateCustomerDisbursement(disbursement);

            NotificationRequestData notification = new NotificationRequestData();
            notification.PhoneNumber = disbursement.CustomerPhone;
            notification.Title = NOTIFICATION_TITLE;
            notification.Content = Fasmo06SendBackProcessMessage;

            InsensitiveDictionary<object> payload = new InsensitiveDictionary<object>();
            payload.Add("NotificationType", NOTIFICATION_TYPE);
            payload.Add("NotifyType", TicketStatusEnum.SendBack);
            notification.Payload = payload;

            bool sendNotiResult = SendNotification(requestID, notification);
            LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"SendNotification on SendBackProcess {sendNotiResult}");

            return sendNotiResult;
        }

        private static bool RejectProcess(string requestID, CustomerDisbursementData disbursement)
        {
            DisbursementContext.UpdateCustomerDisbursement(disbursement);

            NotificationRequestData notification = new NotificationRequestData();
            notification.PhoneNumber = disbursement.CustomerPhone;
            notification.Title = NOTIFICATION_TITLE;
            notification.Content = Fasmo06RejectProcessMessage;


            InsensitiveDictionary<object> payload = new InsensitiveDictionary<object>();
            payload.Add("NotificationType", NOTIFICATION_TYPE);
            notification.Payload = payload;

            bool sendNotiResult = SendNotification(requestID, notification);
            LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, $"SendNotification on RejectProcess {sendNotiResult}");

            return sendNotiResult;
        }

        // Record new Ticket(Note, CRMStatus, RequestStatus) states
        private static bool RecordNewTicketStatusOnCalledBack(
            string requestID,
            string ticketGUID,
            string ticketRequestStatus,
            string ticketNote)
        {
            TicketData ticket = GetTicketByTicketGUID(requestID, ticketGUID);
            if (ticket == null)
            {
                return false;
            }

            if (string.Equals(ticket.RequestStatus, ticketRequestStatus, StringComparison.OrdinalIgnoreCase))
            {
                LogController.LogTrace(requestID, new
                {
                    oldStatus = ticket.RequestStatus,
                    newStatus = ticketRequestStatus,
                }, ContentEnum.JSON, "Ticket has been updated in the past. Stop processing and do nothing.");
                return false;
            }

            ticket.Note = ticketNote;
            ticket.CRMStatus = TicketStatusEnum.GetCRMStatus(ticketRequestStatus);
            ticket.RequestStatus = ticketRequestStatus;

            return UpdateTicket(requestID, ticket);
        }

        // Check Disbursement is valid for updating
        public static bool DisbursementTicketSyncValidation(string requestID, string ticketGUID, int disbursementID, out CustomerDisbursementData disbursement)
        {
            disbursement = null;

            if (!FunctionBase.IsNullOrWhiteSpace(ticketGUID))
            {
                disbursement = GetDisbursementByTicketGUID(requestID, ticketGUID);
            }

            if (disbursementID != 0)

            {
                disbursement = GetDisbursementByID(requestID, disbursementID);
            }

            if (disbursement == null)
            {
                return false;
            }

            List<string> endStatus = new List<string>()
            {
                CustomerDisbursementStatusEnum.Approved,
                CustomerDisbursementStatusEnum.Reject
            };

            if (endStatus.Contains(disbursement.Status))
            {
                LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, "Ticket has been updated in the past. Stop processing and do nothing.");
                return false;
            }

            if (disbursement.DisbursementType != CustomerDisbursementTypeEnum.Normal)
            {
                LogController.LogTrace(requestID, string.Empty, ContentEnum.JSON, "Ticket not in allow update type");
                return false;
            }

            return true;
        }

        private static bool SyncTicketStatus(
            string requestID,
            string ticketGUID,
            string responseStatus,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = ResponseEnum.Success;
            responseMessage = "Update StatusDisbursementTicket succeed";

            TicketData ticket = GetTicketByTicketGUID(requestID, ticketGUID);
            if (ticket == null)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "Ticket not found!";
                return false;
            }
            ticket.ResponseStatus = responseStatus;

            bool result = UpdateTicket(requestID: requestID, ticket: ticket);
            if (!result)
            {
                responseCode = ResponseEnum.Error;
                responseMessage = "UpdateTicketResponseStatus failed";
                return false;
            }

            return true;
        }

        private static bool SyncCRMTicketStatus(
            string requestID,
            string ticketGUID,
            string responseStatus,
            out string responseCode,
            out string responseMessage)
        {
            if (responseStatus == CustomerDisbursementUpdateTicketStatusEnum.Processing)
            {
                responseStatus = CRMDisbursementTicketStatusEnum.WATTING_4_DISBURSE;
            }
            CRMResponseData CRMDisbursementResponse = new CRMService(requestID).UpdateStatusDisbursementTicket(ticketGUID, responseStatus);

            responseCode = CRMDisbursementResponse.ResponseCode;
            responseMessage = CRMDisbursementResponse.ResponseDescription;
            return CRMDisbursementResponse.ResponseCode == CRMResponseEnum.Success;
        }

        private static bool HoldLimitProcess(string requestID, CustomerDisbursementData disbursement)
        {
            disbursement.StepAPI = CustomerDisbursementStepAPIEnum.HoldCredit;
            disbursement.HoldDateTime = GenerateTraceDatetime();
            disbursement.HoldTraceID = FunctionBase.GetRandomNumber(6);

            bool resultHoldLimit = HoldLimit(
                requestID,
                disbursement.AccountNumber,
                disbursement.HoldDateTime,
                disbursement.HoldTraceID,
                disbursement.RequestCreditAmount,
                out var holdLimitResponse);

            // update disbursement record after call hold limit 
            disbursement.IsHoldCredit = holdLimitResponse.Success;
            disbursement.ErrorCode = holdLimitResponse.Code;
            disbursement.ErrorMsg = "Call api holdlimit with message: " + holdLimitResponse.Message;
            disbursement.Status = CustomerDisbursementStatusEnum.Processing;

            if (resultHoldLimit)
            {
                disbursement.HoldRefNum = holdLimitResponse.Data.RefNum;
            }

            UpdateDisbursement(requestID, disbursement);
            return resultHoldLimit;
        }

        private static bool InquiryProcess(string requestID, CustomerDisbursementData disbursement)
        {
            bool inquiryResult = BVBInquiry(
                requestID,
                disbursement.BankAccountNumber,
                disbursement.BankCode,
                AccountType,
                out _);

            disbursement.StepAPI = CustomerDisbursementStepAPIEnum.BVBInquiry;
            disbursement.ErrorCode = inquiryResult ? ResponseEnum.Success : ResponseEnum.Error;
            disbursement.ErrorMsg = inquiryResult ? "succeed" : "error";

            UpdateDisbursement(requestID: requestID, disbursement: disbursement);
            return inquiryResult;
        }

        private static bool ReversalProcess(string requestID, CustomerDisbursementData disbursement)
        {
            disbursement.StepAPI = CustomerDisbursementStepAPIEnum.ReversalDisbursement;
            disbursement.ReversalTraceID = disbursement.HoldTraceID;
            disbursement.ReversalDateTime = GenerateTraceDatetime();

            bool reversalDisbursement = ReversalDisbursement(
                 requestID,
                 disbursement.AccountNumber,
                 disbursement.HoldDateTime,
                 ProcessingCode,
                 ActionCode,
                 FunctionCode,
                 disbursement.HoldTraceID,
                 disbursement.HoldRefNum,
                 disbursement.RequestCreditAmount,
                 out LendinggwBaseResponseData<LendinggwReversalDisbursementData> reversalDisbursementResponse);

            disbursement.ErrorCode = reversalDisbursementResponse.Code;
            disbursement.ErrorMsg = "Call api ReversalDisbursement with message" + reversalDisbursementResponse.Message;
            disbursement.IsReversal = reversalDisbursement;

            if (reversalDisbursement)
            {
                disbursement.Status = CustomerDisbursementStatusEnum.Processing;
            }

            UpdateDisbursement(requestID: requestID, disbursement: disbursement);
            return reversalDisbursement;
        }

        private static bool CompleteProcess(string requestID, CustomerDisbursementData disbursement)
        {
            disbursement.StepAPI = CustomerDisbursementStepAPIEnum.CompleteDisbursement;
            disbursement.CompletionTraceID = FunctionBase.GetRandomNumber(6);
            disbursement.CompletionDateTime = GenerateTraceDatetime();

            bool completeDisbursement = CompleteDisbursement(
                requestID,
                disbursement.AccountNumber,
                disbursement.HoldDateTime,
                disbursement.CompletionDateTime,
                disbursement.HoldTraceID,
                disbursement.CompletionTraceID,
                disbursement.HoldRefNum,
                disbursement.RequestCreditAmount,
                out LendinggwBaseResponseData<LendinggwDisbursementCompletionData> completeDisbursementResponse);

            disbursement.ErrorCode = completeDisbursementResponse.Code;
            disbursement.ErrorMsg = "Call api CompleteDisbursement with result: " + completeDisbursementResponse.Message;
            disbursement.IsCompletion = completeDisbursement;

            if (completeDisbursement)
            {
                disbursement.Status = CustomerDisbursementStatusEnum.Approved;
            }

            UpdateDisbursement(requestID: requestID, disbursement: disbursement);
            return completeDisbursement;
        }

        private static bool FuntransferProcess(string requestID, CustomerDisbursementData disbursement)
        {
            bool fundTransfer = FundTransfer(
                requestID,
                disbursement.BankAccountNumber,
                disbursement.BankCode,
                $"VietCredit giai ngan FASMO {disbursement.AccountNumber}", //TODO edit ft description 
                disbursement.RequestCreditAmount,
                out LendinggwBaseResponseData<LendinggwFundTransferData> fundTransferResponse);

            disbursement.StepAPI = CustomerDisbursementStepAPIEnum.FundTransfer;
            disbursement.IsFundTransfer = fundTransfer;
            disbursement.IsFundTimeout = fundTransferResponse.IsTimeOut || LendinggwFundTransferData.IsTimeoutCode(fundTransferResponse.Code);
            disbursement.ErrorCode = fundTransferResponse.Code;
            disbursement.ErrorMsg = $"Call api funtransfer with message: {fundTransferResponse.Message}";

            if (fundTransfer)
            {
                disbursement.FundSettleDate = fundTransferResponse.Data.SettleDate;
                disbursement.FundRefRequestID = fundTransferResponse.Data.RefRequestID;
            }

            UpdateDisbursement(requestID: requestID, disbursement: disbursement);
            return fundTransfer;
        }

        public static bool GetAccountName(
            string requestID,
            string accountNo,
            string bankCode,
            out LendinggwBaseResponseData<LendinggwBVBInquiryData> data
        )
        {
            data = null;
            if (FunctionBase.IsNullOrWhiteSpace(bankCode, accountNo))
            {
                return false;
            }

            LendinggwService service = new LendinggwService(requestID);
            data = service.BVBInquiry(accountNo, null, bankCode, "VC get info");

            return data.Success;
        }
    }
}
