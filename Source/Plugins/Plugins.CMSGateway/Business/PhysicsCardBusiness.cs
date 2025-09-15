using Plugins.CMSGateway.CMSPaymentSoap;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models.RequestModels;
using Plugins.CMSGateway.Providers;
using Plugins.CMSGateway.Services;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Plugins.CMSGateway.Models;

namespace Plugins.CMSGateway.Business
{
    public static class PhysicsCardBusiness
    {
        private static readonly Dictionary<string, string> _dicAddressTypeMap = new Dictionary<string, string>
        {
            {"OfficeAddress", "ADTPBSNA" },
            {"ResidentialAddress", "ADTPHOME" },
            {"PermanentAddress", "ADTPLGLA" },
            {"Other", "ADTPSTDL" },
        };

        public static bool CMSIssuePlasticCard(string requestID, CmsIssuePlasticCardRequest req, out string responseMessage)
        {
            responseMessage = string.Empty;

            if (
                    FunctionBase.IsNullOrWhiteSpace(
                    req.CardId,
                    req.MemNumber,
                    req.CustomerNumber,
                    req.FullCardNumber, 
                    req.Address?.CityCode,
                    req.Address?.DistrictCode,
                    req.Address?.WardCode)
                    || !_dicAddressTypeMap.Keys.Contains(req.Address?.AddressType)
                )
            {
                responseMessage = "invalid input";
                return false;
            }

            try
            {
                if (
                    !FunctionBase.Equals("Other", req.Address.AddressType) &&
                    !GeneralContext.GetCombineAddressByCode(req.Address.CityCode, req.Address.DistrictCode, req.Address.WardCode)
                    )
                {
                    responseMessage = "invalid address input";
                    return false;
                }

                CMSSoapService CmsSoapService = new CMSSoapService(requestID);

                bool resultUpdateDeliveryAddress = CmsSoapService.UpdateDeliveryAddress(req);
                if (!resultUpdateDeliveryAddress)
                {
                    LogController.LogTrace(requestID, "UpdateDeliveryAddress failed!");
                    return false;
                }

                /* Check ATM-POS */
                bool resultGetTransactionRestrictions = CmsSoapService.GetTransactionRestrictions(req.CardId, req.MemNumber, out getTransactionRestrictionsResponse getTransactionRestrictionsResponse);
                if (!resultGetTransactionRestrictions)
                {
                    LogController.LogTrace(requestID, "check ATM-POS failed!");
                    return false;
                }

                // On ATM/POS
                if (new CMSSoapService(requestID).UnLockATMPOSTrans(req.CardId, req.MemNumber, $"{ECOMEnum.ATM},{ECOMEnum.POS}") == false)
                {
                    LogController.LogTrace(requestID, "CMSActivatePlasticCard unlock UnLockATMPOSTrans failed!");
                    return false;
                }

                /* Reissue physical card */
                bool resultIssuePlasticCard = CmsSoapService.IssuePlasticCard(req, out string reissueCardId, out string sequentialNumber);
                if (!resultIssuePlasticCard)
                {
                    LogController.LogTrace(requestID, "IssuePlasticCard failed!");
                    return false;
                }

                if (FunctionBase.IsAllNullOrWhiteSpace(reissueCardId, sequentialNumber))
                {
                    LogController.LogTrace(requestID, "IssuePlasticCard get reissueCardId or sequentialNumber failed!");
                    return false;
                }

                if (CardBusiness.SyncDataFromBOToFE(requestID, req.CardId) == false)
                {
                    LogController.LogTrace(requestID, "CMSIssuePlasticCard SyncDataFromBOToFE failed!");
                    return false;
                }

                /* CHANGE STATUS CARD 18 -> 12 */
                bool resultDoChangeCardStatus = CardBusiness.ChangeCardStatus(requestID, req.CardId, CardStatusEnum.NotActivate, FunctionBase.ConvertToInteger(sequentialNumber));
                if (!resultDoChangeCardStatus)
                {
                    LogController.LogTrace(requestID, "CMSIssuePlasticCard CHANGE STATUS CARD THÀNH NotActivate failed!");
                    return false;
                }

                int memNumber = FunctionBase.ConvertToInteger(sequentialNumber);
                bool resultActiveCard = CardBusiness.ActivateCard(requestID, req.CardId, memNumber);
                if (!resultActiveCard)
                {
                    LogController.LogTrace(requestID, "CMSIssuePlasticCard CHANGE STATUS CARD THÀNH Activate failed!");
                    return false;
                }

                //LockATMPOSTrans
                ECOMData eCOMData = new ECOMData();
                eCOMData.CardID = req.CardId;
                eCOMData.MemNumber = memNumber;
                eCOMData.RestrictionType = $"{ECOMEnum.ATM},{ECOMEnum.POS}";

                if (new CMSSoapService(requestID).LockATMPOSTrans(eCOMData) == false)
                {
                    LogController.LogTrace(requestID, "CMSActivatePlasticCard unlock LockATMPOSTrans failed!");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }
    }
}
