using Plugins.CreditVerificationGateway.Enums;
using Plugins.CreditVerificationGateway.Models.DataModels;
using Plugins.CreditVerificationGateway.Models.DataModels.PCBService;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using System.Collections.Generic;
using System.Net;

namespace Plugins.CreditVerificationGateway.Services
{
    public class PCBService : MasterService
    {
        private static readonly string PcbApiBaseURL = PluginSetting.Get(PluginSettingEnum.PcbApiBaseUrl);
        private static readonly string PcbAccessToken = PluginSetting.Get(PluginSettingEnum.PcbAccessToken);
        private static readonly string PcbQueryCics37VegaPath = PluginSetting.Get(PluginSettingEnum.PcbQueryCicS37VegaPath);
        private static readonly string PcbQueryPcbvegaPath = PluginSetting.Get(PluginSettingEnum.PcbQueryPCBVEGAPath);

        public PCBService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            Headers.Add("Authorization", PcbAccessToken);
        }

        public QueryCicS37VegaResponseData QueryCicS37Vega(QueryCicS37RequestData request, ApiCallLogData log)
        {
            string endpoint = $"{PcbApiBaseURL}{PcbQueryCics37VegaPath}";
            string content = FunctionBase.Serialize(request);
            string queryParams = $"{endpoint}?{content}";
            log.RequestToService = queryParams;

            string responseData = Post(endpoint, content);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            log.ResponseFromService = responseData;

            if (result)
            {
                return FunctionBase.Deserialize<QueryCicS37VegaResponseData>(responseData);
            }

            return null;
        }

        public QueryPCBResponseData QueryPCBVega(QueryPCBRequestData request, ApiCallLogData log)
        {
            string endpoint = $"{PcbApiBaseURL}{PcbQueryPcbvegaPath}";
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>()
                {
                    {nameof(request.FullName), request.FullName},
                    {nameof(request.Gender), request.Gender},
                    {nameof(request.IDCard), request.IDCard},
                    {nameof(request.IdentifyCard), request.IdentifyCard},
                    {nameof(request.MainFullAddress), request.MainFullAddress},
                    {nameof(request.DateOfBirth), request.DateOfBirth},
                    {nameof(request.PhoneNumber), request.PhoneNumber},
                    {nameof(request.AccountQuery), request.AccountQuery},
                };
            string queryParams = $"{endpoint}?{ToQueryString(keyValuePairs)}";
            log.RequestToService = queryParams;

            string responseData = Get(queryParams);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            log.ResponseFromService = responseData;

            if (result)
            {
                return FunctionBase.Deserialize<QueryPCBResponseData>(responseData);
            }

            return null;
        }

        private static string ToQueryString(Dictionary<string, string> parameters)
        {
            List<string> keyValuePairs = new List<string>();

            foreach (KeyValuePair<string, string> kvp in parameters)
            {
                keyValuePairs.Add($"{kvp.Key}={kvp.Value}");
            }

            return string.Join("&", keyValuePairs);
        }

    }
}
