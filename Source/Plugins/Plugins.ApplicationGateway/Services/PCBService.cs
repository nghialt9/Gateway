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

        public bool TSCheckMnp(TSCheckMnpRequest request, out TSCheckMnpResponse response)
        {
            response = null;
            try
            {
                string result = Post($"{ServiceUrl}/api/ts/CheckMnpVcas", FunctionBase.Serialize(request), ContentEnum.JSON);
                LogResponse($"{RequestID} CheckMnp " + result);
                if (FunctionBase.IsNullOrWhiteSpace(result))
                {
                    return false;
                }
                response = FunctionBase.Deserialize<TSCheckMnpResponse>(result);
                if (response.Status != PCBStatusEnum.Successed)
                {
                    return false;
                }
                return true;
            }   
            catch(Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool TSSendOTP(TSSendOTPRequest request, out TSSendOTPResponse response)
        {
            response = null;
            try
            {
                string result = Post($"{ServiceUrl}/api/ts/SendOtpVcas", FunctionBase.Serialize(request), ContentEnum.JSON);
                LogResponse($"{RequestID} SendOTP " + result);
                if (FunctionBase.IsNullOrWhiteSpace(result))
                {
                    return false;
                }
                response = FunctionBase.Deserialize<TSSendOTPResponse>(result);
                if (response.Status != PCBStatusEnum.Successed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool TSVerifyOTP(TSVerifyOTPRequest request, out TSVerifyOTPResponse response)
        {
            response = null;
            try
            {
                string result = Post($"{ServiceUrl}/api/ts/VerifyOtpVcas", FunctionBase.Serialize(request), ContentEnum.JSON);
                LogResponse($"{RequestID} VerifyOTP " + result);
                if (FunctionBase.IsNullOrWhiteSpace(result))
                {
                    return false;
                }
                response = FunctionBase.Deserialize<TSVerifyOTPResponse>(result);
                if (response.Status != PCBStatusEnum.Successed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool TSGetCreditScore(TSGetCreditScoreRequest request, out TSGetCreditFraudScoreResponse response)
        {
            response = null;
            try
            {
                string result = Post($"{ServiceUrl}/api/ts/GetCreditInsightVcas ", FunctionBase.Serialize(request), ContentEnum.JSON);
                LogResponse($"{RequestID} GetCreditScore " + result);
                if (FunctionBase.IsNullOrWhiteSpace(result))
                {
                    return false;
                }
                response = FunctionBase.Deserialize<TSGetCreditFraudScoreResponse>(result);
                if (response.Status != PCBStatusEnum.Successed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }

        public bool TSGetFraudScore(TSGetFraudScoreRequest request, out TSGetCreditFraudScoreResponse response)
        {
            response = null;
            try
            {
                string result = Post($"{ServiceUrl}/api/ts/GetFraudScoreVcas ", FunctionBase.Serialize(request), ContentEnum.JSON);
                LogResponse($"{RequestID} GetFraudScore " + result);
                if (FunctionBase.IsNullOrWhiteSpace(result))
                {
                    return false;
                }
                response = FunctionBase.Deserialize<TSGetCreditFraudScoreResponse>(result);
                if (response.Status != PCBStatusEnum.Successed)
                {
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
                return false;
            }
        }
    }
}
