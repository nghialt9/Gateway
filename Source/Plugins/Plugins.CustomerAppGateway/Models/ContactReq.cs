using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.CustomerAppGateway.Models
{
    public class ContactReq
    {
        public string CIFNumber { get; set; }

        public long DateTimeCreate { get; set; }

        public long DateTimeModify { get; set; }

        public string ContactIdentifier { get; set; }

        public string DisplayName { get; set; }

        public string GivenName { get; set; }

        public string MiddleName { get; set; }

        public string PrefixName { get; set; }

        public string SuffixName { get; set; }

        public string FamilyName { get; set; }

        public string CompanyName { get; set; }

        public string JobTitle { get; set; }
        public List<ContactPhone> Phones { get; set; }
    }
    public class ContactPhone
    {
        public string PhoneNumber { get; set; }

        public string PhoneType { get; set; }
    }
}
