using Newtonsoft.Json;
using Plugins.ScheduleGateway.Enum;
using Plugins.ScheduleGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using ServiceGateway.Log.Controllers;

namespace Plugins.ScheduleGateway.Services
{
    public class StringeeService : MasterService
    {
        private static readonly string StringeeAuthValue;
        private static readonly string StringeeGetTicketDataURL;
        private static readonly string StringeeGetImageURL;
        private HttpWebRequest Request;

        static StringeeService()
        {
            StringeeAuthValue = PluginSetting.Get(PluginSettingEnum.StringeeAuthValue);
            StringeeGetTicketDataURL = PluginSetting.Get(PluginSettingEnum.StringeeGetTicketDataURL);
            StringeeGetImageURL = PluginSetting.Get(PluginSettingEnum.StringeeGetImageURL);
        }

        public StringeeService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
            Headers.Add("X-STRINGEE-AUTH", StringeeAuthValue);
        }

        public StringeeTicketData GetTicketData(string ticketUniqueID)
        {
            string url = $"{StringeeGetTicketDataURL}?ticket={ticketUniqueID}&sort_by=created&sort_order=asc";
            string response = Get(url);

            if (string.IsNullOrWhiteSpace(response))
            {
                return null;
            }

            StringeeTicketData data = JsonConvert.DeserializeObject<StringeeTicketData>(response);
            return data;
        }

        public string GetS3URL(string url, string imageID, string pathFile, out bool IsUrlFound)
        {
            if (FunctionBase.IsNullOrWhiteSpace(imageID) == false)
            {
                url = $"{StringeeGetImageURL}" + imageID;
            }

            string content = string.Empty;
            IsUrlFound = true;
            // Initialize Get Request
            Request = WebRequest.CreateHttp(url);
            Request.ContentType = ContentEnum.JSON;
            Request.Accept = ContentEnum.JSON;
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
            try
            {
                WebResponse response = Request.GetResponse();
                if (response?.ContentLength > 0 && response != null)
                {
                    using (Stream stream = response.GetResponseStream())
                    {
                        if (stream == null)
                        {
                            return string.Empty;
                        }
                        MemoryStream ms = new MemoryStream();
                        stream.CopyTo(ms);

                        new AmazonService().UploadFile(pathFile, ms, out content);
                        return content;
                    }
                }

                //When not found video call Stringee
                if (response?.ContentType == ContentEnum.JSON)
                {
                    IsUrlFound = false;
                }

                return content;
            }
            catch (WebException exception)
            {
                LogController.LogError(exception);
            }

            return content;
        }

        private void BuildHeader()
        {
            if (string.IsNullOrWhiteSpace(BasicAuthentication) == false)
            {
                Request.Headers.Add(FieldEnum.Authorization, BasicAuthentication);
            }

            foreach (KeyValuePair<string, string> pair in Headers)
            {
                if (string.IsNullOrEmpty(Request.Headers[pair.Key]))
                {
                    Request.Headers.Add(pair.Key, pair.Value);
                }
            }
        }
    }
}