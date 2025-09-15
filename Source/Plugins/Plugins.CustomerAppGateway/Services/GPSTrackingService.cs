using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Services
{
    public class GPSTrackingService : MasterService
    {
        static GPSTrackingService()
        {
            ServiceURL = PluginSetting.Get(PluginSettingEnum.GPSTrackingServiceURL);
            SecretKey = PluginSetting.Get(PluginSettingEnum.GPSTrackingServiceKey);
        }

        public GPSTrackingService(string requestID, string deviceToken) : base(requestID)
        {
            BasicAuthentication = null;
            SignatureSalt = null;
            IsLogMessage = true;
            Timeout = 60 * UnitEnum.Second;

            Headers.Add("device-token", deviceToken);
            Headers.Add("api-key", SecretKey);
            Headers.Add("accept-datetime", DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss z"));
        }

        private static readonly string ServiceURL;
        private static readonly string SecretKey;

        string ConvertFormDataToString(NameValueCollection form)
        {
            List<string> parameters = new List<string>();
            foreach (string key in form.Keys)
            {
                parameters.Add($"{key}={form[key]}");
            }

            return string.Join("&", parameters);
        }

        public bool GetAppSettings(GPSTrackingGetAppSettingData setting)
        {
            setting.ResponseMsg = string.Empty;
            setting.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);

            string url = ServiceURL + $"/config";
            string response = Get(url, string.Empty);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<GPSTrackingServiceWrapAppSettingData> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<GPSTrackingServiceWrapAppSettingData>>(response);
            }

            if (result)
            {
                setting.Response = new GPSTrackingResponseData();
                setting.Response.MapListAppSettingResponse(responseObj.Data.AppSettings);
            }
            else
            {
                if (responseObj == null)
                {
                    setting.ResponseCode = (int)HttpStatusCode;
                    setting.ResponseMsg = response ?? "";
                    return result;
                }
                setting.ResponseCode = responseObj.Code;
                setting.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool GetReasons(GPSTrackingGetReasonData reason)
        {
            reason.ResponseMsg = string.Empty;
            reason.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);

            string url = ServiceURL + $"/reasons";
            string param = string.Join("&type=", reason.Types);
            string urlWithParam = url + (string.IsNullOrEmpty(param) ? "" : "?type=" + param);
            string response = Get(urlWithParam, string.Empty);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceReasonData>> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceReasonData>>>(response);
            }

            if (result)
            {
                reason.Response = new GPSTrackingResponseData();
                reason.Response.Reasons = responseObj.Data;
            }
            else
            {
                if (responseObj == null)
                {
                    reason.ResponseCode = (int)HttpStatusCode;
                    reason.ResponseMsg = response ?? "";
                    return result;
                }
                reason.ResponseCode = responseObj.Code;
                reason.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool RegisterDevice(GPSTrackingRegisterDeviceData device)
        {
            device.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            device.ResponseMsg = string.Empty;

            string url = ServiceURL + "/devices";

            NameValueCollection form = new NameValueCollection();
            form.Add("deviceToken", device.DeviceToken);
            form.Add("deviceName", device.DeviceName);
            form.Add("platform", device.Platform);
            form.Add("status", "true");

            string response = Post(url, ConvertFormDataToString(form), ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<GPSTrackingServiceDeviceData> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<GPSTrackingServiceDeviceData>>(response);
            }

            if (result)
            {
                device.Response = new GPSTrackingResponseData();
                device.Response.MapDeviceResponse(responseObj.Data);
            }
            else
            {
                if (responseObj == null)
                {
                    device.ResponseCode = (int)HttpStatusCode;
                    device.ResponseMsg = response ?? "";
                    return false;
                }
                device.ResponseCode = responseObj.Code;
                device.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool CreateRequest(GPSTrackingSaveRequestData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string url = ServiceURL + "/requests";

            NameValueCollection form = new NameValueCollection();
            if (string.IsNullOrEmpty(request.SaleCode) == false)
            {
                form.Add("saleCode", request.SaleCode);
            }
            form.Add("customerFullname", request.CustomerFullname);
            form.Add("customerPID", request.CustomerPID);
            form.Add("customerPhoneNumber", request.CustomerPhoneNumber);
            form.Add("productName", request.ProductName);
            form.Add("moneyRequest", request.MoneyRequest.ToString());
            form.Add("address", request.Address);
            form.Add("geometry", FunctionBase.Serialize(new
            {
                crs = new
                {
                    type = "name",
                    properties = new
                    {
                        name = "EPSG:4326"
                    }
                },
                type = "Point",
                coordinates = request.Coordinates
            }));
            form.Add("note", request.Note ?? "");
            form.Add("refId", request.ReferralCode ?? "");

            string response = Post(url, ConvertFormDataToString(form), ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData>>(response);
            }

            if (result)
            {
                request.Response = new GPSTrackingResponseData();
                request.Response.MapRequestResponse(responseObj.Data , responseObj.Sales);
            }
            else
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool FindSale(GPSTrackingFindSaleData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string url = ServiceURL + $"/requests/{request.Id}/find-sale";

            string response = Put(url, "", ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData>>(response);
            }

            if (result)
            {
                request.Response = new GPSTrackingResponseData();
                request.Response.MapRequestResponse(responseObj.Data , responseObj.Sales);
            }
            else
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool FindSaleByLocation(GPSTrackingFindSaleByLocationData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string queryString = FunctionBase.Serialize(new
            {
                crs = new
                {
                    type = "name",
                    properties = new
                    {
                        name = "EPSG:4326"
                    }
                },
                type = "Point",
                coordinates = request.Location
            });

            string encodeQueryString = WebUtility.UrlEncode(queryString);

            string url = ServiceURL + $"/requests/find-sale?location={encodeQueryString}";

            string response = Get(url);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceAssignSaleData>> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceAssignSaleData>>>(response);
            }

            if (result)
            {
                request.Response = new GPSTrackingResponseData();
                request.Response.MapSaleResponse(responseObj.Data);
            }
            else
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool UpdateRequest(GPSTrackingSaveRequestData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string url = ServiceURL + $"/requests/{request.Id}";

            NameValueCollection form = new NameValueCollection();
            form.Add("customerFullname", request.CustomerFullname);
            form.Add("customerPID", request.CustomerPID);
            form.Add("customerPhoneNumber", request.CustomerPhoneNumber);
            form.Add("refId", request.ReferralCode ?? "");

            string response = Put(url, ConvertFormDataToString(form), ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceBaseData responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceBaseData>(response);
            }

            if (result == false)
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool RequestRating(GPSTrackingRequestRatingData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string url = ServiceURL + $"/requests/{request.Id}";

            NameValueCollection form = new NameValueCollection();
            form.Add("rating", request.Rating.ToString());
            if (string.IsNullOrEmpty(request.RatingReason) == false)
            {
                form.Add("reqReasonIdRating", request.RatingReason);
            }

            string response = Put(url, ConvertFormDataToString(form), ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceBaseData responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceBaseData>(response);
            }

            if (result == false)
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool CancelRequest(GPSTrackingCancelRequestData request)
        {
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            request.ResponseMsg = string.Empty;

            string url = ServiceURL + $"/requests/{request.Id}";

            NameValueCollection form = new NameValueCollection();
            form.Add("reqReasonIdCancel", request.ReasonId);

            string response = Put(url, ConvertFormDataToString(form), ContentEnum.FormUrlEncoded);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceBaseData responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceBaseData>(response);
            }

            if (result == false)
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return false;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool GetRequestDetails(GPSTrackingGetRequestData request)
        {
            request.ResponseMsg = string.Empty;
            request.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);

            string url = ServiceURL + $"/requests/{request.Id}";
            string response = Get(url, string.Empty);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<GPSTrackingServiceRequestData>>(response);
            }

            if (result)
            {
                request.Response = new GPSTrackingResponseData();
                request.Response.MapRequestResponse(responseObj.Data, null);
            }
            else
            {
                if (responseObj == null)
                {
                    request.ResponseCode = (int)HttpStatusCode;
                    request.ResponseMsg = response ?? "";
                    return result;
                }
                request.ResponseCode = responseObj.Code;
                request.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }

        public bool FilterRequests(GPSTrackingFilterRequestData filter)
        {
            filter.ResponseMsg = string.Empty;
            filter.ResponseCode = FunctionBase.ConvertToInteger(ResponseEnum.Success);
            string status = $"[]";

            if(filter.ListStatus?.Any() == true)
            {
                status = FunctionBase.Serialize(filter.ListStatus);
            }

            string url = ServiceURL + $"/requests?limit={filter.PageCount}&page={filter.PageIndex}&status|in={status}&order_by=createdAt&order_type=desc";
            string response = Get(url, string.Empty);

            bool result = HttpStatusCode == HttpStatusCode.OK;

            GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceRequestData>> responseObj = null;

            if (string.IsNullOrEmpty(response) == false)
            {
                responseObj = FunctionBase.Deserialize<GPSTrackingServiceGenericBaseData<List<GPSTrackingServiceRequestData>>>(response);
            }

            if (result)
            {
                filter.Response = new GPSTrackingResponseData();
                filter.Response.MapListRequestReponse(responseObj.Data);
                filter.Response.MapSummaryResponse(responseObj.Summary);
            }
            else
            {
                if (responseObj == null)
                {
                    filter.ResponseCode = (int)HttpStatusCode;
                    filter.ResponseMsg = response ?? "";
                    return result;
                }
                filter.ResponseCode = responseObj.Code;
                filter.ResponseMsg = responseObj.ErrorMessage;
            }
            return result;
        }
    }
}