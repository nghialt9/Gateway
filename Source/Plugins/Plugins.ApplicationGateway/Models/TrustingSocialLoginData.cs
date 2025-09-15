using System;
using System.Globalization;
using System.Runtime.Serialization;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Models
{
    [DataContract]
    public class TrustingSocialLoginData
    {
        [DataMember(Name = "verdict")]
        public string Verdict { get; set; }

        [DataMember(Name = "message")]
        public string Message { get; set; }

        [DataMember(Name = "time")]
        public string Time { get; set; }

        [DataMember(Name = "data")]
        public TrustingSocialTokenData Data { get; set; }

        private bool IsHasExpireDate;
        private DateTime LocalExpireDateTime;

        [IgnoreDataMember]
        public DateTime ExpireDateTime
        {
            get
            {
                if (IsHasExpireDate == false)
                {
                    IsHasExpireDate = DateTime.TryParseExact(
                        Time,
                        PatternEnum.DateTimeUniversal,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime result);

                    LocalExpireDateTime = IsHasExpireDate ? result.AddHours(20) : DateTime.MinValue;
                }

                return LocalExpireDateTime;
            }
        }
    }

    [DataContract]
    public class TrustingSocialTokenData
    {
        [DataMember(Name = "access_token")]
        public string AccessToken { get; set; }
    }
}