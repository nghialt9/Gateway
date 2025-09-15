using ServiceGateway.Log.Models;

namespace ServiceGateway.Log.Tables
{
    public static class RequestLogTable
    {
        public const string LogID = nameof(RequestLogData.LogID);
        public const string MerchantID = nameof(RequestLogData.MerchantID);
        public const string ChannelID = nameof(RequestLogData.ChannelID);
        public const string ClientUserName = nameof(RequestLogData.ClientUserName);
        public const string ChainKey = nameof(RequestLogData.ChainKey);
        public const string ChainValue = nameof(RequestLogData.ChainValue);
        public const string FunctionName = nameof(RequestLogData.FunctionName);
        public const string RequestID = nameof(RequestLogData.RequestID);
        public const string RequestDateTime = nameof(RequestLogData.RequestDateTime);
        public const string ResponseCode = nameof(RequestLogData.ResponseCode);
        public const string ResponseDateTime = nameof(RequestLogData.ResponseDateTime);
        public const string ResponseDescription = nameof(RequestLogData.ResponseDescription);
        public const string ResponseTime = nameof(RequestLogData.ResponseTime);
        public const string TotalTime = nameof(RequestLogData.TotalTime);
        public const string IsHasError = nameof(RequestLogData.IsHasError);
        public const string DateTimeCreate = nameof(RequestLogData.DateTimeCreate);
    }
}