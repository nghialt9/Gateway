using System;
using System.Collections.Generic;
using System.Net;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Services
{
    public class PCBService : MasterService
    {
        private static readonly string ServiceUrl = PluginSetting.Get(PluginSettingEnum.PCBGatewayUrl);
        private static readonly string Token = PluginSetting.Get(PluginSettingEnum.PCBGatewayToken);

        public PCBService(string requestID) : base(requestID)
        {
            Timeout = 60 * UnitEnum.Second;
            Headers.Add("Authorization", Token);
        }

        public bool Execute(PCBRequestData request, out PCBResponseData response)            
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(nameof(PCBRequestData.FullName), request.FullName);
            dictionary.Add(nameof(PCBRequestData.Gender), request.Gender);
            dictionary.Add(nameof(PCBRequestData.IDCard), request.IDCard);
            dictionary.Add(nameof(PCBRequestData.PhoneNumber), request.PhoneNumber);
            dictionary.Add(nameof(PCBRequestData.DateOfBirth), request.DateOfBirth);
            dictionary.Add(nameof(PCBRequestData.MainFullAddress), request.MainFullAddress);
            dictionary.Add(nameof(PCBRequestData.AccountQuery), request.AccountQuery);

            List<string> listParams = new List<string>();
            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                listParams.Add($"{pair.Key}={pair.Value}");
            }


            string query = string.Join("&", listParams);
            string url = $"{ServiceUrl}/api/PCB/QueryPCB?{query}";
            
            LogRequest(FunctionBase.Serialize(request));
            string responseData = Get(url);
            LogResponse(responseData);

            bool result = HttpStatusCode == HttpStatusCode.OK;
            response = result ? FunctionBase.Deserialize<PCBResponseData>(responseData) : null;
            return result && 
                   (response.Status + string.Empty).ToLower() == "successed";
        }

        public bool QueryCICAndPCBStudentBatch(StudentBatchData request, out PCBResponseData content)
        {
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                dictionary.Add(nameof(PCBRequestData.FullName), request.FullName);
                dictionary.Add(nameof(PCBRequestData.Gender), request.Gender);
                dictionary.Add(nameof(PCBRequestData.IdentifyCard), request.IdentifyCard);
                dictionary.Add(nameof(PCBRequestData.MainFullAddress), request.MainFullAddress);
                dictionary.Add(nameof(PCBRequestData.DateOfBirth), request.DateOfBirth);
                dictionary.Add(nameof(PCBRequestData.PhoneNumber), request.PhoneNumber);
                dictionary.Add(nameof(PCBRequestData.AmountFinancedCapital), string.Empty);
                dictionary.Add(nameof(PCBRequestData.AccountQuery), request.PhoneNumber);

                List<string> listParams = new List<string>();
                foreach (KeyValuePair<string, object> pair in dictionary)
                {
                    listParams.Add($"{pair.Key}={pair.Value}");
                }

                string query = string.Join("&", listParams);
                string url = $"{ServiceUrl}/api/PCB/QueryCICAndPCBStudentBatch?{query}";

                LogRequest(FunctionBase.Serialize(request));
                string response = Get(url);
                LogResponse(response);

                content = FunctionBase.Deserialize<PCBResponseData>(response);
                if (content.Status == PCBStatusEnum.Successed)
                {
                    return true;
                }

                return false;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                content = new PCBResponseData();
                return false;
            }
        }
    }
}
