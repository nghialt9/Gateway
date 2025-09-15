using System.Collections.Generic;
using System.Linq;

namespace Plugins.EContractGateway.Enum
{
    internal class LoanTypeEnum
    {
        public const string FASMO06 = "FASMO06";
        public const string FASMO06_DISBURSEMENT = "FASMO06_DISBURSEMENT";

        public bool IsLoanFasmo06(string loanType)
        {
            return ListLoanFasmo06().Any(item => item == loanType);
        }

        private IEnumerable<string> ListLoanFasmo06()
        {
            yield return FASMO06;
            yield return FASMO06_DISBURSEMENT;
        }
    }
}
