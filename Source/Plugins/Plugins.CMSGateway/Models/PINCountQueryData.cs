using System;
using System.Runtime.Serialization;

namespace Plugins.CMSGateway.Models
{
    public class PINCountQueryData
    {
        public string CardID { get; set; }
        public string CardHolderName{ get; set; }
        public int MaxPINCount { get; set; }
        public int PINAttemptedCount { get; set; }
        public string CardStatus { get; set; }
        public int MemNumber { get; set; }
    }
}