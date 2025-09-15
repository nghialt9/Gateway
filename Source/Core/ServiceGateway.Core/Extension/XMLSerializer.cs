using ServiceGateway.Library.Global;
using ServiceStack.Web;

namespace ServiceGateway.Core.Extension
{
    public static class XMLSerializer
    {
        public static void SerializeToString(IRequest request, object content, IResponse response)
        {
            response.Write(FunctionBase.SerializeToXML(content));
        }
    }
}