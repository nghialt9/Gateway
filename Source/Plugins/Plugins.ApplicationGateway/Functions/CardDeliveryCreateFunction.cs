using Plugins.ApplicationGateway.Business;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Services;
using ServiceGateway.Core.Functions;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Functions
{
    public class CardDeliveryCreateFunction : MasterFunction
    {
        public override void Execute()
        {
            string externalCode = GetFieldValue(PluginFieldEnum.CardDeliveryExternalCode);
            string fullName = GetFieldValue(PluginFieldEnum.CardDeliveryFullName);
            string address = GetFieldValue(PluginFieldEnum.CardDeliveryAddress);
            string phoneNumber = GetFieldValue(PluginFieldEnum.CardDeliveryPhoneNumber);
            string ward = GetFieldValue(PluginFieldEnum.CardDeliveryWard);
            string district = GetFieldValue(PluginFieldEnum.CardDeliveryDistrict);
            string province = GetFieldValue(PluginFieldEnum.CardDeliveryProvince);
            string fileName = GetFieldValue(PluginFieldEnum.CardDeliveryFileName);

            if (string.IsNullOrWhiteSpace(externalCode))
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }
            var cardDelivery = CardDeliveryBusiness.CheckCardDelivery(externalCode);

            if (cardDelivery != null)
            {
                ResponseCode = ResponseEnum.BadRequest;
                return;
            }

            CardDeliveryData request = new CardDeliveryData()
            {
                ExternalCode = externalCode,
                FullName = fullName,
                Address = address,
                PhoneNumber = phoneNumber,
                Ward = ward,
                District = district,
                Province = province,
                FileName = fileName,
            };

            if (CardDeliveryBusiness.CreateCardDelivery(RequestID, request, out Description))
            {
                CardDeliveryBusiness.DopOrderReceive(RequestID, externalCode, phoneNumber);
                ResponseCode = ResponseEnum.Success;
                return;
            }
        }
    }
}