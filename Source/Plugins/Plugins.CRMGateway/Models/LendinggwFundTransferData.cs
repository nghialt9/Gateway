using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Plugins.CRMGateway.Models
{
    [DataContract]
    public class LendinggwFundTransferData
    {
        [DataMember]
        public string SettleDate { get; set; }

        [DataMember]
        public string RefRequestID { get; set; }

        public static bool IsTimeoutCode(string code)
        {
            return TimeoutCode().Any(a => a == code);
        }

        public static bool IsSuccessCode(string code)
        {
            return code == SuccessCode();
        }

        public static string SuccessCode()
        {
            return "1";
        }

        //TODO : confirm timeout code
        public static IEnumerable<string> TimeoutCode()
        {
            yield return "0";
            yield return "68";
            yield return "97";
            yield return "999";
            yield return "1000";
            yield return "1001";
            yield return "1002";
            yield return "1003";
            yield return "1004";
            yield return "1005";
        }
    }
}
