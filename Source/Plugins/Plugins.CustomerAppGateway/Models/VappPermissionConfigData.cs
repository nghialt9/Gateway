using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    class VappPermissionConfigData
    {
        public int Id { get; set; }
        public string AcceptType { get; set; }
        public string Title { get; set; }
        public string TermConditionContent { get; set; }
    }
}
