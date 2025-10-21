using System.Collections.Generic;
using ServiceGateway.Model.Models;

namespace Plugins.PaymentGateway.Enum
{
    internal static class ResourceEnum
    {
        public const string English = "en";
        public const string Vietnamese = "vi";

        public const string InvalidOutStanding = "Khách hàng không có dư nợ";
        public const string InvalidOutMoney = "Khách hàng không có số dư";
        public const string InvalidTransactionAmount = "Số tiền thanh toán không được phép nhỏ hơn {0} hoặc không được vượt quá {1}";
        public const string InvalidLimit = "Số tiền thanh toán vượt hạn mức thẻ";
        public const string InvalidTransactionTimes = "Số lần thanh toán vượt quá quy định trong ngày";
        public const string InvalidTransactionsInHour = "Số lần thanh toán vượt quá {0} giao dịch trong {1} giờ";
        public const string DuplicateTransaction = "Hệ thống đã ghi nhận và đang xử lý giao dịch";
        public const string NotFoundTransaction = "Không tìm thấy giao dịch trong hệ thống";
        public const string CompleteTransaction = "Giao dịch đã được xứ lý";
        public const string WrongTransactionAmount = "Số tiền giao dịch không chính xác";
        public const string TooManyPendingTransactions = "Giao dịch trước đó của bạn đang chờ xác nhận, vui lòng hoàn tất hoặc thao tác lại sau {0} phút";
        public const string PaymentChannelMaintenance = "Kênh giao dịch đang bảo trì";
        public const string NotFoundAccountNumber = "Số tài khoản không tồn tại";

        public const string EnInvalidOutStanding = "Customer has no outstanding debt";
        public const string EnInvalidOutMoney = "Customer has no available balance";
        public const string EnInvalidTransactionAmount = "Payment amount must be between {0} and {1}";
        public const string EnInvalidLimit = "Payment amount exceeds card limit";
        public const string EnInvalidTransactionTimes = "Number of payments exceeds the daily limit";
        public const string EnInvalidTransactionsInHour = "Number of payments exceeds {0} in {1} hours";
        public const string EnDuplicateTransaction = "Duplicate transaction detected, it is already being processed";
        public const string EnNotFoundTransaction = "Transaction not found";
        public const string EnCompleteTransaction = "Transaction has already been processed";
        public const string EnWrongTransactionAmount = "Incorrect transaction amount";
        public const string EnTooManyPendingTransactions = "A previous transaction is pending, please complete it or try again in {0} minutes";
        public const string EnPaymentChannelMaintenance = "Payment channel is under maintenance.";
        public const string EnNotFoundAccountNumber = "AccountNumber not found";

        private static readonly Dictionary<string, ResourceLanguageData> DictDescription =
            new Dictionary<string, ResourceLanguageData>
        {
            {
                TransactionResponseEnum.InvalidOutStanding, new ResourceLanguageData()
                    .Add(English, EnInvalidOutStanding)
                    .Add(Vietnamese, InvalidOutStanding)
            },
            {
                TransactionResponseEnum.InvalidOutMoney, new ResourceLanguageData()
                    .Add(English, EnInvalidOutMoney)
                    .Add(Vietnamese, InvalidOutMoney)
            },
            {
                TransactionResponseEnum.InvalidTransactionAmount, new ResourceLanguageData()
                    .Add(English, EnInvalidTransactionAmount)
                    .Add(Vietnamese, InvalidTransactionAmount)
            },
            {
                TransactionResponseEnum.InvalidLimit, new ResourceLanguageData()
                    .Add(English, EnInvalidLimit)
                    .Add(Vietnamese, InvalidLimit)
            },
            {
                TransactionResponseEnum.InvalidTransactionTimes, new ResourceLanguageData()
                    .Add(English, EnInvalidTransactionTimes)
                    .Add(Vietnamese, InvalidTransactionTimes)
            },
            {
                TransactionResponseEnum.InvalidTransactionsInHour, new ResourceLanguageData()
                    .Add(English, EnInvalidTransactionsInHour)
                    .Add(Vietnamese, InvalidTransactionsInHour)
            },
            {
                TransactionResponseEnum.DuplicateTransaction, new ResourceLanguageData()
                    .Add(English, EnDuplicateTransaction)
                    .Add(Vietnamese, DuplicateTransaction)
            },
            {
                TransactionResponseEnum.NotFoundTransaction, new ResourceLanguageData()
                    .Add(English, EnNotFoundTransaction)
                    .Add(Vietnamese, NotFoundTransaction)
            },
            {
                TransactionResponseEnum.CompleteTransaction, new ResourceLanguageData()
                    .Add(English, EnCompleteTransaction)
                    .Add(Vietnamese, CompleteTransaction)
            },
            {
                TransactionResponseEnum.WrongTransactionAmount, new ResourceLanguageData()
                    .Add(English, EnWrongTransactionAmount)
                    .Add(Vietnamese, WrongTransactionAmount)
            },
            {
                TransactionResponseEnum.TooManyPendingTransactions, new ResourceLanguageData()
                    .Add(English, EnTooManyPendingTransactions)
                    .Add(Vietnamese, TooManyPendingTransactions)
            },
            {
                TransactionResponseEnum.PaymentChannelMaintenance, new ResourceLanguageData()
                    .Add(English, EnPaymentChannelMaintenance)
                    .Add(Vietnamese, PaymentChannelMaintenance)
            },
            {
                TransactionResponseEnum.NotFoundAccountNumber, new ResourceLanguageData()
                    .Add(English, EnNotFoundAccountNumber)
                    .Add(Vietnamese, NotFoundAccountNumber)
            }
        };


        public static string GetDescription(string responseCode, string cultureCode = null)
        {
            if (DictDescription.TryGetValue(responseCode, out ResourceLanguageData resource) == false)
            {
                return string.Empty;
            }

            cultureCode = string.IsNullOrWhiteSpace(cultureCode)
                ? Vietnamese
                : cultureCode;

            return resource.Get(cultureCode.ToLower());
        }
    }
}