using System.Collections.Generic;

namespace Plugins.CMSGateway.Models
{
    public class PaymentPlanRequest
    {
        public bool IsRetry { get; set; }
        public bool IsDpp { get; set; }
        public string OrderId { get; set; }
        public string AccountNumber { get; set; }
        public string RequestId { get; set; }
        public List<Order> OrderInfo { get; set; }
    }

    public class Order
    {
        public string SubOrderId { get; set; }
        public int Amount { get; set; }
        public byte Tenor { get; set; }
        public string DppId { get; set; }
    }

    public class DppInfo
    {
        public string DppId { get; set; }
        public int DppAmount { get; set; }
        public List<Debt> Actions { get; set; }
    }

    public class Debt
    {
        public string DebtId { get; set; }
        public int Amount { get; set; }
        public byte Tenor { get; set; }
        public ActionEnum Action { get; set; }
    }

    public enum ActionEnum
    {
        CDA,
        RePayment,
        DppNew
    }
}