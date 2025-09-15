using System;
using System.Collections.Generic;
using System.Linq;
using Plugins.ApplicationGateway.Models;
using Plugins.CustomerAppGateway.Enum;
using Plugins.CustomerAppGateway.Models;
using Plugins.CustomerAppGateway.Providers;
using ServiceGateway.Core.Business;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class CardDeliveryBusiness
    {
        public static bool CardDeliveryQuery(
            string requestID,
            string cifNumber,
            string phoneNumber,
            out List<CardDeliveryResponse> cardDelivery)
        {
            cardDelivery = new List<CardDeliveryResponse>();
            var result = CardDeliveryContext.QueryCardDelivery(phoneNumber);
            if (result == null)
            {
                return false;
            }
            else
            {
                bool resTicket = GetListTicket(
                requestID,
                cifNumber,
                TicketTypeEnum.TicketTypeReDelivery,
                out List<TicketData> ticketData,
                out string responseCode,
                out string description);
                foreach (CardDeliveryData card in result)
                {
                    CardDeliveryResponse deliveryData = new CardDeliveryResponse();
                    deliveryData.FullName = card.FullName;
                    deliveryData.ExternalCode = card.ExternalCode;
                    deliveryData.Mailman = card.Mailman;
                    deliveryData.RatingNote = card.RatingNote;
                    deliveryData.RatingValue = card.RatingValue;
                    deliveryData.StatusDetail = convertCardDeliveryStatusName(card.Status);
                    deliveryData.Status = convertCardDeliveryStatusGroup(card.Status);
                    deliveryData.StatusOther = card.Status;
                    deliveryData.Id = card.ID;
                    if (ticketData != null)
                    {
                        TicketData latestTicket = ticketData.OrderByDescending(m => m.TicketID).FirstOrDefault(m => m.ExternalCode == deliveryData.ExternalCode);

                        if (latestTicket != null)
                        {
                            switch (latestTicket.RequestStatus)
                            {
                                case CRMTicketStatusEnum.Done03:
                                    deliveryData.StatusTicket = CRMTicketStatusEnum.Approved;
                                    break;

                                case CRMTicketStatusEnum.Failure:
                                    deliveryData.StatusTicket = CRMTicketStatusEnum.Denied;
                                    break;

                                case null:
                                case "":
                                    deliveryData.StatusTicket = CRMTicketStatusEnum.Pending;
                                    break;

                                default:
                                    break;
                            }
                            deliveryData.UpdatedTime = latestTicket.DateTimeSync.ToString();
                        }
                        else
                        {
                            deliveryData.StatusTicket = CRMTicketStatusEnum.NotCreatedYet;
                        }
                    }
                    else
                    {
                        deliveryData.StatusTicket = CRMTicketStatusEnum.NotCreatedYet;
                    }
                    cardDelivery.Add(deliveryData);
                }
            }
            return true;
        }

        public static bool CardDeliveryUpdateRating(
            string orderCode,
            string ratingValue,
            string ratingCode)
        {
            var result = CardDeliveryContext.CardDeliveryUpdateRating(orderCode, ratingValue, ratingCode);
            return result;
        }

        public static bool GetCardDeliveryTracking(
            string orderCode, out string responseCode,
            out CardDeliveryTrackingData trackingData)
        {
            trackingData = null;
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.OrderCode, orderCode);

            RequestData requestInfo = new RequestData();
            requestInfo.Function = FunctionAPIEnum.CardDeliveryTracking;
            requestInfo.Data = FunctionBase.Serialize(data);

            // Call api application gateway get Tracking
            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;

            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                trackingData = FunctionBase.Deserialize<CardDeliveryTrackingData>(responseInfo.Data);
                // Get Card Delivery Data
                var cardDelivery = CardDeliveryContext.GetCardDeliveryByOrderCode(orderCode);
                if (cardDelivery != null)
                {
                    trackingData.status = trackingData.statusName;
                    trackingData.statusName = convertCardDeliveryStatusName(trackingData.statusName);
                    trackingData.ratingNote = cardDelivery.RatingNote;
                    trackingData.ratingValue = cardDelivery.RatingValue;
                    trackingData.fullName = cardDelivery.FullName;
                }
                // Update delivery status
                result = CardDeliveryContext.CardDeliveryUpdateStatus(orderCode, trackingData.status);
            }

            return result;
        }

        public static string convertCardDeliveryStatusGroup(string status)
        {
            string result = string.Empty;
            switch (status)
            {
                case CardDeliveryEnum.PHATTHANHCONG:
                    result = CardDeliveryEnum.THANHCONG;
                    break;

                case CardDeliveryEnum.THATLAC:
                    result = CardDeliveryEnum.CHUYENHOANVAHUY;
                    break;

                case CardDeliveryEnum.HUY:
                    result = CardDeliveryEnum.CHUYENHOANVAHUY;
                    break;

                case CardDeliveryEnum.TICHTHU:
                    result = CardDeliveryEnum.CHUYENHOANVAHUY;
                    break;

                case CardDeliveryEnum.CHOCHUYENHOAN:
                    result = CardDeliveryEnum.CHUYENHOANVAHUY;
                    break;

                case CardDeliveryEnum.DACHUYENHOAN:
                    result = CardDeliveryEnum.CHUYENHOANVAHUY;
                    break;

                case CardDeliveryEnum.DATIEPNHAN:
                    result = CardDeliveryEnum.DANGPHAT;
                    break;

                case CardDeliveryEnum.DALAYHANG:
                    result = CardDeliveryEnum.DANGPHAT;
                    break;

                case CardDeliveryEnum.DANGVANCHUYEN:
                    result = CardDeliveryEnum.DANGPHAT;
                    break;

                case CardDeliveryEnum.DANGDIPHAT:
                    result = CardDeliveryEnum.DANGPHAT;
                    break;

                case CardDeliveryEnum.CHOXULY:
                    result = CardDeliveryEnum.DANGPHAT;
                    break;

                default:
                    break;
            }
            return result == string.Empty ? status : result;
        }

        public static string convertCardDeliveryStatusName(string status)
        {
            string result = string.Empty;
            switch (status)
            {
                case CardDeliveryEnum.PHATTHANHCONG:
                    result = CardDeliveryEnum.VNPHATTHANHCONG;
                    break;

                case CardDeliveryEnum.THATLAC:
                    result = CardDeliveryEnum.VNTHATLAC;
                    break;

                case CardDeliveryEnum.HUY:
                    result = CardDeliveryEnum.VNHUY;
                    break;

                case CardDeliveryEnum.TICHTHU:
                    result = CardDeliveryEnum.VNTICHTHU;
                    break;

                case CardDeliveryEnum.CHOCHUYENHOAN:
                    result = CardDeliveryEnum.VNCHOCHUYENHOAN;
                    break;

                case CardDeliveryEnum.DACHUYENHOAN:
                    result = CardDeliveryEnum.VNDACHUYENHOAN;
                    break;

                case CardDeliveryEnum.DATIEPNHAN:
                    result = CardDeliveryEnum.VNDATIEPNHAN;
                    break;

                case CardDeliveryEnum.DALAYHANG:
                    result = CardDeliveryEnum.VNDALAYHANG;
                    break;

                case CardDeliveryEnum.DANGVANCHUYEN:
                    result = CardDeliveryEnum.VNDANGVANCHUYEN;
                    break;

                case CardDeliveryEnum.DANGDIPHAT:
                    result = CardDeliveryEnum.VNDANGDIPHAT;
                    break;

                case CardDeliveryEnum.CHOXULY:
                    result = CardDeliveryEnum.VNCHOXULY;
                    break;

                default:
                    break;
            }
            return result == string.Empty ? status : result;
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
            var cardList = CardDeliveryContext.QueryCardDelivery(phoneNumber);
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
            string subject = CustomerServiceEnum.SubjectReDelivery;
            string fieldDetail = CustomerServiceEnum.SubjectReDelivery;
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
            //bool resNotify = SendNotification(requestID, cifNumber, result);
            return result;
        }

        //Tạo ticket CRM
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
    }
}