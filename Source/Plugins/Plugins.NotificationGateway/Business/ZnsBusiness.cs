using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Services;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class ZnsBusiness
    {
        public static bool Send(ZnsRequestData requestData)
        {
            if (TryGetPhoneNumber(requestData.PhoneNumber, out string phoneNumber) == false)
            {
                return false;
            }

            requestData.PhoneNumber = phoneNumber;
            requestData.MinAmount = requestData.MinAmount.Replace(".", "").Replace(",", "");
            requestData.TotalAmount = requestData.TotalAmount.Replace(".", "").Replace(",", "");

            return new ZaloService(requestData.RequestId).SendZns(requestData);
        }

        public static bool TryGetPhoneNumber(
            string phoneNumber,
            out string result)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber) ||
                FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                result = string.Empty;
                return false;
            }

            result = phoneNumber.StartsWith("0") ? $"84{phoneNumber.Remove(0, 1)}" : phoneNumber;
            return true;
        }
    }
}