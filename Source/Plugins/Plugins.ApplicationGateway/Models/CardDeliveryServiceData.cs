using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Models
{
    [Serializable]
    public class CardDeliveryServiceData
    {
        public CardDeliveryServiceData()
        {
        }

        public OrderInfo OrderInfo { get; set; } = new OrderInfo();

        public bool IsError { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public List<Errors> Errors { get; set; }
    }
   
    public class ExtraServices
    {
        public string ServiceID { get; set; }
        public string Type { get; set; }
    }
    public class Errors 
    {
        public string ErrorMessage { get; set; }
        public string PropertyName { get; set; }
    }
    public class OrderInfo
    {
        public int ClientHubID { get; set; }
        public string OrderCode { get; set; }
        public string SenderPhone { get; set; }
        public string SenderName { get; set; }
        public string SenderProvinceName { get; set; }
        public string SenderDistrictName { get; set; }
        public string SenderWardName { get; set; }
        public string SenderDetailAddress { get; set; }
        public string SenderAddress { get; set; }
        public string EPT { get; set; }
        public string EDT { get; set; }
        public string CustomerOrderDate { get; set; }
        public int CustomerPrice { get; set; }
        public int CustomerPrepay { get; set; }
        public string CustomerSOId { get; set; }
        public string ServiceTypeID { get; set; }
        public string ExternalCode { get; set; }
        public string ReceiverName { get; set; }
        public string ReceiverPhone { get; set; }
        public string ReceiverAddress { get; set; }
        public string ReceiverProvinceName { get; set; }
        public string ReceiverDistrictName { get; set; }
        public string ReceiverWardName { get; set; }
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; }
        public string MailerType { get; set; }
        public int CODAmount { get; set; }
        public int FromLat { get; set; }
        public int FromLng { get; set; }
        public int ToLat { get; set; }
        public int ToLng { get; set; }
        public int SpecialInstructionId { get; set; }
        public int InformFee { get; set; }
        public string RealWeight { get; set; }
        public List<ExtraServices> ExtraServices { get; set; } = new List<ExtraServices>();

    }

}