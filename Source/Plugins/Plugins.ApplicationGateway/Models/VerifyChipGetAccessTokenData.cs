using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class VerifyChipGetAccessTokenData
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public List<string> scope { get; set; }
        public string tokenType { get; set; }
        public int expiresIn { get; set; }
        public int status { get; set; }
        public string message { get; set; }
    }
}