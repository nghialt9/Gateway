using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Plugins.CustomerAppGateway.Enum;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Models
{
    public class GPSTrackingResponseData
    {
        [DataMember]
        public List<GPSTrackingAppSettingData> AppSettings { get; set; }

        [DataMember]
        public GPSTrackingDeviceData Device { get; set; }

        [DataMember]
        public List<GPSTrackingRequestData> Requests { get; set; }

        [DataMember]
        public GPSTrackingSummaryData Summary { get; set; }

        [DataMember]
        public List<GPSTrackingServiceReasonData> Reasons { get; set; }

        [DataMember()]
        public List<GPSTrackingAssignSaleData> Sales { get; set; }

        public bool? IsExistingRequest { get; set; }

        public void MapListAppSettingResponse(List<GPSTrackingServiceAppSettingData> appSettings)
        {
            AppSettings = new List<GPSTrackingAppSettingData>();
            if (appSettings?.Any() == true)
            {
                foreach (var appSetting in appSettings)
                {
                    AppSettings.Add(new GPSTrackingAppSettingData()
                    {
                        Code = appSetting.Code,
                        Group = appSetting.Group,
                        Title = appSetting.Title,
                        Value = appSetting.Value,
                    });
                }
            }
        }

        public void MapDeviceResponse(GPSTrackingServiceDeviceData device)
        {
            Device = new GPSTrackingDeviceData()
            {
                DeviceId = device.Id
            };
        }

        public void MapRequestResponse(GPSTrackingServiceRequestData request, List<GPSTrackingServiceAssignSaleData> sales )
        {
            Requests = Requests ?? new List<GPSTrackingRequestData>();
            GPSTrackingRequestData newRequest = new GPSTrackingRequestData()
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
                Sale = new GPSTrackingSaleData()
                {
                    FullName = request.Sale?.FullName ?? "",
                    MeetingTime = request.SaleMeetingTime == null ? 0 : FunctionBase.ConvertToLong(FunctionBase.FormatDateTime(request.SaleMeetingTime.Value)),
                    Address = request.SaleAddress ?? "",
                    Reason = request.Status == GPSTrackingRequestStatusEnum.Failed ? "Không gặp được Khách hàng"
                    : request.CustomerCancel?.Type != null ? request.CustomerCancel.Content
                    : request.SaleCancel?.Type != null ? request.SaleCancel.Content
                    : request.SystemCancel?.Type != null ? request.SystemCancel.Content
                    : "",
                    SaleCode = request.SaleCode ?? "",
                    PhoneNumber = request.Sale?.Mobile ?? "",
                    SLA = 0,
                    Avatar = "",
                    AvgRating = 0
                },
                Rating = new GPSTrackingRatingData()
                {
                    Rating = request.Rating ?? 0,
                    RatingReason = request.RatingReason ?? ""
                }
            };

            newRequest.Sale.Reason = newRequest.Sale.Reason ?? "";

            newRequest.Sales = new List<GPSTrackingAssignSaleData>();
            if(sales?.Any() == true)
            {        
                foreach(GPSTrackingServiceAssignSaleData s in sales)
                {
                    if(s == null) continue;
                    if (newRequest.HasCLC && request.Sale == null && s.Code == request.SaleCode)
                    {
                        newRequest.Sale.FullName = s.GetSaleName() ?? "";
                        newRequest.Sale.PhoneNumber = s.GetSalePhone() ?? "";
                        newRequest.Sale.SLA = s.SLA ?? 0;
                        newRequest.Sale.Avatar = s.GetSaleAvatar() ?? "";
                        newRequest.Sale.AvgRating = s.AvgRating ?? 0;
                        newRequest.Sale.SaleCode = s.Code;
                    }

                    newRequest.Sales.Add(new GPSTrackingAssignSaleData()
                    {
                        FullName = s.GetSaleName() ?? "",
                        PhoneNumber = s.GetSalePhone() ?? "",
                        Avatar = s.GetSaleAvatar() ?? "",
                        SLA = s.SLA ?? 0,
                        AvgRating = s.AvgRating ?? 0,
                        Location = s.GetSaleLocation() ?? new List<float>(),
                        SaleCode = s.Code,
                    });
                }
            }

            Requests.Add(newRequest);
        }

        public void MapSaleResponse(List<GPSTrackingServiceAssignSaleData> sales)
        {
            Sales = Sales ?? new List<GPSTrackingAssignSaleData>();
            if (sales?.Any() == true)
            {
                foreach (GPSTrackingServiceAssignSaleData s in sales)
                {
                    if (s == null) continue;
                    Sales.Add(new GPSTrackingAssignSaleData()
                    {
                        FullName = s.GetSaleName() ?? "",
                        PhoneNumber = s.GetSalePhone() ?? "",
                        Avatar = s.GetSaleAvatar() ?? "",
                        SLA = s.SLA ?? 0,
                        AvgRating = s.AvgRating ?? 0,
                        Location = s.GetSaleLocation() ?? new List<float>(),
                        SaleCode = s.Code,
                    });
                }
            }
        }

        public void MapListRequestReponse(List<GPSTrackingServiceRequestData> requests)
        {
            Requests = new List<GPSTrackingRequestData>();
            if (requests?.Any() == true)
            {
                foreach (GPSTrackingServiceRequestData request in requests)
                {
                    MapRequestResponse(request , null);
                }
            }
        }

        public void MapSummaryResponse(GPSTrackingServiceSummaryData summaryData)
        {
            Summary = new GPSTrackingSummaryData()
            {
                InProgress = summaryData.InProgress + summaryData.Initial,
                Success = summaryData.Completed,
                Failed = summaryData.Failed,
                Cancelled = summaryData.Cancelled
            };
        }   
    }
}