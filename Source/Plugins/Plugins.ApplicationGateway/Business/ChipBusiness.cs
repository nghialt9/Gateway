using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Text.RegularExpressions;

namespace Plugins.ApplicationGateway.Business
{
    public static class ChipBusiness
    {
        public static bool IsAllowReverifyChip = PluginSetting.Get<bool>(PluginSettingEnum.IsAllowReverifyChip);
        public static string VerifyChipPercent = PluginSetting.Get<string>(PluginSettingEnum.VerifyChipPercent);

        public static bool VerifyChipWithBCA(
            string requestID,
            string idNumber,
            string dob,
            string doe,
            string chipID,
            string loanApplicationID,
            out VerifyChipResponseData dataResponse,
            out string responseCode,
            out string responseMessage)
        {
            responseCode = string.Empty;
            responseMessage = string.Empty;
            dataResponse = new VerifyChipResponseData();
            long id = 0;
            bool isVerifyChipRequest = false;
            ChipIDData chipData = null;

            if (FunctionBase.IsNullOrWhiteSpace(loanApplicationID) == false)
            {
                chipData = PortalModuleContext.GetChipIDData(loanApplicationID);
                if (chipData == null)
                {
                    responseMessage = "LoanApplicationID not have chip info";
                    return false;
                }
                id = chipData.Id;
                idNumber = chipData.IDNumber;
                dob = chipData.DateOfBirth;
                doe = chipData.DateOfExpiry;
                chipID = chipData.ChipID;
                isVerifyChipRequest = chipData.IsVerifyChipRequest ?? false;
            }
            else if (FunctionBase.IsAllNullOrWhiteSpace(idNumber) == false)
            {
                chipData = PortalModuleContext.GetChipIDDataByMRZ(idNumber, dob, doe, chipID);
                if (chipData == null)
                {
                    responseMessage = "DG1 not have chip info";
                    return false;
                }
                id = chipData.Id;
                idNumber = chipData.IDNumber;
                isVerifyChipRequest = chipData.IsVerifyChipRequest ?? false;
            }

            if (id == 0)
            {
                responseMessage = "No chip info";
                return false;
            }

            if (isVerifyChipRequest)
            {
                responseMessage = "Already verified";
                return false;
            }

            if (IsBase64String(chipData.DG1) == false)
            {
                chipData.DG1 = FunctionBase.ConvertToBase64String("a]_\u001fZ" + chipData.DG1);
            }

            if (!IsAllowReverifyChip)
            {
                ChipIDData previousChipData = PortalModuleContext.GetPreviousChipIDDataByMRZ(idNumber, dob, doe, chipID, id);
                if (previousChipData != null)
                {
                    PortalModuleContext.UpdateChipIDData(id, previousChipData.IsVerifyChip.Value, previousChipData.IsVerifyChipRequest.Value, 0, previousChipData.RequestedStatus, "");
                    return true;
                }
            }

            Random random = new Random();
            int randomNumber = random.Next(1, 11);

            chipData.DG1 = chipData.DG1.Replace("\n", "").Replace("\r", ""); 
            chipData.DG2Raw = chipData.DG2Raw.Replace("\n", "").Replace("\r", "");
            chipData.SOD = chipData.SOD.Replace("\n", "").Replace("\r", "");
            
            // ex: 5:3:2, 10, 5:5:0
            string[] rate = VerifyChipPercent.Split(':');
            int ele1 = int.Parse(rate[0]);
            int ele2 = rate.Length > 1 ? int.Parse(rate[1]) : 10 - ele1;

            // flag check result
            bool result;
            bool isException;
            if (randomNumber <= ele1)
            {
                LogController.LogInfo($"Case 1: {ele1} with randomNumber {randomNumber}");

                // verify from Vega
                result = VerifyVega(requestID, chipData, out responseCode, out dataResponse, out isException);
                LogController.LogInfo($"result Vega: {result} and isException: {isException}");
                if (result)
                {
                    return true;
                }
                else if (!isException)
                {
                    return false;
                }

                // verify from FPT
                result = VerifyFPT(requestID, out responseCode, chipData, out dataResponse, out isException);
                LogController.LogInfo($"result FPT: {result} and isException: {isException}");

                return result;
            }
            else if (randomNumber <= ele1 + ele2)
            {
                LogController.LogInfo($"Case 2: {ele2} with randomNumber {randomNumber}");

                // verify from FPT
                result = VerifyFPT(requestID, out responseCode, chipData, out dataResponse, out isException);
                LogController.LogInfo($"result FPT: {result} and isException: {isException}");
                if (result)
                {
                    return true;
                }
                else if (!isException)
                {
                    return false;
                }

                // verify from Vega
                result = VerifyVega(requestID, chipData, out responseCode, out dataResponse, out isException);
                LogController.LogInfo($"result Vega: {result} and isException: {isException}");

                return result;
            }
            else
            {
                LogController.LogInfo($"Case last with randomNumber {randomNumber}");

                // verify from Vega
                result = VerifyVega(requestID, chipData, out responseCode, out dataResponse, out isException);
                LogController.LogInfo($"result Vega: {result} and isException: {isException}");
                if (result)
                {
                    return true;
                }
                else if (!isException)
                {
                    return false;
                }

                // verify from FPT
                result = VerifyFPT(requestID, out responseCode, chipData, out dataResponse, out isException);
                LogController.LogInfo($"result FPT: {result} and isException: {isException}");

                return result;
            }
        }

        public static bool VerifyVega(string requestID, ChipIDData chipIDData, out string responseCode,
                                    out VerifyChipResponseData verifyChipResponse, out bool isException)
        {
            VegaService service = new VegaService(requestID);
            bool resultVerify = service.VerifyChip(chipIDData, out verifyChipResponse, out isException);

            LogController.LogInfo($"Verify Chip {chipIDData.IDNumber} with result {resultVerify}");

            PortalModuleContext.UpdateChipIDData(
                     chipIDData.Id,
                     verifyChipResponse.Result.Result,
                     resultVerify,
                     FunctionBase.GetDateTimeModify(),
                     resultVerify.ToString(),
                     verifyChipResponse.Result.ActivityID,
                     PartnerEnum.VEGA
                 );

            // verify success
            if (resultVerify)
            {
                responseCode = ResponseEnum.Success;
                return true;
            }

            responseCode = ResponseEnum.Error;
            verifyChipResponse = new VerifyChipResponseData();
            return false;
        }

        public static bool VerifyFPT(string requestID, out string responseCode, ChipIDData chipIDData, 
                                    out VerifyChipResponseData verifyChipResponse, out bool isException)
        {
            FPTService service = new FPTService(requestID);
            bool result = service.GetAccessToken(out responseCode, out VerifyChipGetAccessTokenData responseAccessToken, out isException);
            if (result)
            {
                bool resultVerifyChip = service.VerifyChip(
                    $"{responseAccessToken.tokenType} {responseAccessToken.accessToken}", 
                    chipIDData.IDNumber, 
                    chipIDData.SOD, 
                    chipIDData.DG1, 
                    chipIDData.DG2Raw,
                    out responseCode, 
                    out verifyChipResponse,
                    out isException
                );
                LogController.LogInfo($"Verify Chip {chipIDData.IDNumber} {FunctionBase.Serialize(verifyChipResponse)}");

                PortalModuleContext.UpdateChipIDData(
                    chipIDData.Id, 
                    verifyChipResponse.Result.Result, 
                    resultVerifyChip, 
                    FunctionBase.GetDateTimeModify(), 
                    resultVerifyChip.ToString(), 
                    verifyChipResponse.Result.ActivityID, 
                    PartnerEnum.FPT
                );

                return resultVerifyChip;
            }

            verifyChipResponse = new VerifyChipResponseData();
            return false;
        }

        public static bool IsBase64String(string base64)
        {
            base64 = base64.Trim();
            return (base64.Length % 4 == 0) && Regex.IsMatch(base64, @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
        }

    }
}