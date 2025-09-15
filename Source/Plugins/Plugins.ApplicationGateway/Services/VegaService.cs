using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.VegaModels;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System.Net;
using System;

namespace Plugins.ApplicationGateway.Services
{
    public class VegaService : MasterService
    {
        private static readonly string VEGA_BASE_URL = PluginSetting.Get(PluginSettingEnum.VegaBaseUrl);
        private static readonly string VEGA_VERIFY_CHIP_URL = PluginSetting.Get(PluginSettingEnum.VegaVerifyChipPath);
        private static readonly string VEGA_APP_ID = PluginSetting.Get(PluginSettingEnum.VegaAppId);
        private static readonly string VEGA_ACCESS_TOKEN = PluginSetting.Get(PluginSettingEnum.VegaAccessToken);
        private static readonly string VEGA_PARTNER = PluginSetting.Get(PluginSettingEnum.VegaPartner);

        public VegaService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
        }

        public bool VerifyChip(ChipIDData chipIDData, out VerifyChipResponseData response, out bool isException)
        {
            response = new VerifyChipResponseData();
            isException = false;

            // build requestBody
            VegaVerifyChipRequest requestBody = new VegaVerifyChipRequest()
            {
                CallApiValid = true,
                BypassSignatureValid = false,
                ChipCardInfo = new ChipCardInfo()
                {
                    Cccd = chipIDData.IDNumber,
                    Sod = chipIDData.SOD,
                    Dg1 = chipIDData.DG1,
                    Dg2 = chipIDData.DG2Raw,
                }
            };
            string requestContent = FunctionBase.Serialize(requestBody);

            // add headers
            Headers.Add("X-Vega-App-Id", VEGA_APP_ID);
            Headers.Add("X-Vega-Access-Token", VEGA_ACCESS_TOKEN);
            Headers.Add("X-Partner", VEGA_PARTNER);

            string responseData = Post($"{VEGA_BASE_URL}/{VEGA_VERIFY_CHIP_URL}", requestContent);
            string activityID = "";
            try
            {
                var result = FunctionBase.Deserialize<VegaVerifyChipResponse>(responseData);
           
                // check status vega
                if (result == null || HttpStatusCode.OK != HttpStatusCode || result.StatusCode != 200)
                {
                    LogController.LogError($"Vega Service Error with requestId: {RequestID}");
                    isException = true;
                    return false;
                }

                LogController.LogInfo($"Result from Vega: {FunctionBase.Serialize(result)}");
                activityID = (result.XgwTransactionId ?? "") + "#" + (int) HttpStatusCode + "-";
                response.Result.ActivityID = activityID;

                // check status C06

                // case error
                if (result.C06StatusCode != 200 && result.C06StatusCode != 500)
                {
                    LogController.LogError($"Error C06 response with status code {result.C06StatusCode}");
                    isException = true;
                    return false;
                }

                // case successful
                if (result.C06StatusCode == 200 && null != result.Data?.ApiCheckDetail)
                {
                    int accuracy = result.Data.ApiCheckDetail.Accuracy; 
                    response.Result.ActivityID = activityID + (accuracy == 100 ? 0 : 100); //accuracy have only two value 100 and 0

                    // result verify chip
                    // 100 : valid
                    // 0 : invalid
                    response.Result.Result = accuracy == 100;
                    return true;
                }
            }
            catch (Exception exception)
            {
                isException = true;
                response.Result.ActivityID = activityID + "#" + (int) HttpStatusCode + "-";
                LogController.LogTrace(RequestID, exception);
            }
            return false;
        }

    }
}
