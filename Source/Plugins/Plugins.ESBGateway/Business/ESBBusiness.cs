using System.Collections.Generic;
using System.Threading;

using Plugins.ESBGateway.Enums;
using Plugins.ESBGateway.Models;
using Plugins.ESBGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Global;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.ESBGateway.Business
{
    public static class ESBBusiness
    {
        public static bool SendNotification(NotificationRequestData notificationRequest)
        {
            string function;

            NotificationData notification = new NotificationData();
            notification.MessageType = MessageTypeEnum.Notification;
            notification.PhoneNumber = notificationRequest.PhoneNumber;
            notification.To = notificationRequest.PhoneNumber;
            notification.Title = notificationRequest.Title;
            notification.Content = notificationRequest.Content;

            switch (notificationRequest.NotificationType)
            {
                case NotificationTypeEnum.SMS:
                    function = FunctionAPIEnum.SmsNotify;
                    break;

                case NotificationTypeEnum.Email:

                    // Convert Phone to Email
                    if (FunctionBase.IsInvalidPhoneNumber(notificationRequest.PhoneNumber) == false)
                    {
                        CMSBusiness.GetCustomerByPhoneNumber(
                            notificationRequest.RequestID,
                            notificationRequest.PhoneNumber,
                            out CustomerData customer);

                        if (customer == null ||
                            string.IsNullOrWhiteSpace(customer.Email))
                        {
                            LogController.LogTrace(notificationRequest.RequestID, "Customer Primary Email invalid.");
                            return false;
                        }

                        notification.To = customer.Email;
                    }

                    function = FunctionAPIEnum.EmailNotify;
                    break;

                default:
                    function = FunctionAPIEnum.CustomerNotify;

                    LogController.LogTrace(notificationRequest.RequestID, "Get device from Cache");
                    DeviceReadOnlyCacheData deviceInfo = GetDevice(notificationRequest.PhoneNumber);

                    InsensitiveDictionary<object> payload = notificationRequest.Payload;
                    int notifyType = payload.GetValue<int>(PayloadFieldEnum.NotifyType);
                    switch (notifyType)
                    {
                        // Without history cause of OTP message
                        case SavisNotificationTypeEnum.RequestSign:
                            notification.NotificationType = MessageTypeEnum.SmartOTP;
                            payload.Add(PayloadFieldEnum.NotificationType, MessageTypeEnum.SmartOTP);
                            break;

                        case SavisNotificationTypeEnum.ConfirmSign:
                        case SavisNotificationTypeEnum.Done:

                            string cifNumber = deviceInfo?.CIFNumber;
                            if (string.IsNullOrWhiteSpace(cifNumber))
                            {
                                CMSBusiness.GetCIFNumber(
                                    notificationRequest.RequestID, notificationRequest.PhoneNumber,
                                    out cifNumber);
                            }

                            Thread.Sleep(5000);
                            bool result = EContractBusiness.
                                QueryContract(notificationRequest.RequestID, cifNumber, out EContractData eContract);

                            if (result)
                            {
                                EContractCustomerData customerData = EContractBusiness.GetCustomerByCifNumber(cifNumber);

                                // Econtract Disbursement
                                if (eContract.LoanType == LoanTypeEnum.FASMO06_DISBURSEMENT)
                                {
                                    if (notifyType == SavisNotificationTypeEnum.Done)
                                    {
                                        var resultApprove = CRMBusiness.TicketDisbursementApprove(notificationRequest.RequestID, eContract.DisbursementID.ToString());
                                        if (!resultApprove) { return false; }
                                    }
                                    else { return true; }
                                }

                                //Check VNPAY/VAPP
                                int? source = LoanApplicationContext.QueryLoanApplication(customerData?.ApplicationNumber);
                                LogController.LogTrace(notificationRequest.RequestID, "Get the source column in the loan application.");

                                if (source.HasValue && source.Value == LoanApplicationEnum.SourceVnpay)
                                {
                                    LogController.LogTrace(notificationRequest.RequestID, "Push notification to Vnpay.");
                                    bool pushNotify = PushNotificationVnpay(notificationRequest.PhoneNumber, notificationRequest.Content);
                                    if (pushNotify)
                                    {
                                        LogController.LogTrace(notificationRequest.RequestID, "Push notification to Vnpay successfully.");
                                    }

                                    return pushNotify;
                                }
                                payload.Add(PayloadFieldEnum.Step, eContract.Step);
                                payload.Add(PayloadFieldEnum.NextStep, eContract.NextStep);
                                payload.Add(PayloadFieldEnum.StepDescription, eContract.StepDescription);
                                payload.Add(PayloadFieldEnum.EContractFilePreview, eContract.EContractFilePreview);
                                payload.Add(PayloadFieldEnum.EContractImagePreview, eContract.EContractImagePreview);
                            }

                            break;
                    }

                    notification.DeviceID = deviceInfo?.DeviceId;
                    notification.Payload = payload;

                    break;
            }

            RequestData request = new RequestData();
            request.RequestID = notificationRequest.RequestID;
            request.Function = function;
            request.Data = FunctionBase.Serialize(notification);
            request.RequestDateTime = FunctionBase.GetCurrentDateTime();

            ResponseData responseInfo = CoreBusiness.Execute(request);
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool PushNotificationSMS(List<PushNotificationSMSRequestData> datas)
        {
            datas.ForEach(data =>
            {
                NotificationData notification = UserAccountContext.GetFirebaseTokens(data);

                if (notification != null)
                {
                    string function = FunctionAPIEnum.AppNotify;
                    notification.To = notification.Token;
                    if (notification.IsSMS)
                    {
                        function = FunctionAPIEnum.SmsNotify;
                        notification.To = notification.PhoneNumber;
                        notification.Content = FunctionBase.RemoveUnicode(notification.Content);
                    }

                    RequestData request = new RequestData();
                    request.RequestID = FunctionBase.GetGUID();
                    request.Function = function;
                    request.Data = FunctionBase.Serialize(notification);
                    request.RequestDateTime = FunctionBase.GetCurrentDateTime();

                    ResponseData responseInfo = CoreBusiness.Execute(request);
                }

                Thread.Sleep(200);
            });

            return true;
        }

        public static bool PushNotificationVnpay(string phoneNumber, string content)
        {
            Dictionary<string, string> request = new Dictionary<string, string>();
            request.Add(PluginFieldEnum.PhoneNumber, phoneNumber);
            request.Add(PluginFieldEnum.Content, content);
            request.Add(PluginFieldEnum.Type, "DoActiveCard");

            RequestData requestInfo = new RequestData();
            requestInfo.Function = FunctionAPIEnum.VnpayNotify;
            requestInfo.Data = FunctionBase.Serialize(request);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            return result;
        }

        private static DeviceReadOnlyCacheData GetDevice(string phoneNumber)
        {
            return CacheBase.Receive<DeviceReadOnlyCacheData>(phoneNumber);
        }
    }
}