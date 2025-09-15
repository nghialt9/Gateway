using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class LivenessCheckData
    {
        public bool ActivationRequest { get; set; }
        public bool ApplicationForm { get; set; }
        public bool CustomerUpdateInfo { get; set; }
        public int MaxCountVerifySelfie { get; set; }
    }
}
