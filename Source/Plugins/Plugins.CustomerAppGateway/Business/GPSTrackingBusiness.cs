using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using Plugins.CustomerAppGateway.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Business
{
    public static class GPSTrackingBusiness
    {
        static GPSTrackingBusiness()
        {
        }

        private static readonly Semaphore SemaphoreDownload = new Semaphore(4, 10, FunctionBase.GetGUID());

        #region Device
        public static bool RegisterDevice(GPSTrackingRegisterDeviceData deviceData)
        {
            bool result = Validate(deviceData);
            if (result == false)
            {
                return false;
            }

            result = InsertOrUpdateDevice(deviceData, out int id);

            if (result)
            {
                GPSTrackingService trackingService = new GPSTrackingService(deviceData.RequestID, deviceData.DeviceToken);

                result = trackingService.RegisterDevice(deviceData);

                UpdateRegisterDeviceResult(id, deviceData);

                MappingErrorMsg(deviceData);
            }
            else
            {
                deviceData.ResponseCode = GPSTrackingResponseEnum.DBError;
                MappingErrorMsg(deviceData);
            }

            return result;
        }

        #endregion

        #region Setting
        public static bool GetAppSettings(GPSTrackingGetAppSettingData appSettingData)
        {
            bool result = Validate(appSettingData);
            if (result == false)
            {
                return false;
            }

            GPSTrackingService trackingService = new GPSTrackingService(appSettingData.RequestID, appSettingData.DeviceToken);

            result = trackingService.GetAppSettings(appSettingData);

            if (result && appSettingData.Response.AppSettings.Any() == true)
            {
                //the value in settingdata is dynamic type , it cause exception in app , because app treat the value as int so just get which settingdata has type is int
                List<string> listNeededCode = new List<string>() { "customer_app_maximum_request_times", "customer_app_waiting_time_request", "sale_time_to_handle" };
                appSettingData.Response.AppSettings = appSettingData.Response.AppSettings.Where(w => listNeededCode.Contains(w.Code)).ToList();
            }

            return result;
        }
        #endregion

        #region reason
        public static bool GetReasons(GPSTrackingGetReasonData reasonData)
        {
            bool result = Validate(reasonData);
            if (result == false)
            {
                return false;
            }

            GPSTrackingService trackingService = new GPSTrackingService(reasonData.RequestID, reasonData.DeviceToken);

            result = trackingService.GetReasons(reasonData);

            return result;
        }
        #endregion

        #region Request
        public static bool SaveRequest(GPSTrackingSaveRequestData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }

            int id = 0;

            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            if (requestData.IsCreateNew())
            {
                GPSTrackingFilterRequestData filterRequest = new GPSTrackingFilterRequestData()
                {
                    DeviceToken = requestData.DeviceToken,
                    PageCount = 1,
                    PageIndex = 1,
                    ListStatus = new List<int>() { GPSTrackingRequestStatusEnum.New, GPSTrackingRequestStatusEnum.InProcess }
                };

                //check if request is existing , do not allow to create new request
                result = FilterRequest(filterRequest);

                if (result)
                {
                    bool isExistingRequest = filterRequest.Response.Requests.Any();
                    if (isExistingRequest)
                    {
                        if (requestData.IsRetry == true)
                        {
                            requestData.Response = new GPSTrackingResponseData();
                            requestData.Response.Requests = filterRequest.Response.Requests;
                            requestData.ResponseCode = GPSTrackingResponseEnum.Success;
                            requestData.ResponseMsg = "";
                            UpdateTimeoutRequest(requestData);
                            result = true;
                        }
                        else
                        {
                            requestData.Response = new GPSTrackingResponseData();
                            requestData.Response.IsExistingRequest = isExistingRequest;
                            requestData.ResponseCode = GPSTrackingResponseEnum.ExistingRequest;
                            requestData.ResponseMsg = GPSTrackingResponseEnum.GetCustomDescription(requestData.ResponseCode.ToString());
                            result = false;
                        }
                    }
                    else
                    {
                        result = InsertRequest(requestData, out id);
                        if (result)
                        {
                            result = trackingService.CreateRequest(requestData);
                            UpdateCreateRequestResult(id, requestData);
                            if (requestData.Response.Requests.Any() && requestData.Response.Requests[0].HasCLC)
                            {
                                UpdateResponseData(requestData);
                            }
                            MappingErrorMsg(requestData);
                        }
                        else
                        {
                            requestData.ResponseCode = GPSTrackingResponseEnum.DBError;
                            MappingErrorMsg(requestData);
                        }
                    }
                }
                else
                {
                    requestData.ResponseCode = GPSTrackingResponseEnum.Error503;
                    MappingErrorMsg(requestData);
                }
            }
            else
            {
                result = UpdateRequest(requestData);
                if (result)
                {
                    result = trackingService.UpdateRequest(requestData);
                    UpdateModifyRequestResult(requestData);
                    MappingErrorMsg(requestData);
                }
                else
                {
                    requestData.ResponseCode = GPSTrackingResponseEnum.DBError;
                    MappingErrorMsg(requestData);
                }
            }

            return result;
        }

        public static bool FindSale(GPSTrackingFindSaleData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }

            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.FindSale(requestData);

            UpdateSale(requestData);

            if (result && requestData.Response.Requests.Any() && requestData.Response.Requests[0].HasCLC)
            {                
                UpdateResponseData(requestData);
            }

            MappingErrorMsg(requestData);

            return result;
        }

        public static bool FindSaleByLocation(GPSTrackingFindSaleByLocationData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }

            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.FindSaleByLocation(requestData);

            if (result && requestData.Response?.Sales.Any() == true)
            {
                UpdateResponseData(requestData);
            }

            MappingErrorMsg(requestData);

            return result;
        }

        public static bool CancelRequest(GPSTrackingCancelRequestData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }

            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.CancelRequest(requestData);

            MappingErrorMsg(requestData);

            return result;
        }

        public static bool RequestRating(GPSTrackingRequestRatingData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }
            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.RequestRating(requestData);

            MappingErrorMsg(requestData);

            return result;
        }

        public static bool GetRequestDetails(GPSTrackingGetRequestData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }
            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.GetRequestDetails(requestData);

            MappingErrorMsg(requestData);

            return result;
        }

        public static bool FilterRequest(GPSTrackingFilterRequestData requestData)
        {
            bool result = Validate(requestData);
            if (result == false)
            {
                return false;
            }
            GPSTrackingService trackingService = new GPSTrackingService(requestData.RequestID, requestData.DeviceToken);

            result = trackingService.FilterRequests(requestData);

            MappingErrorMsg(requestData);

            return result;
        }

        #endregion

        #region Validate

        static bool Validate(GPSTrackingRegisterDeviceData deviceData)
        {
            deviceData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(deviceData.DeviceName))
            {
                deviceData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                deviceData.ResponseMsg = "Tên thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(deviceData.DeviceToken))
            {
                deviceData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                deviceData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(deviceData.Platform))
            {
                deviceData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                deviceData.ResponseMsg = "Hệ điều hành trên thiết bị là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingSaveRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;
            if (requestData.IsCreateNew())
            {
                return ValidateCreateRequest(requestData);
            }
            return ValidateUpdateRequest(requestData);
        }

        static bool ValidateCreateRequest(GPSTrackingSaveRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (FunctionBase.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.CustomerFullname) ||
               requestData.CustomerFullname.Split(' ').Length == 1)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Họ và Tên không hợp lệ, phải có ít nhất hai từ trở lên.";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.CustomerPID) ||
                FunctionBase.IsInArray(requestData.CustomerPID.Length, 9, 12) == false)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "CMND/CCCD không hợp lệ.";
                return false;
            }

            if (FunctionBase.IsInvalidPhoneNumber(requestData.CustomerPhoneNumber))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Số điện thoại không hợp lệ.";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.ProductName))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Sản phẩm là bắt buộc.";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.Address))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Địa chỉ hẹn gặp là bắt buộc.";
                return false;
            }

            if (FunctionBase.IsNullOrWhiteSpace(requestData.ReferralCode) == false &&
                (
                    FunctionBase.IsInArray(requestData.ReferralCode.Length, 10, 10) == false ||
                    FunctionBase.IsInvalidNumber(requestData.ReferralCode, 0, 9999999999)
                )
            )
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Mã giới thiệu gồm 10 chữ số.";
                return false;
            }

            return true;
        }

        static bool ValidateUpdateRequest(GPSTrackingSaveRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.CustomerFullname) ||
               requestData.CustomerFullname.Split(' ').Length == 1)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Họ và Tên không hợp lệ, phải có ít nhất hai từ trở lên.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.CustomerPID) ||
                FunctionBase.IsInArray(requestData.CustomerPID.Length, 9, 12) == false)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "CMND/CCCD không hợp lệ.";
                return false;
            }

            if (FunctionBase.IsInvalidPhoneNumber(requestData.CustomerPhoneNumber))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Số điện thoại không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.ReferralCode) == false &&
                (
                    FunctionBase.IsInArray(requestData.ReferralCode.Length, 10, 10) == false ||
                    FunctionBase.IsInvalidNumber(requestData.ReferralCode, 0, 9999999999)
                )
            )
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Mã giới thiệu gồm 10 chữ số.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingRequestRatingData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (FunctionBase.IsInRange(requestData.Rating, 1, 5) == false)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Số sao đánh giá phải từ 1 đến 5.";
                return false;
            }

            if (requestData.Rating <= 3 && string.IsNullOrWhiteSpace(requestData.RatingReason))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Vui lòng nhập lý do đánh giá.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingGetRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.Id))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Id của yêu cầu là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingFilterRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (requestData.PageCount < 1)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Số yêu cầu trả về trên mỗi trang phải lớn hơn 0.";
                return false;
            }

            if (requestData.PageIndex < 1)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Số trang phải lớn hơn 0.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingFindSaleData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.Id))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Id của yêu cầu là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingGetAppSettingData appSettingData)
        {
            appSettingData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(appSettingData.DeviceToken))
            {
                appSettingData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                appSettingData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingGetReasonData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingCancelRequestData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.Id))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Id của yêu cầu là bắt buộc.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(requestData.ReasonId))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Lý do hủy là bắt buộc.";
                return false;
            }

            return true;
        }

        static bool Validate(GPSTrackingFindSaleByLocationData requestData)
        {
            requestData.ResponseMsg = string.Empty;

            if (string.IsNullOrWhiteSpace(requestData.DeviceToken))
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Token thiết bị là bắt buộc.";
                return false;
            }

            if (requestData.Location?.Any() == false)
            {
                requestData.ResponseCode = int.Parse(ResponseEnum.BadRequest);
                requestData.ResponseMsg = "Vị trí gửi yêu cầu là bắt buộc.";
                return false;
            }

            return true;
        }
        #endregion

        #region DB

        static bool InsertOrUpdateDevice(GPSTrackingRegisterDeviceData data, out int id) //remove
        {
            id = 0;
            try
            {
                id = GPSTrackingContext.CreateOrUpdateDevice(new GPSTrackingDeviceRowData()
                {
                    DateTimeCreate = FunctionBase.GetDateTimeModify(),
                    DateTimeModify = FunctionBase.GetDateTimeModify(),
                    Name = data.DeviceName,
                    Platform = data.Platform,
                    Token = data.DeviceToken,
                    ResponseCode = "",
                    ResponseMsg = ""
                });
                return id > 0;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool UpdateRegisterDeviceResult(int id, GPSTrackingRegisterDeviceData data)
        {
            try
            {
                return GPSTrackingContext.UpdateCreateDeviceResult(id, data.ResponseCode, data.ResponseMsg);
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool InsertRequest(GPSTrackingSaveRequestData data, out int id)
        {
            id = 0;
            try
            {
                id = GPSTrackingContext.CreateRequest(new GPSTrackingRequestRowData()
                {
                    DateTimeCreate = FunctionBase.GetDateTimeModify(),
                    DateTimeModify = FunctionBase.GetDateTimeModify(),
                    CustomerPID = data.CustomerPID,
                    CustomerPhone = data.CustomerPhoneNumber,
                    CustomerAddress = data.Address,
                    CustomerName = data.CustomerFullname,
                    CustomerNote = data.Note ?? "",
                    ReferralCode = data.ReferralCode ?? "",
                    ProductName = data.ProductName,
                    Money = data.MoneyRequest,
                    SaleAddress = "",
                    SaleCode = "",
                    SaleName = "",
                    GPSRequestId = "",
                    MeetingTime = 0,
                    DeviceToken = data.DeviceToken,
                    IsRetry = data.IsRetry ?? false,
                    ProductCode = "0",
                    CountFindSale = 0,
                    ResponseCode = "",
                    ResponseMsg = "",
                });
                return id > 0;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool UpdateRequest(GPSTrackingSaveRequestData data)
        {
            try
            {
                bool result = GPSTrackingContext.ModifyRequest(data.Id,
                    data.CustomerFullname,
                    data.CustomerPhoneNumber,
                    data.CustomerPID,
                    data.ReferralCode);

                if (result == false)
                {
                    //if request data not found in database , allow to update data in GPSTracking and log information
                    LogController.LogInfo($"UpdateRequest - GPSRequestId { data.Id} not found");
                    return true;
                }

                return result;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool UpdateTimeoutRequest(GPSTrackingSaveRequestData data)
        {
            try
            {
                GPSTrackingRequestData requestDetails = data.Response?.Requests?.FirstOrDefault();
                return GPSTrackingContext.ModifyTimeoutRequest(data.DeviceToken,
                "0",
                requestDetails?.Id ?? "",
                requestDetails?.Sale?.SaleCode ?? "",
                requestDetails?.Sale?.FullName ?? "",
                requestDetails?.Sale?.Address ?? "",
                requestDetails?.Sale?.MeetingTime ?? 0,
                data.ResponseCode,
                data.ResponseMsg);
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool UpdateCreateRequestResult(int id, GPSTrackingSaveRequestData data)
        {
            try
            {
                GPSTrackingRequestData requestDetails = data.Response?.Requests?.FirstOrDefault();
                GPSTrackingContext.UpdateCreateRequestResult(id,
                requestDetails?.Id ?? "",
                requestDetails?.Sale?.SaleCode ?? "",
                requestDetails?.Sale?.FullName ?? "",
                requestDetails?.Sale?.Address ?? "",
                requestDetails?.Sale?.MeetingTime ?? 0,
                data.ResponseCode,
                data.ResponseMsg);
                return true;
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static bool UpdateModifyRequestResult(GPSTrackingSaveRequestData data)
        {
            try
            {
                return GPSTrackingContext.UpdateModifyRequestResult(data.Id, data.ResponseCode, data.ResponseMsg);
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
                return false;
            }
        }

        static void UpdateSale(GPSTrackingFindSaleData data)
        {
            try
            {
                GPSTrackingRequestData requestDetails = data.Response?.Requests?.FirstOrDefault();
                bool result = GPSTrackingContext.UpdateSale(
                data.Id,
                requestDetails?.Sale.SaleCode ?? "",
                requestDetails?.Sale?.FullName ?? "",
                requestDetails?.Sale.Address ?? "",
                requestDetails?.Sale?.MeetingTime ?? 0,
                data.ResponseCode,
                data.ResponseMsg);

                if (result == false)
                {
                    LogController.LogInfo($"FindSale - GPSRequestId { data.Id} not found");
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(data.RequestID, ex);
            }
        }
        #endregion

        static void MappingErrorMsg(GPSTrackingIncludeResponseData responseData)
        {
            string msg = GPSTrackingResponseEnum.GetDescription(responseData.ResponseCode);
            responseData.ResponseMsg = msg == string.Empty ? responseData.ResponseMsg : msg;
        }

        private static bool GetSaleTimeToHandle(string requestID, string deviceToken , out int timeInMinute)
        {
            timeInMinute = 0;
            GPSTrackingGetAppSettingData request = new GPSTrackingGetAppSettingData()
            {
                RequestID = requestID,
                DeviceToken = deviceToken
            };
            bool result = GetAppSettings(request);
            if (result)
            {
                GPSTrackingAppSettingData setting = request.Response.AppSettings.FirstOrDefault(f => f.Code == "sale_time_to_handle");
                if(setting == null)
                {
                    LogController.LogTrace(requestID, "Not found sale_time_to_handle value in response");
                }
                timeInMinute = setting == null ? 0 : (int)setting.Value;
                return setting != null;
            }
            return false;
        }
        
        private static Thread SpawnThreadDownload(ThreadStart threadStart)
        {
            SemaphoreDownload.WaitOne();
            return new Thread(threadStart);
        }

        private static byte[] DownLoadImage(string url)
        {
            using (WebClient webClient = new WebClient())
            {       
                return webClient.DownloadData(new Uri(url));
            }
        }

        public static void UpdateResponseData(GPSTrackingFindSaleByLocationData request)
        {
            try
            {                      
                bool getTimeResult = GetSaleTimeToHandle(request.RequestID, request.DeviceToken, out int handleTime);
                foreach (GPSTrackingAssignSaleData s in request.Response.Sales)
                {
                    s.SLA = handleTime;
                }

                int countImage = request.Response.Sales
                    .Where(w => FunctionBase.IsNullOrWhiteSpace(w.Avatar) == false)
                    .Count();

                if(countImage > 0)
                {
                    CountdownEvent countdownEvent = new CountdownEvent(countImage);

                    foreach (GPSTrackingAssignSaleData s in request.Response.Sales)
                    {
                        if (FunctionBase.IsNullOrWhiteSpace(s.Avatar) == false)
                        {
                            string url = s.Avatar;
                            s.Avatar = "";
                            Thread thread = SpawnThreadDownload(() =>
                            {
                                try
                                {
                                    byte[] byteImages = DownLoadImage(url);
                                    s.Avatar = Convert.ToBase64String(byteImages);
                                    countdownEvent.Signal();
                                }
                                catch(Exception ex)
                                {
                                    LogController.LogTrace(request.RequestID, $"Download image from url {url} failed : {ex.Message}");
                                }
                                finally
                                {
                                    SemaphoreDownload.Release();
                                }
                            });
                            thread.Start();
                        }
                    }
                    countdownEvent.Wait();                      
                }
            }
            catch (Exception ex)
            {
                LogController.LogTrace(request.RequestID, ex);
            }
        }

        public static void UpdateResponseData(GPSTrackingSaveRequestData request)
        {
            GPSTrackingSaleData sale = request.Response.Requests[0].Sale;
            try
            {
                bool getTimeResult = GetSaleTimeToHandle(request.RequestID, request.DeviceToken, out int handleTime);
                sale.SLA = handleTime;
                if (FunctionBase.IsNullOrWhiteSpace(sale.Avatar) == false)
                {
                    byte[] getImage = DownLoadImage(sale.Avatar);
                    sale.Avatar = Convert.ToBase64String(getImage);
                }
            }
            catch (Exception ex)
            {
                sale.Avatar = "";
                LogController.LogTrace(request.RequestID, ex);
            }
        }

        public static void UpdateResponseData(GPSTrackingFindSaleData request)
        {
            GPSTrackingSaleData sale = request.Response.Requests[0].Sale;
            try
            {
                bool getTimeResult = GetSaleTimeToHandle(request.RequestID, request.DeviceToken, out int handleTime);
                sale.SLA = handleTime;
                if (FunctionBase.IsNullOrWhiteSpace(sale.Avatar) == false)
                {
                    byte[] getImage = DownLoadImage(sale.Avatar);
                    sale.Avatar = Convert.ToBase64String(getImage);
                }
            }
            catch (Exception ex)
            {
                sale.Avatar = "";
                LogController.LogTrace(request.RequestID, ex);
            }
        }
    }
}