using System;
using System.Collections.Generic;
using System.Linq;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CMSECOMBusiness
    {
        public static readonly int ECOMMaxRequestCount = PluginSetting.Get<int>(PluginSettingEnum.ECOMMaxRequestCount);
        public static bool ConfirmOTPAndECOMOn(
               string requestID,
               string rawRequestID,
               ECOMData eCOMData,
               string accountNumber,
               string tokenCode,
               string otpNumber,
               out string responseCode,
               out string description)
        {
            if (OTPBusiness.ConfirmOTP(
                requestID,
                rawRequestID,
                accountNumber,
                OTPActionEnum.ECOMUpdate,
                tokenCode,
                otpNumber,
                out responseCode,
                out description))
            {
                return ECOMOnOffQuery(
                requestID,
                eCOMData,
                out responseCode,
                out description);
            }
            else
            {
                return false;
            }
        }
        public static bool CardInfoQuery(
            string requestID,
            string cardID,
            out ECOMCardData eCOMCardData,
            out string responseCode,
            out string description)
        {
            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(ECOMEnum.CardID, cardID);

                RequestData requestInfo = new RequestData();
                requestInfo.RequestID = requestID;
                requestInfo.Function = FunctionAPIEnum.CMSECOMCardInfoQuery;
                requestInfo.Data = FunctionBase.Serialize(data);

                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                responseCode = responseInfo.ResponseCode;
                description = responseInfo.Description;
                eCOMCardData = FunctionBase.Deserialize<ECOMCardData>(responseInfo.Data);

                return responseInfo.ResponseCode == ResponseEnum.Success;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                eCOMCardData = null;

                return false;
            }

        }
        public static bool ECOMOnOffQuery(
           string requestID,
           ECOMData eCOMData,
           out string responseCode,
           out string description)
        {
            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(ECOMEnum.CardID, eCOMData.CardID);
                data.Add(ECOMEnum.MemNumber, eCOMData.MemNumber.ToString());
                data.Add(ECOMEnum.IsOn, eCOMData.IsOn.ToString());
                data.Add(ECOMEnum.Maker, eCOMData.Maker);

                RequestData requestInfo = new RequestData();
                requestInfo.RequestID = requestID;
                requestInfo.Function = FunctionAPIEnum.CMSECOMOnOffQuery;
                requestInfo.Data = FunctionBase.Serialize(data);

                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                responseCode = responseInfo.ResponseCode;
                description = responseInfo.Description;

                bool result = responseInfo.ResponseCode == ResponseEnum.Success;
                return result;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;

                return false;
            }

        }
        public static bool ECOMHistoryQuery(
            string requestID,
            ECOMData eCOMData,
            out List<RestrictionsHistoryGroupData> restrictionsHistoryGroupData,
            out string responseCode,
            out string description)
        {
            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add(ECOMEnum.CardID, eCOMData.CardID);
                data.Add(ECOMEnum.FromDate, eCOMData.FromDate);
                data.Add(ECOMEnum.ToDate, eCOMData.ToDate);
                data.Add(ECOMEnum.MemNumber, eCOMData.MemNumber.ToString());

                RequestData requestInfo = new RequestData();
                requestInfo.RequestID = requestID;
                requestInfo.Function = FunctionAPIEnum.CMSECOMHistoryQuery;
                requestInfo.Data = FunctionBase.Serialize(data);

                ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
                responseCode = responseInfo.ResponseCode;
                description = responseInfo.Description;

                if (responseInfo.ResponseCode == ResponseEnum.Success)
                {
                    List<RestrictionsHistoryData> restrictionsHistoryData = FunctionBase.Deserialize<List<RestrictionsHistoryData>>(responseInfo.Data);
                    restrictionsHistoryGroupData = restrictionsHistoryData.GroupBy(e => e.MonthYear).Select(e => new RestrictionsHistoryGroupData()
                    {
                        Key = e.Key,
                        Data = e.ToList()
                    }).ToList();

                    return true;
                }
                restrictionsHistoryGroupData = new List<RestrictionsHistoryGroupData>();
                return false;

            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                restrictionsHistoryGroupData = new List<RestrictionsHistoryGroupData>();

                return false;
            }
        }
        public static bool CheckECOMMaxRequest(
            string requestID, 
            ECOMData eCOMData, 
            out string ResponseCode, 
            out string Description)
        {
            if (ECOMMaxRequestCount > 0 &&
                ECOMHistoryQuery(
                requestID,
                eCOMData,
                out List<RestrictionsHistoryGroupData> restrictionsHistoryGroupData,
                out ResponseCode,
                out Description))
            {
                if (restrictionsHistoryGroupData.Any(e => e.Data.Count(d => d.Status && d.Marker == eCOMData.Maker) >= ECOMMaxRequestCount))
                {
                    ResponseCode = UserResponseEnum.ECOMOnOffLock;
                    Description = UserResponseEnum.GetDescription(ResponseCode);
                    return true;
                }
            }
            ResponseCode = string.Empty;
            Description = string.Empty;
            return false;
        }
    }
}