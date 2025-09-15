using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CRMGateway.Models
{
    class CRMFaceVerifyData
    {
        public string Result { get; set; }
        public double ScoreConfident { get; set; }
        public int ScorePercent { get; set; }
    }
}
