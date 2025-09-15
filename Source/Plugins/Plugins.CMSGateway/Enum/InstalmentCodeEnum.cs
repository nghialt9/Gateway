using System.Collections.Generic;

namespace Plugins.CMSGateway.Enum
{
    internal static class InstalmentCodeEnum
    {
        public const string DupTransactionRef = "600";
        public const string DupTransactionId = "601";
        public const string DupInvoiceID = "602";
        public const string InvalidTransactionRef = "603";
        public const string InvalidAmountTerms = "604";
        public const string InvalidFirstInvoice = "605";
        public const string InvalidTransactionAmount = "606";
        public const string InvalidTotalAmountDue = "607";
        public const string InvalidObject = "608";
        public const string InvalidInvoiceID = "609";
        public const string DupOrderId = "700";
        public const string DupSubOrderId = "701";
        public const string InvalidAccount = "702";
        public const string DupRequestId = "703";

        public const string OperationTypeCDA = "CDA";
        public const string OperationTypeDPP = "DPP";

        private static readonly Dictionary<string, string> DescriptionDictionary = new Dictionary<string, string>
        {
            { DupTransactionRef, "TransactionRef Duplicate" },
            { DupTransactionId, "TransactionId Duplicate" },
            { DupInvoiceID, "InvoiceID Duplicate" },
            { InvalidTransactionRef, "TransactionRef must be 24 characters long and start with yyMMdd" },
            { InvalidAmountTerms, "{0} must be greater than 0" },
            { InvalidFirstInvoice, "FirstInvoice must be ddMMyyyy" },
            { InvalidTransactionAmount, "Amount does not match the total of TransactionAmount" },
            { InvalidTotalAmountDue, "Amount does not match the total of TotalAmountDue" },
            { InvalidObject, "Either {0} must be provided" },
            { InvalidInvoiceID, "Invalid InvoiceID" },
            { DupOrderId, "OrderId Duplicate" },
            { DupSubOrderId, "Request SubOrderId Duplicate" },
            { DupRequestId, "Request RequestId Duplicate" },
            { InvalidAccount, "Request AccountNumber Invalid" }
        };

        public static string GetDescription(string transactionType)
        {
            return DescriptionDictionary.ContainsKey(transactionType)
                ? DescriptionDictionary[transactionType]
                : "";
        }
    }
}