using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.RequestModels;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Plugins.ApplicationGateway.Business
{
    public static class CardDeliveryBusiness
    {
        public static CardDeliveryData CheckCardDelivery(string externalCode)
         => ApplicationContext.CheckCardDelivery(externalCode);

        public static bool CreateOrder(string externalCode)
         => ApplicationContext.CreateOrder(externalCode);

        public static bool SyncStatus47Express(CardDeliveryTrackingData data)
       => ApplicationContext.SyncStatus47Express(data);

        public static bool UpdateOrder(CardDeliveryData request)
         => ApplicationContext.UpdateOrder(request);

        public static bool DeleteOrder(string request)
         => ApplicationContext.DeleteOrder(request);

        public static bool DopOrderReceive(string requestID, string orderCode, string phoneNumber)
        {
            try
            {
                return new DopService(requestID).SendOrderCode(phoneNumber, orderCode);
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
            }

            return true;
        }

        public static bool CreateCardDelivery(string requestID, CardDeliveryData request, out string message)
        {
            ApplicationContext.ImportData(request);
            CardDeliveryService service = new CardDeliveryService(requestID);
            if (service.GetToken())
            {
                string result = service.CreateOrder(request);
                if (result == "0")
                {
                    CreateOrder(request.ExternalCode);
                    message = string.Empty;
                    return true;
                }

                message = result;
                return false;
            }

            message = "Tạo đơn thất bại";
            return false;
        }
        public static bool ReCreateCardDelivery(string requestID, CardDeliveryData request, out string message)
        {
            CardDeliveryService service = new CardDeliveryService(requestID);
            if (service.GetToken())
            {
                GetCardDeliveryTracking(
                requestID, request.ExternalCode, out _, out CardDeliveryTrackingData data);
                if (data.errorCode != null)
                {
                    string result = service.CreateOrder(request);
                    if (result == "0")
                    {
                        UpdateOrder(request);
                        message = string.Empty;
                        return true;
                    }

                    message = result;
                    return false;
                }

                SyncStatus47Express(data);
                message = string.Empty;
                return true;
            }
            message = " Tạo lại đơn thất bại";
            return false;
        }

        public static bool UpdateCardDelivery(string requestID, CardDeliveryData request, out string message)
        {
            CardDeliveryService service = new CardDeliveryService(requestID);
            if (service.GetToken())
            {
                string result = service.UpdateOrder(request);
                if (result == "0")
                {
                    UpdateOrder(request);
                    message = string.Empty;
                    return true;
                }

                message = result;
                return false;
            }

            message = "Cập nhật thất bại";
            return false;
        }

        public static bool DeleteCardDelivery(string requestID, string request, out string message)
        {
            CardDeliveryService service = new CardDeliveryService(requestID);
            if (service.GetToken())
            {
                string result = service.DeleteOrder(request);
                if (result == "0")
                {
                    DeleteOrder(request);
                    message = string.Empty;
                    return true;
                }

                message = result;
                return false;
            }
            message = "Xóa không thành công";
            return false;
        }

        public static bool GetCardDeliveryTracking(
            string requestID, string orderCode, out string responseCode,
            out CardDeliveryTrackingData response)
        {
            // Call 247 epress tracking API
            CardDeliveryService service = new CardDeliveryService(requestID);

            bool result = service.GetTrackingCardDelivery(orderCode, out responseCode, out response);
            if (result)
            {
                if (response.statuses != null && response.statuses.Length > 0)
                {
                    Array.Reverse(response.statuses);
                }
                if (response.trackings != null && response.trackings.Length > 0)
                {
                    Array.Reverse(response.trackings);
                }
                responseCode = ResponseEnum.Success;
                return true;
            }

            responseCode = ResponseEnum.BadRequest;
            return false;
        }

        public static bool CardReDelivery(
            string requestID,
            string deliveryAddress,
            string phoneNumber,
            string accountNumber,
            string cifNumber,
            out string responseCode,
            out string description)
        {
            var cardList = ApplicationContext.QueryCardDelivery(phoneNumber);
            if (!cardList.Any())
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Chưa có thông tin thông tin giao nhận";
                LogController.LogTrace(requestID, "No delivery information yet!");
                return false;
            }

            var resCard = cardList.Select(s => new { s.ID, s.Status, s.ExternalCode }).OrderByDescending(s => s.ID).FirstOrDefault();
            TicketData ticketData = GetLatestTicket(requestID, cifNumber, TicketTypeEnum.TicketTypeReDelivery, resCard.ExternalCode);
            if (ticketData != null)
            {
                if (string.IsNullOrEmpty(ticketData.RequestStatus))
                {
                    responseCode = ResponseEnum.BadRequest;
                    description = "Yêu cầu của Quý khách đang được xử lý, xin vui lòng đợi thông báo từ VietCredit hoặc liên hệ 19006515 để được hổ trợ. Xin cảm ơn";
                    LogController.LogTrace(requestID, "Created card delivery ticket.");
                    return false;
                }

                if (ticketData.DateTimeSync != 0)
                {
                    DateTime now = DateTime.Now;
                    int reExecutionTime = PluginSetting.Get<int>(PluginSettingEnum.ReExecutionTime);
                    DateTime dateTimeSync = DateTime.ParseExact(ticketData.DateTimeSync.ToString(), "yyyyMMddHHmmss", null);
                    TimeSpan working = now.Subtract(dateTimeSync);
                    if (working.TotalSeconds < reExecutionTime)
                    {
                        var remaining = reExecutionTime - working.TotalSeconds;
                        var hours = (int)(remaining / 3600);
                        var min = (int)(remaining % 3600 / 60);
                        var seconds = (int)(remaining % 3600 % 60);
                        if (ticketData.RequestStatus == CRMTicketStatusEnum.Done03 || ticketData.RequestStatus == CRMTicketStatusEnum.Failure)
                        {
                            responseCode = ResponseEnum.BadRequest;
                            description = $"Vui lòng thực hiện lại sau {hours} giờ {min} phút {seconds} giây";
                            LogController.LogTrace(requestID, "Your request has been approved.");
                            return false;
                        }
                    }
                }
            }

            //Kiểm tra trạng thái delivery
            if (resCard.Status != CardDeliveryEnum.CHOXULY && resCard.Status != CardDeliveryEnum.CHOCHUYENHOAN && resCard.Status != CardDeliveryEnum.DACHUYENHOAN)
            {
                responseCode = ResponseEnum.BadRequest;
                description = "Tình trạng chuyển phát thẻ không là chờ xử lý, chờ chuyển hoàn hoặc đã chuyển hoàn nên không thể thực hiện giao lại thẻ";
                LogController.LogTrace(requestID, "The card delivery status is not pending, waiting for refund or refunded, so the card cannot be re-delivered!");
                return false;
            }

            string subject = TicketTypeEnum.SubjectReDelivery;
            string fieldDetail = TicketTypeEnum.SubjectReDelivery;
            string desc = $"KH muốn nhận thẻ về địa chỉ {deliveryAddress}";
            ResponseData responseInfo = new ResponseData();
            responseInfo = CreateTicketFromVapp(requestID, accountNumber, cifNumber, phoneNumber, subject, fieldDetail, desc, TicketTypeEnum.TicketTypeReDelivery, deliveryAddress, resCard.ExternalCode);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            bool result = responseCode == ResponseEnum.Success;

            if (!result)
            {
                LogController.LogTrace(requestID, "Create ticket failded!");
            }
            return result;
        }

        public static TicketData GetLatestTicket(
            string requestID,
            string cifNumber,
            string ticketType,
            string externalCode
        )
        {
            bool resTicket = GetListTicket(
                requestID,
                cifNumber,
                ticketType,
                out List<TicketData> ticketData,
                out string resp,
                out string desc);
            TicketData result = new TicketData();

            if (resTicket)
            {
                if (ticketData.Any())
                {
                    result = ticketData.OrderByDescending(m => m.TicketID).FirstOrDefault(m => m.ExternalCode == externalCode);
                }
                else
                {
                    result = null;
                }
            }

            return result;
        }

        public static bool GetListTicket(
            string requestID,
            string cifNumber,
            string ticketType,
            out List<TicketData> ticket,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMGetListTicket;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<List<TicketData>>(responseInfo.Data);
            }

            return result;
        }

        public static ResponseData CreateTicketFromVapp(
            string requestID, string accountNumber, string cifNumber, string phoneNumber, string subject, string fieldDetail,
            string description, string ticketType, string deliveryAddress, string externalCode)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.AccountNumber, accountNumber);
            data.Add(PluginFieldEnum.PhoneNumber, phoneNumber);
            data.Add(PluginFieldEnum.Subject, subject);
            data.Add(PluginFieldEnum.FieldDetail, fieldDetail);
            data.Add(PluginFieldEnum.TicketType, ticketType);
            data.Add(PluginFieldEnum.DeliveryAddress, deliveryAddress);
            data.Add(PluginFieldEnum.Description, description);
            data.Add(PluginFieldEnum.ExternalCode, externalCode);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);

            return responseInfo;
        }

        public static bool GetCardInformation(
            string requestID,
            string actionCode,
            string cardId,
            string phoneNumber,
            out string responseDes,
            out CardInformationData response)
        {
            responseDes = string.Empty;
            response = new CardInformationData();

            try
            {
                switch (actionCode)
                {
                    case ActionEnum.CheckCardType:
                        if (HandleInvalidCardId(cardId, ref responseDes))
                            return false;

                        response.CardData = GetCardType(requestID, cardId);
                        break;

                    case ActionEnum.GetCustomerAddress:
                        if (HandleInvalidCardId(cardId, ref responseDes))
                            return false;

                        response.AddressData = GetAddressesInfo(cardId);
                        break;

                    case ActionEnum.GetCardDelivery:
                        if (HandleInvalidPhoneNumber(phoneNumber, ref responseDes))
                            return false;

                        response.CardDeliverys = GetCardDeliveryStatus(phoneNumber);
                        break;

                    case ActionEnum.All:
                        if (HandleInvalidPhoneNumber(phoneNumber, ref responseDes) || HandleInvalidCardId(cardId, ref responseDes))
                            return false;

                        response.CardData = GetCardType(requestID, cardId);
                        response.AddressData = GetAddressesInfo(cardId);
                        response.CardDeliverys = GetCardDeliveryStatus(phoneNumber);
                        break;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                return false;
            }
        }

        private static bool HandleInvalidCardId(string cardId, ref string responseDes)
        {
            if (FunctionBase.IsNullOrWhiteSpace(cardId))
            {
                responseDes = DescriptionEnum.CardIdValidate;
                return true;
            }

            return false;
        }

        private static bool HandleInvalidPhoneNumber(string phoneNumber, ref string responseDes)
        {
            if (FunctionBase.IsInvalidPhoneNumber(phoneNumber))
            {
                responseDes = DescriptionEnum.PhoneValidate;
                return true;
            }

            return false;
        }

        private static CardData GetCardType(string requestId, string cardId)
        {
            CardData cardData = CardContext.GetCardType(cardId);
            cardData.PhysicalCardStatus = GetPhysicalCardStatus(requestId, cardId, cardData.MemNumber.ToString());

            return cardData;
        }

        private static List<AddressData> GetAddressesInfo(string cardId)
        {
            return CardContext.GetAddressesInfo(cardId);
        }

        private static List<CardDeliveryData> GetCardDeliveryStatus(string phoneNumber)
        {
            return ApplicationContext.GetCardDelivery(phoneNumber);
        }

        private static string GetPhysicalCardStatus(string requestId, string cardId, string memNumber)
        {
            bool result = CMSBusiness.GetRestrictions(requestId, cardId, memNumber, out RestrictionData restrictionData);

            if (result)
            {
                if (restrictionData.ATMStatus == false && restrictionData.POSStatus == false)
                {
                    return CardTypeEnum.Active;
                }

                if (restrictionData.ATMStatus == false)
                {
                    return CardTypeEnum.ATMActive;
                }

                if (restrictionData.POSStatus == false)
                {
                    return CardTypeEnum.POSActive;
                }
            }

            return CardTypeEnum.InActive;
        }

        public static bool UpdateCardDeliveryAddress(string requestID, CardDeliveryRequest request, out string message)
        {
            string address = request.Address.House + ", " + request.Address.Ward + ", "  + request.Address.City;

            bool result = PortalModuleContext.UpdateCardDeliveryAddress(request.CustomerNumber, address, request.CustomerFeedback, out string extractedMonth);

            if (!result)
            {
                message = "Cập nhật địa chỉ không thành công";
                return false;
            }
            message = "Cập nhật địa chỉ không thành công";
            return CallCRMCreateCustomerFeedBack(requestID, request.CustomerNumber, extractedMonth);
        }

        public static bool CallCRMCreateCustomerFeedBack(string requestID, string customerNumber, string extractedMonth)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, customerNumber);
            data.Add(PluginFieldEnum.ExtractedMonth, extractedMonth);
            data.Add(PluginFieldEnum.IsUpdateTicket, "true");

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketCreateCustomerFeedBack;
            requestInfo.Data = FunctionBase.Serialize(data);
            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            return responseInfo.ResponseCode == "200";
        }
    }
}