using System.ServiceModel.Channels;
using System.Xml;

namespace ServiceGateway.Core.Extension
{
    public class SoapSecurityHeader : MessageHeader
    {
        private readonly string Password, Username;

        public SoapSecurityHeader(string username, string password)
        {
            Password = password;
            Username = username;
        }
        public override string Name => "Security";

        public override string Namespace => "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";

        protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
        {
            writer.WriteStartElement("wsse", "UsernameToken", Namespace);
            // Username
            writer.WriteStartElement("wsse", "Username", Namespace);
            writer.WriteValue(Username);
            writer.WriteEndElement();
            // Password
            writer.WriteStartElement("wsse", "Password", Namespace);
            writer.WriteAttributeString("Type", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText");
            writer.WriteValue(Password);
            writer.WriteEndElement();
        }
    }
}