using ServiceGateway.Core.Business;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class VideoCallBusiness
    {
        public static bool UpdateTicket(
            string requestID, 
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "ApplicationTicketUpdate";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool ValidateTicket(
            string requestID,
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "ApplicationTicketValidate";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool CompleteTicket(
            string requestID,
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "ApplicationTicketComplete";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool ConnectTicket(
            string requestID,
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "ApplicationTicketConnect";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

        public static bool LocateTicket(
            string requestID,
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = "ApplicationTicketLocate";
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}
