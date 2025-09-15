using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using Environment = System.Environment;

namespace ServiceGateway.Core.Services
{
    /// <summary>
    /// The Core of Service.
    /// </summary>
    public abstract class MasterService : MasterController
    {
        /// <summary>
        /// Default timeout for all derived services.
        /// </summary>
        private static readonly int DefaultTimeout = ApplicationSetting.Get<int>(SettingEnum.ServiceTimeout);

        /// <summary>
        /// Default basic authentication for all derived services.
        /// Default value is <code>null</code>.
        /// </summary>
        private static readonly string DefaultBasicAuthentication = null;

        /// <summary>
        /// Default signature salt for all derived services.
        /// Default value is <code>null</code>.
        /// </summary>
        private static readonly string DefaultSignatureSalt = null;

        /// <summary>
        /// Timeout for each instance service.
        /// Default value is inherit from <see cref="DefaultTimeout"/>.
        /// </summary>
        protected int Timeout = DefaultTimeout;

        /// <summary>
        /// Basic authentication for each instance service.
        /// Default value is inherit from <see cref="DefaultBasicAuthentication"/>.
        /// </summary>
        protected string BasicAuthentication = DefaultBasicAuthentication;

        /// <summary>
        /// Signature salt for each instance service.
        /// Default value is inherit from <see cref="DefaultSignatureSalt"/>.
        /// </summary>
        protected string SignatureSalt = DefaultSignatureSalt;

        /// <summary>
        /// Enable/disable auto log message request/response when processing.
        /// Default value is <code>false</code>.
        /// </summary>
        protected bool IsLogMessage = false;

        /// <summary>
        /// The http web request. Use to share data between functions.
        /// </summary>
        private HttpWebRequest Request;

        /// <summary>
        /// The header of request. Allow to inject additional data to request header.
        /// </summary>
        protected Dictionary<string, string> Headers { get; } = new Dictionary<string, string>();

        /// <summary>
        /// The http status code.
        /// </summary>
        protected HttpStatusCode HttpStatusCode { get; private set; }

        protected string ResponseBody { get; private set; }


        /// <summary>
        /// The service constructor.
        /// </summary>
        /// <param name="requestID">The unique id for each request.</param>
        protected MasterService(string requestID) : base(requestID)
        {
        }


        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <param name="url">The destination url to post.</param>
        /// <param name="content">The data to post.</param>
        /// <param name="contentType">The data type to post. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to post. Default value is null, use contentType.</param>
        /// <returns>The response data as string</returns>
        protected string Post(
            string url,
            string content,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
        {
            // Initialize Post Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Accept = acceptType ?? contentType;
            Request.Method = HTTPMethodEnum.Post;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                LogRequest(content);
            }

            // Send Request
            using (StreamWriter streamWriter = new StreamWriter(Request.GetRequestStream()))
            {
                streamWriter.Write(content);
                streamWriter.Flush();
            }

            // Receive Response
            return GetResponse();
        }

        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <param name="url">The destination url to post.</param>
        /// <param name="content">The data to post.</param>
        /// <param name="contentType">The data type to post. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to post. Default value is null, use contentType.</param>
        /// <returns>The response data as string</returns>
        protected string Post(
            string url,
            string content,
            out Dictionary<string, string> responseHeaders,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
        {
            // Initialize Post Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Accept = acceptType ?? contentType;
            Request.Method = HTTPMethodEnum.Post;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                LogRequest(content);
            }

            // Send Request
            using (StreamWriter streamWriter = new StreamWriter(Request.GetRequestStream()))
            {
                streamWriter.Write(content);
                streamWriter.Flush();
            }

            // Receive Response
            return GetResponse(out responseHeaders);
        }

        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <param name="url">The destination url to post.</param>
        /// <param name="content">The binary data to post.</param>
        /// <param name="contentType">The data type to post. Default value is <code>application/octet-stream</code>.</param>
        /// <returns>The response data as string.</returns>
        protected string Post(
            string url,
            byte[] content,
            string contentType = ContentEnum.Binary)
        {
            // Initialize Post Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Method = HTTPMethodEnum.Post;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                LogRequest(content.Length.ToString());
            }

            // Send Request
            using (Stream streamWriter = Request.GetRequestStream())
            {
                streamWriter.Write(content, 0, content.Length);
                streamWriter.Flush();
            }

            // Receive Response
            return GetResponse();
        }

        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <typeparam name="T">The type of response object.</typeparam>
        /// <param name="url">The destination url to post.</param>
        /// <param name="content">The data to post.</param>
        /// <param name="contentType">The data type to post. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to post. Default value is null, use contentType.</param>
        /// <returns>The response data as <code>T</code>.</returns>
        protected T Post<T>(
            string url,
            string content,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
            where T : class
        {
            if (acceptType == null)
            {
                acceptType = contentType;
            }

            string response = Post(url, content, contentType, acceptType);
            return FunctionBase.Deserialize<T>(response, acceptType);
        }

        /// <summary>
        /// Execute a http POST request.
        /// </summary>
        /// <typeparam name="T">The type of response object.</typeparam>
        /// <param name="url">The destination url to post.</param>
        /// <param name="content">The data to post.</param>
        /// <param name="responseData">The response object.</param>
        /// <param name="contentType">The data type to post. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to post. Default value is null, use contentType.</param>
        /// <returns> Return the status of request.</returns>
        protected bool Post<T>(
            string url,
            string content,
            out T responseData,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
            where T : class
        {
            if (acceptType == null)
            {
                acceptType = contentType;
            }

            responseData = Post<T>(url, content, contentType, acceptType);
            return responseData != null;
        }

        protected bool Post(
            string url, 
            HttpContent content, 
            string authorization = null)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                if (string.IsNullOrWhiteSpace(authorization) == false)
                {
                    httpClient
                        .DefaultRequestHeaders
                        .Add(FieldEnum.Authorization, authorization);
                }

                if (IsLogMessage)
                {
                    LogRequest(content);
                }

                HttpResponseMessage response = httpClient.PostAsync(url, content).Result;
                ResponseBody = response.Content.ReadAsStringAsync().Result;
                HttpStatusCode = response.StatusCode;

                if (IsLogMessage)
                {
                    LogResponse(ResponseBody);
                }

                return response.IsSuccessStatusCode;
            }
        }

        /// <summary>
        /// Execute a http GET request.
        /// </summary>
        /// <param name="url">The destination url to get.</param>
        /// <param name="contentType">The data type to get. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to get. Default value is null, use contentType.</param>
        /// <returns>The response data as string</returns>
        protected string Get(
            string url,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
        {
            // Initialize Get Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Accept = acceptType ?? contentType;
            Request.Method = HTTPMethodEnum.Get;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                LogRequest(url);
            }

            // Receive Response
            return GetResponse();
        }

        /// <summary>
        /// Execute a http PUT request.
        /// </summary>
        /// <param name="url">The destination url to put.</param>
        /// <param name="content">The data to put.</param>
        /// <param name="contentType">The data type to put. Default value is <code>application/json</code>.</param>
        /// <param name="acceptType">The data accept type to put. Default value is null, use contentType.</param>
        /// <returns>The response data as string</returns>
        protected string Put(
            string url,
            string content,
            string contentType = ContentEnum.JSON,
            string acceptType = null)
        {
            // Initialize Put Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Accept = acceptType ?? contentType;
            Request.Method = HTTPMethodEnum.Put;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                LogRequest(content);
            }

            // Send Request
            using (StreamWriter streamWriter = new StreamWriter(Request.GetRequestStream()))
            {
                streamWriter.Write(content);
                streamWriter.Flush();
            }

            // Receive Response
            return GetResponse();
        }

        protected string Put(
            string url,
            byte[] content,
            string contentType = ContentEnum.Binary,
            string acceptType = null)
        {
            // Initialize Put Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = contentType;
            Request.Accept = acceptType ?? contentType;
            Request.Method = HTTPMethodEnum.Put;
            Request.Timeout = Timeout;

            // Initialize Header
            BuildHeader();

            // Log
            if (IsLogMessage)
            {
                //LogRequest(content.ToString());
            }

            // Send Request
            using (BinaryWriter streamWriter = new BinaryWriter(Request.GetRequestStream()))
            {
                streamWriter.Write(content);
                streamWriter.Flush();
            }

            // Receive Response
            return GetResponse();
        }

        /// <summary>
        /// Construct the header for request.
        /// </summary>
        private void BuildHeader()
        {
            if (string.IsNullOrWhiteSpace(BasicAuthentication) == false)
            {
                Request.Headers.Add(FieldEnum.Authorization, BasicAuthentication);
            }

            foreach (KeyValuePair<string, string> pair in Headers)
            {
                Request.Headers.Add(pair.Key, pair.Value);
            }
        }

        /// <summary>
        /// Create digital signature.
        /// </summary>
        /// <param name="content">The content to sign.</param>
        protected void Sign(string content)
        {
            if (string.IsNullOrWhiteSpace(SignatureSalt) == false
                && string.IsNullOrWhiteSpace(content) == false)
            {
                Headers.Add(FieldEnum.Signature, CryptographyBase.Hash(content, SignatureSalt));
            }
        }

        /// <summary>
        /// Get the response data of requested request.
        /// </summary>
        /// <returns>The response data as string.</returns>
        private string GetResponse()
        {
            string content = string.Empty;
            try
            {
                using (WebResponse response = Request.GetResponse())
                {
                    HttpStatusCode = HttpStatusCode.OK;
                    content = GetContent(response);
                }

                return content;
            }
            catch (WebException exception)
            {
                if (exception.Status == WebExceptionStatus.Timeout)
                {
                    HttpStatusCode = HttpStatusCode.GatewayTimeout;
                    content = ResponseEnum.GetDescription(ResponseEnum.Timeout);
                    throw;
                }

                using (HttpWebResponse response = (HttpWebResponse) exception.Response)
                {
                    HttpStatusCode = response?.StatusCode ?? HttpStatusCode.BadGateway;
                    content = GetContent(response);
                }

                return content;
            }
            finally
            {
                if (IsLogMessage)
                {
                    LogResponse(content);
                }
            }
        }

        /// <summary>
        /// Get the response data of requested request.
        /// </summary>
        /// <returns>The response data as string.</returns>
        private string GetResponse(out Dictionary<string, string> responseHeaders)
        {
            string content = string.Empty;
            responseHeaders = new Dictionary<string, string>();
            try
            {
                using (WebResponse response = Request.GetResponse())
                {
                    HttpStatusCode = HttpStatusCode.OK;
                    content = GetContent(response);
                    foreach (string item in response.Headers.AllKeys)
                    {
                        responseHeaders[item] = response.Headers.Get(item);
                    }
                }

                return content;
            }
            catch (WebException exception)
            {
                foreach (string item in exception.Response.Headers.AllKeys)
                {
                    responseHeaders[item] = exception.Response.Headers.Get(item);
                }

                if (exception.Status == WebExceptionStatus.Timeout)
                {
                    HttpStatusCode = HttpStatusCode.GatewayTimeout;
                    content = ResponseEnum.GetDescription(ResponseEnum.Timeout);
                    throw;
                }

                using (HttpWebResponse response = (HttpWebResponse)exception.Response)
                {
                    HttpStatusCode = response?.StatusCode ?? HttpStatusCode.BadGateway;
                    content = GetContent(response);
                }

                return content;
            }
            finally
            {
                if (IsLogMessage)
                {
                    LogResponse(content);
                }
            }
        }

        /// <summary>
        /// Get the content of web response.
        /// </summary>
        /// <param name="response">The web response.</param>
        /// <returns>The content as string.</returns>
        private static string GetContent(WebResponse response)
        {
            if (response == null)
            {
                return string.Empty;
            }

            using (Stream stream = response.GetResponseStream())
            {
                if (stream == null)
                {
                    return string.Empty;
                }

                using (StreamReader streamReader = new StreamReader(stream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// Remove ssl certificate validation. Use only with self certificate.
        /// </summary>
        protected static bool RemoveCertificateValidate(
            object sender,
            X509Certificate cert,
            X509Chain chain,
            SslPolicyErrors error)
        {
            return true;
        }

        /// <summary>
        /// Remove server ssl certificate.
        /// </summary>
        protected static void RemoveServerCertificate()
        {
            ServicePointManager.ServerCertificateValidationCallback += RemoveCertificateValidate;
        }

        /// <summary>
        /// Log message request.
        /// </summary>
        /// <param name="content">The content to log.</param>
        protected void LogRequest(string content)
        {
            try
            {
                LogController.LogTrace(
                        RequestID,
                        content,
                        ContentEnum.JSON,
                        string.Format(ResourceEnum.MessageRequest, GetType().Name));
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
            }
        }

        /// <summary>
        /// Log message response.
        /// </summary>
        /// <param name="content">The content to log.</param>
        protected void LogResponse(string content)
        {
            try
            {
                if (content.Contains(Environment.NewLine))
                {
                    content = FunctionBase.EscapeJSON(content);
                }

                LogController.LogTrace(
                        RequestID,
                        content,
                        ContentEnum.JSON,
                        string.Format(ResourceEnum.MessageResponse, GetType().Name));
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
            }
        }

        protected void LogRequest(HttpContent content)
        {
            if (content is MultipartFormDataContent form)
            {
                List<string> fields = new List<string>();
                foreach (HttpContent item in form)
                {
                    List<string> values = new List<string>();
                    foreach (KeyValuePair<string, IEnumerable<string>> pair in item.Headers)
                    {
                        string text = $"{pair.Key}: {string.Join(";", pair.Value)}";
                        values.Add(text);
                    }

                    values.Add($"ContentLength: {item.Headers.ContentLength}");
                    fields.Add(string.Join(" | ", values));
                }

                LogRequest(FunctionBase.Serialize(fields));
            }
            else
            {
                LogRequest(FunctionBase.Serialize(content));
            }
        }
    }
}