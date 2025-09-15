using System.Collections.Generic;
using Plugins.CRMGateway.Enum;
using ServiceGateway.Core.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace Plugins.CRMGateway.Business
{
    public static class VisionBusiness
    {
        public static bool VerifyFace(
            string requestID, 
            string imageSelfie,
            string applicationNumber,
            out string responseData,
            out string responseCode,
            out string description)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("ImageSelfie", imageSelfie);
            dictionary.Add("ApplicationNumber", applicationNumber);

            RequestData requestInfo = new RequestData();
            requestInfo.RequestID = requestID;
            requestInfo.Function = FunctionAPIEnum.FaceVerify;
            requestInfo.Data = FunctionBase.Serialize(dictionary);

            ResponseData responseInfo = CoreBusiness.Execute(requestInfo);
            responseData = responseInfo.Data;
            responseCode = responseInfo.ResponseCode;
            description = responseInfo.Description;
            return responseInfo.ResponseCode == ResponseEnum.Success;
        }
    }
}