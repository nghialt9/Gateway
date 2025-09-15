using System.Xml.Serialization;

namespace Plugins.ApplicationGateway.Models
{
    public class F1FaultData
    {
        [XmlRoot(ElementName = "rootTag", Namespace = "")]
        public class RootTag
        {
            [XmlElement(Namespace = "http://schema.base.ws.pro.finnone.nucleus.com")]
            public F1FaultDetail detail { get; set; }
        }

        public class F1FaultDetail
        {
            [XmlElement("applicationException")]
            public F1FaultDetailMessage applicationException { get; set; }
            [XmlElement("systemException")]
            public F1FaultDetailMessage systemException { get; set; }
        }

        public class F1FaultDetailMessage
        {
            [XmlElement]
            public string faultReason { get; set; }
            [XmlElement]
            public string faultMessage { get; set; }
        }
    }
}