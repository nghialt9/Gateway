using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CustomerAppGateway.Business
{
    public static class MGM2Business
    {
        private const string MGMContentShareFunction = "ApplicationMGMContentShare";
        private const string MGMF0MembersQueryFunction = "ApplicationMGMF0MembersQuery";
        private const string MGMTopF0QueryFunction = "ApplicationMGMTopF0Query";
        private const string MGMF0IntroduceUserFunction = "ApplicationMGMF0IntroduceUser";

        public static bool ShareMGMContent(
            string requestID,
            object content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            return InvokeAPI(
                MGMContentShareFunction,
                requestID,
                FunctionBase.Serialize(content),
                out responseData,
                out responseCode,
                out description);
        }

        public static bool GetMGMF0Members(
            string requestID,
            object content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            return InvokeAPI(
                MGMF0MembersQueryFunction,
                requestID,
               FunctionBase.Serialize(content),
                out responseData,
                out responseCode,
                out description);
        }

        public static bool GetTopMGMF0(
          string requestID,
          object content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            return InvokeAPI(
                MGMTopF0QueryFunction,
                requestID,
                FunctionBase.Serialize(content),
                out responseData,
                out responseCode,
                out description);
        }

        public static bool MemberIntroduce(
            string requestID,
            object content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            return InvokeAPI(
                MGMF0IntroduceUserFunction,
                requestID,
                FunctionBase.Serialize(content),
                out responseData,
                out responseCode,
                out description);
        }

        private static bool InvokeAPI(
            string function,
            string requestID,
            string content,
            out object responseData,
            out string responseCode,
            out string description)
        {
            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = function;
            requestInfo.Data = content;

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;

            return responseInfo.ResponseCode == ResponseEnum.Success;
        }

    }
}