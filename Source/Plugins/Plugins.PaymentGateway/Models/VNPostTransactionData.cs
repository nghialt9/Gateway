using System;
using System.Globalization;

using Plugins.PaymentGateway.Attributes;
using Plugins.PaymentGateway.Business;

using ServiceGateway.Model.Enum;

namespace Plugins.PaymentGateway.Models
{
    public class VNPostTransactionData
    {
        [FieldIndex(0, 8)]
        public int RecordNumber { get; set; }

        [FieldIndex(8, 8)]
        public string DateTransaction { get; set; }

        [FieldIndex(16, 6)]
        public string TransactionTime { get; set; }

        [FieldIndex(22, 12)]
        public string TransactionRefNo { get; set; }

        [FieldIndex(40, 1)]
        public string PaymentMode { get; set; }

        [FieldIndex(41, 11)]
        public decimal PaymentAmount { get; set; }

        [FieldIndex(52, 32)]
        public string PayerID { get; set; }

        [FieldIndex(84, 200)]
        public string PayerName { get; set; }

        [FieldIndex(500, 200)]
        public string TransactionInfo { get; set; }

        [FieldIndex(700, 200)]
        public string AddInfo1 { get; set; }


        public string PartnerCode => VNPostBusiness.VendorID;

        public string AccountNumber => PayerID;
        public string CustomerName => PayerName;

        public string TransactionReference => TransactionRefNo;
        public decimal TransactionAmount => PaymentAmount;
        public decimal TransactionTotalAmount => PaymentAmount;


        public int TransactionDate => int.Parse(DateTransaction);
        public long TransactionDateTime => long.Parse(DateTransaction + TransactionTime);
        public string DateTimeOriginal
        {
            get
            {
                if (DateTime.TryParseExact((DateTransaction + TransactionTime),
                       PatternEnum.DateTime, CultureInfo.CurrentCulture, DateTimeStyles.None,
                       out DateTime dateTime) &&
                   dateTime != default)
                {
                    return dateTime.ToString(PatternEnum.DateTimeDisplay);
                }

                return string.Empty;
            }
        }

    }
}