using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class RPAGetTokenResponseData
    {
        public int expires_in { get; set; }
        public string access_token { get; set; }
        public int refresh_expires_in { get; set; }
        public string refresh_token { get; set; }
        public int not_before_policy { get; set; }
        public string token_type { get; set; }
        public string session_state { get; set; }
        public string scope { get; set; }

        public static implicit operator RPAGetTokenResponseData(string v)
        {
            throw new NotImplementedException();
        }
    }
}