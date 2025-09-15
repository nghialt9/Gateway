using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class RPAResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public bool Data { get; set; }
    }
}
