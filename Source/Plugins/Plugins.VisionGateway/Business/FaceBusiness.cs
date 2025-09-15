using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;
using Plugins.VisionGateway.Providers;
using Plugins.VisionGateway.Services;

using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.VisionGateway.Business
{
    public static class FaceBusiness
    {
        private static readonly Semaphore SemaphoreDownload =
            new Semaphore(4, 10, FunctionBase.GetGUID());

        private static Thread SpawnThreadDownload(ThreadStart threadStart)
        {
            SemaphoreDownload.WaitOne();
            return new Thread(threadStart);
        }

        private static void DownloadDocuments(List<FaceImageData> images)
        {
            CountdownEvent countdownEvent = new CountdownEvent(images.Count);

            foreach (FaceImageData image in images)
            {
                Thread thread = SpawnThreadDownload(() =>
                {
                    DownloadDocument(image);
                    countdownEvent.Signal();
                });
                thread.Start();
            }

            countdownEvent.Wait();
        }

        private static void DownloadDocument(FaceImageData imageData)
        {
            try
            {
                AmazonBusiness.GetPreSignedUrl(imageData.Link, out string preSignedUrl);
                byte[] content = FunctionBase.Download(preSignedUrl);

                if (content != null &&
                    content.Length > 0)
                {
                    imageData.Content = content;
                }
            }
            catch (Exception exception)
            {
                LogController.LogError(exception);
            }
            finally
            {
                SemaphoreDownload.Release();
            }
        }

        public static bool SearchFace(FaceRecordData record, out string message)
        {
            // Insert database
            record.Records = new List<FaceRecordDetailData>();
            VisionContext.InsertFaceRecord(record);

            // Download Images async
            List<FaceImageData> images = record.ToImages();
            DownloadDocuments(images);

            // Face recognize
            bool result = RecognizeFace(record, images, out message, out string opID);
            bool isRegisterFace = result &&
                                  record.ApplicationNumber != record.Records.First().AliasID;

            // Face register
            if (isRegisterFace)
            {
                // Async update DB
                TaskData registerTask = new TaskData(
                    record.RequestID,
                    "Register face",
                    () =>
                    {
                        RegisterFaceByOpID(record, opID);
                    }
                );
                TaskController.Enqueue(registerTask);
            }

            return result;
        }

        private static bool RecognizeFace(
            FaceRecordData record, 
            List<FaceImageData> images,
            out string message, out string opID)
        {
            // Call API Recognize
            bool result = new EyeQTechService(record.RequestID)
                .RecognizeFace(
                    images, 
                    out string responseBody,
                    out string responseStatus);

            opID = string.Empty;
            message = string.Empty;
            FaceRecordDetailData item = new FaceRecordDetailData();
            item.API = "FaceRecognize";
            item.ApplicationNumber = record.ApplicationNumber;
            item.DateTimeCreate = FunctionBase.GetDateTimeModify();
            item.ResponseData = responseBody;
            item.ResponseStatus = responseStatus;

            if (result)
            {
                FaceRecognizeResponseData response =
                    FunctionBase.Deserialize<FaceRecognizeResponseData>(responseBody);
                opID = response.OpID;
                item.OpID = response.OpID;
                item.ResponseCode = response.Code;
                item.ResponseMessage = response.Message;

                if (response.Data != null)
                {
                    item.AliasID = response.Data.AliasID;
                    item.PossibleIDs = FunctionBase.Serialize(response.Data.PossibleIDs);
                }

                message = EyeQTechResponseEnum.GetDescription(response.Code, response.Message);
            }

            // Update result
            record.IsRegister = string.IsNullOrWhiteSpace(item.AliasID) == false;
            record.Records.Add(item);
            VisionContext.UpdateFaceRecord(record);

            return result &&
                   FunctionBase.IsInArray(
                       item.ResponseCode, 
                       EyeQTechResponseEnum.Successful,
                       EyeQTechResponseEnum.NotRegisterYet);
        }

        private static bool RegisterFace(FaceRecordData record, List<FaceImageData> images)
        {
            // Call API Register
            bool result = new EyeQTechService(record.RequestID)
                .RegisterFace(
                    images, 
                    record.ApplicationNumber,
                    out string responseBody,
                    out string responseStatus);

            FaceRegisterResponseData response = 
                FunctionBase.Deserialize<FaceRegisterResponseData>(responseBody);
            
            FaceRecordDetailData item = new FaceRecordDetailData();
            item.ApplicationNumber = record.ApplicationNumber;
            item.API = "FaceRegister";
            item.OpID = string.Empty;
            item.AliasID = string.Empty;
            item.Warning = string.Empty;
            item.ResponseData = responseBody;
            item.ResponseStatus = responseStatus;

            if (response != null)
            {
                item.ResponseCode = response.Code;
                item.ResponseMessage = response.Message;
                record.IsRegister = response.Code == EyeQTechResponseEnum.Successful;
            }

            record.Records.Add(item);
            VisionContext.UpdateFaceRecord(record);

            return result;
        }
        private static bool RegisterFaceByOpID(FaceRecordData record, string opID)
        {
            // Call API RegisterFaceByOpID
            bool result = new EyeQTechService(record.RequestID)
                .RegisterFaceByOpID(
                    record.ApplicationNumber,
                    opID,
                    out string responseBody,
                    out string responseStatus);

            FaceRegisterResponseData response =
                FunctionBase.Deserialize<FaceRegisterResponseData>(responseBody);

            FaceRecordDetailData item = new FaceRecordDetailData();
            item.ApplicationNumber = record.ApplicationNumber;
            item.API = "FaceRegister";
            item.OpID = opID;
            item.AliasID = string.Empty;
            item.Warning = string.Empty;
            item.ResponseData = responseBody;
            item.ResponseStatus = responseStatus;

            if (response != null)
            {
                item.AliasID = response.AliasID;
                item.Warning = response.Warning;
                item.ResponseCode = response.Code;
                item.ResponseMessage = response.Message;
                record.IsRegister = response.Code == EyeQTechResponseEnum.Successful;
            }

            record.Records.Add(item);
            VisionContext.UpdateFaceRecord(record);

            return result;
        }
    }
}