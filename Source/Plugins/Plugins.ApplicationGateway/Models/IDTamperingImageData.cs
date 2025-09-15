using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Models
{
    public class IDTamperingImageData
    {
        public string FileName { get; set; }
        public string ParameterKey { get; }
        public byte[] Content { get; set; }

        public IDTamperingImageData(byte[] content, string parameterKey, string fileName)
        {
            Content = content;
            ParameterKey = parameterKey;
            FileName = fileName;
        }
    }
}
