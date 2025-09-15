using ServiceGateway.Library.Global;
using ServiceGateway.Model.Models;

using ServiceStack;
using ServiceStack.Web;

namespace ServiceGateway.Core.Filter
{
    /// <summary>
    ///     Basic Request
    /// </summary>
    /// <seealso cref="ServiceStack.RequestFilterAttribute" />
    public abstract class BasicRequestFilter : RequestFilterAttribute
    {
        /// <summary>
        /// Determines whether the specified request is from message queue.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if the specified request is from message queue; otherwise, <c>false</c>.
        /// </returns>
        protected static bool IsMessageQueue(IRequest request)
        {
            return request.RequestAttributes.Equals(RequestAttributes.LocalSubnet | RequestAttributes.MessageQueue);
        }

        /// <summary>
        /// Ends the request.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="responseInfo">The response information.</param>
        /// <param name="contentType">Type of the content.</param>
        public static void EndRequest(IResponse response, ResponseData responseInfo, string contentType)
        {
            ResponseSignatureFilter.Execute(response, responseInfo);
            response.AddHeader(HttpHeaders.AllowOrigin, "*");
            response.AddHeader(HttpHeaders.ContentType, $"{contentType};charset=utf-8");

            // Response Method
            if (IsMessageQueue(response.Request))
            {
                response.Dto = responseInfo;
            }
            else
            {
                response.Write(FunctionBase.Serialize(responseInfo, contentType));
            }

            response.EndRequest();
        }
    }
}