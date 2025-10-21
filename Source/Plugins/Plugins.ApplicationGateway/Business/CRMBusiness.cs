using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Models.Card;
using Plugins.ApplicationGateway.Models.CRM;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Business
{
    public class CRMBusiness
    {
        public static bool NumberOfLockUnlockRequest(
            string requestID,
            string cifNumber,       
            string ticketType,
            out NumberLockUnlockCardData number,
            out string responseCode,
            out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMGetNumberLockUnlockCard;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            number = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                number = FunctionBase.Deserialize<NumberLockUnlockCardData>(responseInfo.Data);
            }

            return result;
        }

        public static bool CreateTicketFromVAPP(
           string requestID,
           CreateTicketRequestData requestData,
           out object outcome,
           out string responseCode,
           out string description)
        {
            outcome = null;
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, requestData.CIFNumber);
            data.Add(PluginFieldEnum.AccountNumber, requestData.AccountNumber);
            data.Add(PluginFieldEnum.Subject, requestData.Subject);
            data.Add(PluginFieldEnum.FieldDetail, requestData.FieldDetail);
            data.Add(PluginFieldEnum.Note, requestData.Note);
            data.Add(PluginFieldEnum.TicketType, requestData.TicketType);
            data.Add(PluginFieldEnum.CardStatusChange, requestData.CardStatusChange);
            data.Add(PluginFieldEnum.Description, requestData.Description);
            data.Add(PluginFieldEnum.PlasticType, requestData.PlasticType);
            data.Add(PluginFieldEnum.IsLivenessCheck, requestData.IsLivenessCheck);
            data.Add(PluginFieldEnum.LivenessCheckRequestID, requestData.LivenessCheckRequestID);
            data.Add(PluginFieldEnum.LivenessCheckType, requestData.LivenessCheckType);
            data.Add(PluginFieldEnum.Documents, requestData.Documents);
            data.Add(PluginFieldEnum.DeviceID, requestData.DeviceID);
            data.Add(PluginFieldEnum.Latitude, requestData.Latitude);
            data.Add(PluginFieldEnum.Longitude, requestData.Longitude);
            data.Add(PluginFieldEnum.CurrentAddress, requestData.CurrentAddress);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                CRMResponseTicketData ticketData = FunctionBase.Deserialize<CRMResponseTicketData>(responseInfo.Data);
                outcome = new { callingID = ticketData.ID };
            }
            return result;
        }

        public static bool GetTicket(
          string requestID,
          string cifNumber,
          string ticketType,
          out TicketData ticket,
          out string responseCode,
          out string description)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.TicketType, ticketType);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMTicketQuery;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            ticket = null;
            bool result = responseInfo.ResponseCode == ResponseEnum.Success;
            if (result)
            {
                ticket = FunctionBase.Deserialize<TicketData>(responseInfo.Data);
            }

            return result;
        }
    }
}