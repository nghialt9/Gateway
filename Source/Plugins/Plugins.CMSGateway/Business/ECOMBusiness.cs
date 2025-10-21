using Plugins.CMSGateway.CMSPaymentSoap;
using Plugins.CMSGateway.CMSPostFeeSMSSoap;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;
using Plugins.CMSGateway.Models.Operation;
using Plugins.CMSGateway.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using System;
using System.Collections.Generic;
using System.ServiceModel.Channels;
using Plugins.CMSGateway.Providers;

namespace Plugins.CMSGateway.Business
{
    public static class ECOMBusiness
    {
        public static bool ECOMOnOffQuery(
            string requestID,
            ECOMData eCOMData,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;
                return new CMSSoapService(requestID).UpdateCardECOMStatus(eCOMData);
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                return false;
            }
        }

        public static bool ECOMCardInfoQuery(
            string requestID,
            string cardID,
            out ECOMCardData eCOMCardData,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;
                return new CMSSoapService(requestID).GetCardInfoRequest(cardID, out eCOMCardData);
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

        public static bool ECOMHistoryQuery(
           string requestID,
           ECOMData eCOMData,
           out List<RestrictionsHistoryData> restrictionsHistoryData,
           out string responseCode,
           out string description)
        {
            restrictionsHistoryData = new List<RestrictionsHistoryData>();
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                DateTime fromDate = FunctionBase.GetDate(eCOMData.FromDate);
                DateTime toDate = FunctionBase.GetDate(eCOMData.ToDate);
                if ((toDate - fromDate).TotalDays > 29)
                {
                    description = Enum.ResourceEnum.FromDateToDateNotLanger30Days;
                    return false;
                }

                return new CMSSoapService(requestID).GetRestrictionsHistoryRequest(eCOMData.CardID, eCOMData.MemNumber.ToString(), fromDate, toDate, out restrictionsHistoryData);
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                return false;
            }
        }

        public static bool LockATMPOSTrans(string requestID, ECOMData eCOMData,
           out string responseCode,
           out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;

                return new CMSSoapService(requestID).LockATMPOSTrans(eCOMData);
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                responseCode = ResponseEnum.Error;
                description = exception.Message;
                return false;
            }
        }

        public static bool UnLockATMPOSTrans(string requestID, string cardId, string menNumber, string restrictionType, out string description)
        {
            try
            {
                description = string.Empty;

                return new CMSSoapService(requestID).UnLockATMPOSTrans(cardId, menNumber, restrictionType);
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                description = exception.Message;
                return false;
            }
        }

        public static bool RestrictionsQuery(
            string requestID,
            string cardID,
            string memNumber,
            out ECOMCardData eCOMCardData,
            out string responseCode,
            out string description)
        {
            try
            {
                responseCode = string.Empty;
                description = string.Empty;
                eCOMCardData = new ECOMCardData();
                bool result = new CMSSoapService(requestID).GetTransactionRestrictions(cardID, memNumber, out getTransactionRestrictionsResponse response);

                if (result && response.restrictions != null && response.restrictions.Length > 0)
                {
                    foreach (getTransactionRestrictionsResponseRestrictions item in response.restrictions)
                    {
                        switch (item.transType)
                        {
                            case restrictionTransType.ATMCASH:
                                eCOMCardData.ATMStatus = true;
                                break;

                            case restrictionTransType.POS:
                                eCOMCardData.POSStatus = true;
                                break;

                            case restrictionTransType.ECOM:
                                eCOMCardData.EcomStatus = true;
                                break;
                        }
                    }

                    responseCode = ResponseEnum.Success;

                    return true;
                }

                if (result && (response.restrictions == null || response.restrictions.Length == 0)) responseCode = ResponseEnum.Success;

                return result;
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

        public static bool ECOMLimit(string requestID, ECOMLimitParam param)
        {
            string operId;
            try
            {
                CMSSoapService cmsService = new CMSSoapService(requestID);
                if (cmsService.EComLimit(param))
                {
                    OperationRequest requestContent = new OperationRequest
                    {
                        AccountNumber = param.AccountNumber,
                        Type = OperationTypeEnum.ZERO_REPAYMENT,
                        Amount = 0
                    };

                    if (cmsService.OperationRequest(requestContent, out operId))
                    {
                        CardData data = CardContext.GetCardByAccountNumber(FunctionBase.ConvertToLong(requestContent.AccountNumber));
                        return CardBusiness.SyncDataFromBOToFE(requestID, data.CardID.ToString());
                    }
                }

                return false;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception, ContentEnum.Text, ECOMEnum.GetDescription(param.Action));
                return false;
            }
        }
    }
}