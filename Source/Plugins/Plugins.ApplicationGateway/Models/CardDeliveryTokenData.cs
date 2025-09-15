using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class CardDeliveryTokenData
    {

        public int ClientID { get; set; }

        public string Token { get; set; }

        public bool IsError { get; set; }

        public static implicit operator CardDeliveryTokenData(string v)
        {
            throw new NotImplementedException();
        }
    }
}