using System;
using System.Threading;
using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Functions;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;
using ServiceGateway.Model.Models;

namespace ServiceGateway.Core.Business
{
    public static class CoreBusiness
    {
        public static ResponseData Execute(RequestData requestInfo, bool isLinkRequest = true)
        {
            requestInfo.RequestDateTime = FunctionBase.GetCurrentDateTime();
            requestInfo.CultureCode = Thread.CurrentThread.CurrentCulture.Name;

            if (isLinkRequest)
            {
                // Swap Request ID
                requestInfo.LinkRequestID = requestInfo.RequestID;
                requestInfo.RequestID = $"LOCAL_{FunctionBase.GetGUID()}";

                LogController.LogTrace(
                    requestInfo.LinkRequestID,
                    requestInfo,
                    ContentEnum.JSON,
                    $"Execute {requestInfo.Function}");
            }

            // Log Start
            LogController.LogTrace(requestInfo);

            // Initialize Response
            ResponseData responseInfo = new ResponseData();
            responseInfo.RequestID = requestInfo.RequestID;
            responseInfo.Function = requestInfo.Function;
            responseInfo.ResponseCode = ResponseEnum.BadRequest;

            try
            {
                MasterFunction function = CoreController.GetFunctionHandler(requestInfo);
                if (function != null)
                {
                    function.Execute();
                    function.GetResponse(responseInfo);
                }
                else if (CoreController.ExecuteServiceHandler(requestInfo, out ResponseData result))
                {
                    responseInfo.Data = result.Data;
                    responseInfo.ResponseCode = result.ResponseCode;
                    responseInfo.Description = result.Description;
                }
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestInfo.RequestID, exception);
                responseInfo.ResponseCode = ResponseEnum.Error;
            }

            if (string.IsNullOrWhiteSpace(responseInfo.Description))
            {
                responseInfo.Description = ResponseEnum.GetDescription(responseInfo.ResponseCode);
            }

            // Log End
            if (isLinkRequest)
            {
                LogController.LogTrace(
                    requestInfo.LinkRequestID,
                    responseInfo,
                    ContentEnum.JSON,
                    $"Finish {requestInfo.Function} with Response Code = {responseInfo.ResponseCode}");
            }
            LogController.LogTrace(responseInfo);

            return responseInfo;
        }
    }
}