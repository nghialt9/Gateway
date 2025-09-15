using Plugins.PaymentGateway.Enum;
using Plugins.PaymentGateway.Models.Disbursement;
using ServiceGateway.Core.Models;
using System;
using System.Collections.Generic;

namespace Plugins.PaymentGateway.Models.DebtConversion
{
    public class DebtConversionProcessData : CacheData
    {
        public long Id { get; set; }
        public AccountInfo AccountInfo { get; set; }
        public DebtConversionEnum? ProcessName { get; set; }
        public string SubProcess { get; set; }
        public DebtConversionProcessStatusEnum ProcessStatus { get; set; }
        public bool IsDoDisbursement { get; set; }
        public DebtConversionTypeEnum Type { get; set; }
        public DateTime ExecuteAt { get; set; }
        public int RetryTime { get; set; }
        public DisbursementTransferRequest DisbursementTransfer { get; set; }
    }

    public class DebtConversionConfig : CacheData
    {
        public bool IsDisabled { get; set; }
        public bool IsDisableSchedule { get; set; }
        public int ProductId { get; set; }
        public string CardType { get; set; }
        public decimal MinOverDraft { get; set; }
        public string MerchantId { get; set; }
        public string TerminalId { get; set; }
        public int RetryTime { get; set; }
        public int SleepFuncSecond { get; set; }
        public int SleepODSSecond { get; set; }
        public int MinutesCycleSchedule { get; set; }
        public DebtConversionEnum[] ProcessArray { get; set; }
        public Dictionary<long, string> ProcessingAccount { get; set; } = new Dictionary<long, string>();

    }

}
