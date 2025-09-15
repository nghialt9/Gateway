using System.Collections.Generic;

namespace Plugins.EContractGateway.Enum
{
    /// <summary>
    ///     Document state, response from Savis
    /// </summary>
    public static class DocumentStateEnum
    {
        public const string WaitForCustomerSign = "VC_CHOKH_KY";
        public const string WaitForAppraisal = "VC_CHOTHAMDINH";
        public const string WaitForCompanySign = "VC_CHOVIETCREDIT";

        public static readonly Dictionary<string, string> StateDictionary = new Dictionary<string, string>
        {
            { WaitForCustomerSign, "Chờ khách hàng ký" },
            { WaitForAppraisal, "Chờ trung tâm thẩm định duyệt" },
            { WaitForCompanySign, "Chờ đại diện VietCredit ký" }
        };

        /// <summary>
        ///     Get state description
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public static string GetDescription(this string state)
        {
            if (string.IsNullOrWhiteSpace(state))
            {
                return string.Empty;
            }

            return StateDictionary.TryGetValue(state, out string value) ? value : string.Empty;
        }
    }
}