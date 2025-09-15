using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.CustomerAppGateway.Models
{
    public class GPSTrackingResponseData
    {
        [DataMember]
        public List<GPSTrackingAppSettingDetailsData> AppSettings { get; set; }

        [DataMember]
        public GPSTrackingDeviceDetailsData Device { get; set; }

        [DataMember]
        public List<GPSTrackingRequestDetailsData> Requests { get; set; }

        public bool? IsExistingRequest { get; set; }

        public void MapListAppSettingResponse(List<GPSTrackingServiceAppSettingData> appSettings)
        {
            AppSettings = new List<GPSTrackingAppSettingDetailsData>();
            if (appSettings?.Any() == true)
            {
                foreach (var appSetting in appSettings)
                {
                    AppSettings.Add(new GPSTrackingAppSettingDetailsData()
                    {
                        Code = appSetting.Code,
                        Group = appSetting.Group,
                        Title = appSetting.Title,
                        Value = appSetting.Value,
                    });
                }
            }
        }

        public void MapDeviceResponse(GPSTrackingServiceDeviceDetailsData device)
        {
            Device = new GPSTrackingDeviceDetailsData()
            {
                DeviceId = device.Id
            };
        }

        public void MapRequestResponse(GPSTrackingServiceRequestDetailsData request)
        {
            Requests = Requests ?? new List<GPSTrackingRequestDetailsData>();
            Requests.Add(new GPSTrackingRequestDetailsData()
            {
                Id = request.Id,
                Code = request.Code,
                CustomerFullname = request.CustomerFullname,
                CustomerPID = request.CustomerPID,
                CustomerPhoneNumber = request.CustomerPhoneNumber,
                ReferralCode = request.RefId,
                CreatedAt = FunctionBase.ConvertToLong(FunctionBase.FormatDateTime(request.CreatedAt)),
                Address = request.Address,
                Status = request.Status,
                ProductName = request.ProductName,
                MoneyRequest = request.MoneyRequest,
                HasCLC = !string.IsNullOrEmpty(request.SaleCode),
                Sale = new GPSTrackingSaleDetailsData()
                {
                    FullName = request.Sale?.FullName ?? "",
                    MeetingTime = (request.SaleMeetingTime ?? request.MeetingTime) == null ? 0 :
                    FunctionBase.ConvertToLong(FunctionBase.FormatDateTime((request.SaleMeetingTime ?? request.MeetingTime).Value)),
                    Address = request.SaleAddress ?? "",
                    Reason = request.Status == GPSTrackingRequestStatusEnum.Failed ? "Không gặp được khách hàng" : (request.Reason?.Content ?? ""),
                    SaleCode = request.SaleCode ?? ""
                },
                Rating = new GPSTrackingRequestRatingDetailsData()
                {
                    Rating = request.Rating ?? 0,
                    RatingReason = request.RatingReason ?? ""
                }
            });
        }

        public void MapListRequestReponse(List<GPSTrackingServiceRequestDetailsData> requests)
        {
            Requests = new List<GPSTrackingRequestDetailsData>();
            if (requests?.Any() == true)
            {
                foreach(var request in requests)
                {
                    MapRequestResponse(request);
                }
            }          
        }

    }

    public class GPSTrackingIncludeResponseData
    {
        public GPSTrackingResponseData Response { get; set; }

        public int ResponseCode { get; set; }
        public string ResponseMsg { get; set; }
        public bool IsTimeout()
        {
            return ResponseCode.ToString() == ResponseEnum.Timeout;
        }
    }
}