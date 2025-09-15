using System.Collections.Generic;
using Plugins.CMSGateway.Enum;
using Plugins.CMSGateway.Models;

using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CMSGateway.Business
{
    public static class CRMBusiness
    {
        public static bool SaveTicket(
            string requestID,
            string ticketType,
            string cifNumber,
            string applicationNumber,
            string subject,
            string fieldDetail,
            string note,
            string cardStatusChange,
            string desc,
            out string responseCode,
            out string description)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add(PluginFieldEnum.CIFNumber, cifNumber);
            data.Add(PluginFieldEnum.ApplicationNumber, applicationNumber);
            data.Add(PluginFieldEnum.Subject, subject);
            data.Add(PluginFieldEnum.FieldDetail, fieldDetail);
            data.Add(PluginFieldEnum.Note, note);
            data.Add(PluginFieldEnum.TicketType, ticketType);
            data.Add(PluginFieldEnum.CardStatusChange, cardStatusChange);
            data.Add(PluginFieldEnum.Description, desc);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.CRMCreateTicketFromVapp;
            requestInfo.Data = FunctionBase.Serialize(data);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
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
    }
}