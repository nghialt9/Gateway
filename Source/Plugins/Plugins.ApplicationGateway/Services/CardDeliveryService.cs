using Newtonsoft.Json;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.DOP;
using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Plugins.ApplicationGateway.Services
{
    public class CardDeliveryService : MasterService
    {
        private static readonly string CardDeliveryUserName;
        private static readonly string CardDeliveryPassword;
        private static readonly string CardDeliveryTokenURL;
        private static readonly int CardDeliveryClientHubId;
        private static readonly string CardDeliveryClientId;
        private static readonly string CardDeliveryCreateOrderURL;
        private static readonly string CardDeliveryUpdateOrderURL;
        private static readonly string CardDeliveryDeleteOrderURL;
        private static readonly string CardDeliveryServiceTypeID;
        private static readonly string CardDeliverySenderPhone;
        private static readonly string CardDeliverySenderName;
        private static readonly string CardDeliverySenderProvinceName;
        private static readonly string CardDeliverySenderDistrictName;
        private static readonly string CardDeliverySenderWardName;
        private static readonly string CardDeliverySenderAddress;
        private static readonly string CardDeliverySenderDetailAddress;
        private static readonly int CardDeliveryQuantity;
        private static readonly string CardDeliveryMailerType;
        private static readonly int CardDeliverySpecialInstructionId;
        private static readonly InsensitiveList CardDeliveryExtraServicesIds;
        private static readonly string CardDeliveryTrackingURL;
        private static readonly string CardDeliveryApiKey;
        private static readonly string CardDeliveryRealWeight;
        private static readonly int CardDeliveryInformFee;
        private static readonly string DOPOrderReceiveUrl;
        private static readonly string DOPGetTokenUrl;
        private static readonly string DOPClientId;
        private static readonly string DOPClientSecret;
        private static readonly string DOPGrantType;

        static CardDeliveryService()
        {
            CardDeliveryUserName = PluginSetting.Get(PluginSettingEnum.CardDeliveryUserName);
            CardDeliveryPassword = PluginSetting.Get(PluginSettingEnum.CardDeliveryPassword);
            CardDeliveryTokenURL = PluginSetting.Get(PluginSettingEnum.CardDeliveryGetTokenURL);
            CardDeliveryClientHubId = PluginSetting.Get<int>(PluginSettingEnum.CardDeliveryClientHubId);
            CardDeliveryClientId = PluginSetting.Get(PluginSettingEnum.CardDeliveryGetClientId);

            CardDeliveryServiceTypeID = PluginSetting.Get(PluginSettingEnum.CardDeliveryServiceTypeID);
            CardDeliveryCreateOrderURL = PluginSetting.Get(PluginSettingEnum.CardDeliveryCreateOrder);
            CardDeliveryUpdateOrderURL = PluginSetting.Get(PluginSettingEnum.CardDeliveryUpdateOrder);
            CardDeliveryDeleteOrderURL = PluginSetting.Get(PluginSettingEnum.CardDeliveryDeleteOrder);

            CardDeliverySenderPhone = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderPhone);
            CardDeliverySenderName = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderName);
            CardDeliverySenderProvinceName = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderProvinceName);
            CardDeliverySenderDistrictName = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderDistrictName);
            CardDeliverySenderWardName = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderWardName);
            CardDeliverySenderAddress = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderAddress);
            CardDeliverySenderDetailAddress = PluginSetting.Get(PluginSettingEnum.CardDeliverySenderDetailAddress);

            CardDeliveryQuantity = PluginSetting.Get<int>(PluginSettingEnum.CardDeliveryQuantity);
            CardDeliveryMailerType = PluginSetting.Get(PluginSettingEnum.CardDeliveryMailerType);
            CardDeliverySpecialInstructionId = PluginSetting.Get<int>(PluginSettingEnum.CardDeliverySpecialInstructionId);

            CardDeliveryExtraServicesIds = PluginSetting.Get<InsensitiveList>(PluginSettingEnum.CardDeliveryExtraServicesIds);
            CardDeliveryTrackingURL = PluginSetting.Get(PluginSettingEnum.CardDeliveryTrackingURL);
            CardDeliveryApiKey = PluginSetting.Get(PluginSettingEnum.CardDeliveryApiKey);
            CardDeliveryRealWeight = PluginSetting.Get(PluginSettingEnum.CardDeliveryRealWeight);
            CardDeliveryInformFee = PluginSetting.Get<int>(PluginSettingEnum.CardDeliveryInformFee);

            DOPOrderReceiveUrl = PluginSetting.Get(PluginSettingEnum.DOPOrderReceiveUrl);
            DOPGetTokenUrl = PluginSetting.Get(PluginSettingEnum.DOPGetTokenUrl);
            DOPClientId = PluginSetting.Get(PluginSettingEnum.DOPClientId);
            DOPClientSecret = PluginSetting.Get(PluginSettingEnum.DOPClientSecret);
            DOPGrantType = PluginSetting.Get(PluginSettingEnum.DOPGrantType);
        }

        public CardDeliveryService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
        }

        public bool GetTrackingCardDelivery(
            string orderCode,
            out string responseCode,
            out CardDeliveryTrackingData response)
        {
            response = null;
            string responseBody = Get(CardDeliveryTrackingURL + "?ordercode=" + orderCode + "&apikey=" + CardDeliveryApiKey);
            responseCode = HttpStatusCode.ToString();

            try
            {
                response = FunctionBase.Deserialize<CardDeliveryTrackingData>(responseBody);
                return HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(RequestID, exception);
                return false;
            }
        }

        public string CreateOrder(CardDeliveryData request)
        {
            try
            {
                CardDeliveryServiceData service = new CardDeliveryServiceData();
                service.OrderInfo.ClientHubID = CardDeliveryClientHubId;
                service.OrderInfo.SenderPhone = CardDeliverySenderPhone;
                service.OrderInfo.SenderName = CardDeliverySenderName;
                service.OrderInfo.SenderProvinceName = CardDeliverySenderProvinceName;
                service.OrderInfo.SenderDistrictName = CardDeliverySenderDistrictName;
                service.OrderInfo.SenderWardName = CardDeliverySenderWardName;
                service.OrderInfo.SenderDetailAddress = CardDeliverySenderDetailAddress;
                service.OrderInfo.SenderAddress = CardDeliverySenderAddress;
                service.OrderInfo.ExternalCode = request.ExternalCode;
                service.OrderInfo.ReceiverName = request.FullName;
                service.OrderInfo.ReceiverPhone = request.PhoneNumber;
                service.OrderInfo.ReceiverAddress = request.Address;
                service.OrderInfo.ReceiverProvinceName = request.Province;
                service.OrderInfo.ReceiverDistrictName = request.District;
                service.OrderInfo.ReceiverWardName = request.Ward;
                service.OrderInfo.ServiceTypeID = CardDeliveryServiceTypeID;
                service.OrderInfo.Quantity = CardDeliveryQuantity;
                service.OrderInfo.MailerType = CardDeliveryMailerType;
                service.OrderInfo.SpecialInstructionId = CardDeliverySpecialInstructionId;
                service.OrderInfo.RealWeight = CardDeliveryRealWeight;
                service.OrderInfo.InformFee = CardDeliveryInformFee;

                foreach (string cardDeliveryExtraServicesId in CardDeliveryExtraServicesIds)
                {
                    service.OrderInfo.ExtraServices.Add(new ExtraServices { ServiceID = cardDeliveryExtraServicesId, Type = "2" });
                }

                string value = FunctionBase.Serialize(new CardDeliveryServiceData { OrderInfo = service.OrderInfo });
                value = Post(CardDeliveryCreateOrderURL, value);
                service = FunctionBase.Deserialize<CardDeliveryServiceData>(value);
                if (service.ErrorCode == "6")
                {
                    return service.ErrorMessage;
                }
                return "0";
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                return null;
            }
        }

        public DOPOrderReceiveResponse DOPOrderReceive(string requestID, string orderCode, string phoneNumber)
        {
            DOPOrderReceiveResponse orderReceiveResponse = new DOPOrderReceiveResponse();
            try
            {
                string accessToken = DOPGetTokenAsync().Result;
                string datetime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                string request = FunctionBase.Serialize(new DOPOrderReceiveRequest { OrderCode = orderCode, PhoneNumber = phoneNumber, RequestDateTime = datetime, RequestId = requestID });
                string authorization = string.Format("Bearer {0}", accessToken);
                Headers.Add("Authorization", authorization);
                orderReceiveResponse = FunctionBase.Deserialize<DOPOrderReceiveResponse>(Post(DOPOrderReceiveUrl, request));
                LogController.LogInfo($"DOP Order Receive : {FunctionBase.Serialize(orderReceiveResponse)}");
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
            }
            return orderReceiveResponse;
        }

        public static async Task<string> DOPGetTokenAsync()
        {
            string responseBody = string.Empty;
            try
            {
                HttpClient client = new HttpClient();
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, DOPGetTokenUrl);
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("client_id", DOPClientId),
                    new KeyValuePair<string, string>("client_secret", DOPClientSecret),
                    new KeyValuePair<string, string>("grant_type", DOPGrantType)
                });
                request.Content = content;
                HttpResponseMessage response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                LogController.LogInfo($"DOP Get Token Response : {FunctionBase.Serialize(response)}");
                responseBody = await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
            }
            return JsonConvert.DeserializeObject<DOPGetTokenResponse>(responseBody).access_token;
        }

        public string UpdateOrder(CardDeliveryData request)
        {
            try
            {
                CardDeliveryServiceData service = new CardDeliveryServiceData();
                service.OrderInfo.ClientHubID = CardDeliveryClientHubId;
                service.OrderInfo.OrderCode = request.ExternalCode;
                service.OrderInfo.ReceiverName = request.FullName;
                service.OrderInfo.ReceiverPhone = request.PhoneNumber;
                service.OrderInfo.ReceiverAddress = request.Address;
                service.OrderInfo.ReceiverProvinceName = string.IsNullOrEmpty(request.Province) ? "Hồ Chí Minh" : request.Province;
                service.OrderInfo.ReceiverDistrictName = string.IsNullOrEmpty(request.District) ? "Bình Thạnh" : request.District;
                service.OrderInfo.ReceiverWardName = string.IsNullOrEmpty(request.Ward) ? "15" : request.Ward; ;
                service.OrderInfo.ServiceTypeID = CardDeliveryServiceTypeID;
                // service.OrderInfo.InformFee = "1000";
                string value = FunctionBase.Serialize(new CardDeliveryServiceData { OrderInfo = service.OrderInfo });
                value = Post(CardDeliveryUpdateOrderURL, value);
                service = FunctionBase.Deserialize<CardDeliveryServiceData>(value);
                if (service.ErrorCode == "6")
                {
                    return service.ErrorMessage;
                }
                return "0";
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                return null;
            }
        }

        public string DeleteOrder(string ExternalCode)
        {
            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add("OrderCode", ExternalCode);
                string value = FunctionBase.Serialize(data);
                value = Post(CardDeliveryDeleteOrderURL, value);
                CardDeliveryServiceData service = FunctionBase.Deserialize<CardDeliveryServiceData>(value);
                if (service.IsError)
                {
                    return service.ErrorMessage;
                }
                return "0";
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                return null;
            }
        }

        public bool GetToken()
        {
            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data.Add("UserName", CardDeliveryUserName);
                data.Add("Password", CardDeliveryPassword);
                string request = FunctionBase.Serialize(data);
                string result = Post(CardDeliveryTokenURL, request);
                var response = FunctionBase.Deserialize<CardDeliveryTokenData>(result);
                if (response == null)
                {
                    return false;
                }
                if (!response.IsError)
                {
                    Headers.Add("ClientID", CardDeliveryClientId);
                    Headers.Add("token", response.Token);
                }
                return !response.IsError;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);
                return false;
            }
        }
    }
}