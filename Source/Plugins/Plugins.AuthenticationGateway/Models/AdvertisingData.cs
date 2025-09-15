using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.AuthenticationGateway.Models
{
    public class AdvertisingData
    {
        public string Username { get; set; }
        public string AdjustADID { get; set; }
        public string GoogleADID { get; set; }
        public string AppleADID { get; set; }
        public string AppleADIDBackup { get; set; }
    }
}
