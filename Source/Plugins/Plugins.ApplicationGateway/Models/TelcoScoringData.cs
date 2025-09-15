using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class TSCheckMnpRequest
    {
        public string PhoneNumber { get; set; }
        public string AccountQuery { get; set; }
    }

    public class TSCheckMnpResponse
    {
        public string Status { get; set; }
        public string ResultId { get; set; }
        public string Telco { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
    }

    public class TSSendOTPRequest
    {
        public string PhoneNumber { get; set; }
        public string Telco { get; set; }
        public string AccountQuery { get; set; }
    }

    public class TSSendOTPResponse
    {
        public string Status { get; set; }
        public string ResultId { get; set; }
        public string Telco { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
    }

    public class TSVerifyOTPRequest
    {
        public string PhoneNumber { get; set; }
        public string Telco { get; set; }
        public string AccountQuery { get; set; }
        public string OTP { get; set; }
    }

    public class TSVerifyOTPResponse
    {
        public string Status { get; set; }
        public string ResultId { get; set; }
        public string Telco { get; set; }
        public string ExpireTime { get; set; }
        public string AvailableProduct { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
    }

    public class TSGetCreditScoreRequest
    {
        public string PhoneNumber { get; set; }
        public string IDCard { get; set; }
        public string FullName { get; set; }
        public string ApplicationNumber { get; set; }
        public string ScoreVersion { get; set; }
        public string AccountQuery { get; set; }
    }

    public class TSGetFraudScoreRequest
    {
        public string PhoneNumber { get; set; }
        public string IDCard { get; set; }
        public string FullName { get; set; }
        public string ApplicationNumber { get; set; }
        public string FrequentContacts { get; set; }
        public string AccountQuery { get; set; }
    }

    public class TSGetCreditFraudScoreResponse
    {
        public string Status { get; set; }
        public string ResultId { get; set; }
        public string Telco { get; set; }
        public string Score { get; set; }
        public string Level { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorDescription { get; set; }
    }

}
