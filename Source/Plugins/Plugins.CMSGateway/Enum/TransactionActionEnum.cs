using System.Collections.Generic;

namespace Plugins.CMSGateway.Enum
{
    public class TransactionActionEnum
    {
        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { TransactionTypeEnum.Deposit, "Deposit" },
            { TransactionTypeEnum.Withdraw, "Withdraw" },
            { TransactionTypeEnum.BalanceInquiry, "Inquiry" },

            { TransactionStatusEnum.New, "Khởi tạo" },
            { TransactionStatusEnum.Paid, "Hoàn thành" },
            { TransactionStatusEnum.Active, "Đang hoạt động" },
            { TransactionStatusEnum.Canceled, "Đã hủy" }
        };

        public static string GetDescription(string transactionType)
        {
            return DescriptionDictionary.ContainsKey(transactionType)
                ? DescriptionDictionary[transactionType]
                : string.Empty;
        }
    }
}