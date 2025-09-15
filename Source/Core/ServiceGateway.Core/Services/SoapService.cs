using System;
using System.ServiceModel;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace ServiceGateway.Core.Services
{
    public abstract class SoapService : MasterService
    {
        protected SoapService(string requestID) : base(requestID)
        {
            BasicAuthentication = null;
            SignatureSalt = null;
        }

        protected bool IsLog = true;

        protected static T CreateChannel<T>(
            string serviceUrl, 
            BasicHttpSecurityMode securityMode = BasicHttpSecurityMode.Transport) where T : class
        {
            try
            {
                // Remove certificate validation
                RemoveServerCertificate();

                // Create connection
                BasicHttpBinding myBinding = new BasicHttpBinding(securityMode);
                myBinding.MaxReceivedMessageSize = 20000000;

                EndpointAddress myEndpoint = new EndpointAddress(serviceUrl);
                ChannelFactory<T> myChannelFactory = new ChannelFactory<T>(myBinding, myEndpoint);
                return myChannelFactory.CreateChannel();
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }

            return null;
        }

        protected void LogTrace(string message, string xml)
        {
            string content = FunctionBase.EncodeHtml(xml)
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
            LogController.LogTrace(RequestID, content, ContentEnum.Text, message);
        }
    }
}