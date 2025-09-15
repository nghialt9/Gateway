using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class CredoLabGetTokenResponseData
    {
        public string expires { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public string token_type { get; set; }
        public string issued { get; set; }

        public static implicit operator CredoLabGetTokenResponseData(string v)
        {
            throw new NotImplementedException();
        }
    }
}