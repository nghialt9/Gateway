namespace Plugins.PaymentGateway.Enum
{
    internal static class TransactionResponseEnum
    {
        public const string Success = "00";
        public const string InvalidOutStanding = "600";
        public const string InvalidOutMoney = "601";
        public const string InvalidTransactionAmount = "602";
        public const string InvalidLimit = "603";
        public const string InvalidTransactionTimes = "604";
        public const string InvalidTransactionsInHour = "605";
        public const string DuplicateTransaction = "606";
        public const string NotFoundTransaction = "607";
        public const string CompleteTransaction = "608";
        public const string WrongTransactionAmount = "609";
        public const string TooManyPendingTransactions = "610";
        public const string PaymentChannelMaintenance = "611";
        public const string NotFoundAccountNumber = "612";
    }
}