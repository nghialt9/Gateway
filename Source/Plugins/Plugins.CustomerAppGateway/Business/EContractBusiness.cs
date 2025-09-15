using System.Collections.Generic;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class EContractBusiness
    {
        public static bool QueryEContract(
            string requestID,
            string cifNumber,
            string loanType,
            out EContractData econtract,
            out string code)
        {
            econtract = null;
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.CIFNumber, cifNumber);
            dictionary.Add(PluginFieldEnum.LoanType, loanType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractQuery;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            code = responseInfo.ResponseCode;
            bool result = code == ResponseEnum.Success;
            if (result)
            {
                econtract = FunctionBase.Deserialize<EContractData>(responseInfo.Data);
                if (econtract != null)
                {
                    econtract.TermsAndConditionsUrl = AppBusiness.EContractTermsAndConditionsUrl;
                }
            }

            return result;
        }

        public static bool UpdateDevice(
            string requestID,
            DeviceUpdateRequestData requestContent,
            out object responseContent,
            out string responseCode,
            out string responseMessage)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add(PluginFieldEnum.CIFNumber, requestContent.CIFNumber);
            dictionary.Add("DeviceInfo", requestContent.DeviceInfo);
            dictionary.Add("Location", requestContent.Location);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.EContractDeviceUpdate;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseContent = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            responseMessage = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool Forward(
            string requestID,
            string function,
            object requestContent,
            out string responseContent,
            out string responseCode,
            out string responseMessage)
        {
            RequestData request = new RequestData();
            request.RequestID = requestID;
            request.RequestDateTime = FunctionBase.GetCurrentDateTime();
            request.Function = function;
            request.Data = FunctionBase.Serialize(requestContent);

            ResponseData response = CoreBusiness.Execute(request);
            responseContent = response.Data;
            responseCode = response.ResponseCode;
            responseMessage = response.Description;

            return response.ResponseCode == ResponseEnum.Success;
        }

        public static bool CheckEContractCompletion( string requestID, string cifNumber, string loanType)
        {
            bool queryEContractResult = QueryEContract(requestID, cifNumber, loanType, out EContractData econtract, out _);

            if(queryEContractResult && econtract !=  null)
            {
                return 
                    econtract.Step == EContractStepEnum.Done 
                    && econtract.EContractStatus == EContractStatusEnum.Done;
            }

            return false;
        }
    }
}