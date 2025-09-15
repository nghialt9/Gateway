using System.Data.Entity;
using System.Linq;

using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using ServiceGateway.Core.Providers;
using ServiceGateway.Library.Global;

namespace Plugins.CustomerAppGateway.Providers
{
    public class GPSTrackingContext : DataContext
    {
        public GPSTrackingContext() : base(ConnectionEnum.Application)
        {

        }

        public DbSet<GPSTrackingDeviceRowData> Devices { get; set; }
        public DbSet<GPSTrackingRequestRowData> Requests { get; set; }

        public static int CreateOrUpdateDevice(GPSTrackingDeviceRowData device)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingDeviceRowData deviceEntity = context.Devices.FirstOrDefault(w => w.Token == device.Token);
                if(deviceEntity == null)
                {
                    context.Devices.Add(device);
                }
                else
                {
                    deviceEntity.Name = device.Name;
                    deviceEntity.DateTimeModify = FunctionBase.GetDateTimeModify();
                }
                context.SaveChanges();
                return deviceEntity == null ? device.ID : deviceEntity.ID;
            }
        }

        public static bool UpdateCreateDeviceResult(int id, int code, string message)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingDeviceRowData device = context.Devices.FirstOrDefault(w => w.ID == id);
                if (device == null)
                {
                    return false;
                }
                device.ResponseCode = code.ToString();
                device.ResponseMsg = message ?? "";
                device.DateTimeModify = FunctionBase.GetDateTimeModify();
                context.SaveChanges();
                return true;
            }
        }

        public static int CreateRequest(GPSTrackingRequestRowData request)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                context.Requests.Add(request);
                context.SaveChanges();
                return request.RequestId;
            }
        }

        public static bool UpdateCreateRequestResult(int id, string gpsRequestId,
            string saleCode, string saleName, string saleAddress, long mettingTime,
            int code, string message)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingRequestRowData request = context.Requests.FirstOrDefault(w => w.RequestId == id);
                if (request == null)
                {
                    return false;
                }
                request.GPSRequestId = gpsRequestId;
                request.SaleCode = saleCode ?? "";
                request.SaleName = saleName ?? "";
                request.SaleAddress = saleAddress ?? "";
                request.MeetingTime = mettingTime;
                request.DateTimeModify = FunctionBase.GetDateTimeModify();
                request.ResponseCode = code.ToString();
                request.ResponseMsg = message ?? "";
                context.SaveChanges();
                return true;
            }
        }

        public static bool ModifyRequest(string requestId,
            string customerName, string customerPhone, string customerPID,
            string referralCode)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingRequestRowData request = context.Requests.FirstOrDefault(w => w.GPSRequestId == requestId);
                if (request == null)
                {
                    return false;
                }
                request.CustomerName = customerName;
                request.CustomerPhone = customerPhone;
                request.CustomerPID = customerPID;
                request.ReferralCode = referralCode ?? "";
                request.DateTimeModify = FunctionBase.GetDateTimeModify();
                context.SaveChanges();
                return true;
            }
        }

        public static bool ModifyTimeoutRequest(string token, string productCode,
            string gpsRequestId,
            string saleCode, string saleName, string saleAddress, long mettingTime,
            int code, string message)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingRequestRowData request = context.Requests.OrderByDescending(o => o.DateTimeCreate)
                    .FirstOrDefault(w => w.DeviceToken == token && w.ProductCode == productCode);

                if (request == null)
                {
                    return false;
                }
                request.GPSRequestId = gpsRequestId;
                request.SaleCode = saleCode ?? "";
                request.SaleName = saleName ?? "";
                request.SaleAddress = saleAddress ?? "";
                request.MeetingTime = mettingTime;
                request.ResponseCode = code.ToString();
                request.ResponseMsg = message ?? "";
                request.IsRetry = true;
                request.DateTimeModify = FunctionBase.GetDateTimeModify();
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateModifyRequestResult(string gpsRequestId, int code, string message)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingRequestRowData request = context.Requests.FirstOrDefault(w => w.GPSRequestId == gpsRequestId);
                if (request == null)
                {
                    return false;
                }
                request.DateTimeModify = FunctionBase.GetDateTimeModify();
                request.ResponseCode = code.ToString();
                request.ResponseMsg = message;
                context.SaveChanges();
                return true;
            }
        }

        public static bool UpdateSale(string gpsRequestId, 
            string saleCode, string saleName, string saleAddress, long mettingTime,
            int code, string message)
        {
            using (GPSTrackingContext context = new GPSTrackingContext())
            {
                GPSTrackingRequestRowData request = context.Requests.FirstOrDefault(w => w.GPSRequestId == gpsRequestId);
                if (request == null)
                {
                    return false;
                }
                request.SaleCode = saleCode ?? "";
                request.SaleName = saleName ?? "";
                request.SaleAddress = saleAddress ?? "";
                request.MeetingTime = mettingTime;
                request.DateTimeModify = FunctionBase.GetDateTimeModify();
                request.CountFindSale = request.CountFindSale + 1;
                request.ResponseCode = code.ToString();
                request.ResponseMsg = message;
                context.SaveChanges();
                return true;
            }
        }
    }
}