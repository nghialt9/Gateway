using System;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.CMSGateway.Business
{
    public static class CustomerServiceBusiness
    {
        public static bool LockUnlockCardQuery(
            string requestID,
            string cardID,
            out LockUnlockCardQueryData lockUnlockCardData,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                lockUnlockCardData = CardContext.GetLockUnlockCardInfo(cardID);
                if (lockUnlockCardData == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                    return false;
                }
                lockUnlockCardData.LockCardReasons = CustomerServiceEnum.LockCardReasons;
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                lockUnlockCardData = null;
                return false;
            }
        }

        public static bool ReplaceCardQuery(
           string requestID,
           string cardID,
           out ReplaceCardQueryData replaceCardData,
           out string responseCode,
           out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                replaceCardData = CardContext.GetReplaceCardInfo(cardID);
                if (replaceCardData == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                    return false;
                }

                if (replaceCardData.CardStatus != CardStatusEnum.TemporaryBlockedByClient)
                {
                    replaceCardData.IsAllowReplace = false;
                    return true;
                }

                if (replaceCardData.AccountStatus != AccountStatusEnum.Activate)
                {
                    replaceCardData.IsAllowReplace = false;
                    return true;
                }

                DateTime expireDate = DateTime.Parse(replaceCardData.DateExpire);
                DateTime now = DateTime.Now;
                if (now.AddMonths(1) > expireDate)
                {
                    replaceCardData.IsAllowReplace = false;
                    return true;
                }

                replaceCardData.IsAllowReplace = true;
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                replaceCardData = null;
                return false;
            }
        }

        public static bool PINCountQuery(
            string requestID,
            string cardID,
            out PINCountQueryData pinCountData,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                pinCountData = CardContext.GetPINCountInfo(cardID);
                if (pinCountData == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                    return false;
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                pinCountData = null;
                return false;
            }
        }

        public static bool CustomerUpdateInfoQuery(
            string requestID,
            string cifNumber,
            out CustomerUpdateInfoQueryData customerInfo,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                customerInfo = CustomerContext.GetCustomerUpdateInfo(cifNumber);
                if (customerInfo == null)
                {
                    responseCode = ResponseEnum.NotFound;
                    description = ResponseEnum.GetDescription(ResponseEnum.NotFound);
                    return false;
                }
                if (customerInfo.PermanentAddress != null)
                {
                    customerInfo.PermanentAddress.GetFullAddress();
                }
                if (customerInfo.ResidentialAddress != null)
                {
                    customerInfo.ResidentialAddress.GetFullAddress();
                }
                if (customerInfo.OfficeAddress != null)
                {
                    customerInfo.OfficeAddress.GetFullAddress();
                }
                return true;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                customerInfo = null;
                return false;
            }
        }
    }
}