using System;

namespace Plugins.CreditVerificationGateway.Models.ResponseModels
{
    public class InternalDebtGroupCheckResponseData
    {
        public string Aging { get; set; }
        public string OverDueDate { get; set; }
    }
}
