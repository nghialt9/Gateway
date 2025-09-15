using System;
using System.Collections.Generic;
using System.Threading;
using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;
using Plugins.VisionGateway.Providers;
using Plugins.VisionGateway.Services;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;

namespace Plugins.VisionGateway.Business
{
    public static class KYCBusiness
    {
        private static readonly Semaphore SemaphoreDownload = new Semaphore(4, 10, FunctionBase.GetGUID());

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

        private static List<FaceImageData> PrepareData(KYCRecordData record)
        {
            // Insert database
            VisionContext.InsertKYCRecord(record);

            // Download Images async
            List<FaceImageData> images = record.ToImages();
            DownloadDocuments(images);

            return images;
        }

        public static bool RequestKYC(KYCRecordData record)
        {
            List<FaceImageData> images = PrepareData(record);

            // Call API KYCMatch
            bool result = new EyeQTechService(record.RequestID)
                .RequestKYC(
                    images, 
                    out string responseBody,
                    out string responseStatus);

            record.ResponseData = responseBody;
            record.ResponseStatus = responseStatus;

            if (result)
            {
                KYCMatchResponseData response =
                    FunctionBase.Deserialize<KYCMatchResponseData>(responseBody);

                record.Result = response.Result;
                record.ScorePercent = response.ScorePercent;
                record.ScoreConfident = response.ScoreConfident;
            }

            // Update result
            VisionContext.UpdateKYCRecord(record);

            return result;
        }

        public static bool VerifyFace(KYCRecordData record)
        {
            List<FaceImageData> images = PrepareData(record);

            // Call API Register
            bool result = new EyeQTechService(record.RequestID)
                .VerifyFace(
                    images, 
                    record.ApplicationNumber,
                    out string responseBody,
                    out string responseStatus);

            record.ResponseStatus = responseStatus;
            record.ResponseData = responseBody;

            if (result)
            {
                KYCVerifyResponseData response =
                    FunctionBase.Deserialize<KYCVerifyResponseData>(responseBody);

                record.Result = response.Result;
                record.ResponseMessage = response.Message;
                record.ResponseCode = response.Code;

                int percentScore = 0;
                double confidentScore = 0;
                if (FunctionBase.IsInArray(response.Code + string.Empty,
                        EyeQTechResponseEnum.Successful, EyeQTechResponseEnum.NotRegisterYet))
                {
                    double.TryParse(response.ConfidentScore, out confidentScore);
                    percentScore = Convert.ToInt32(Math.Round(confidentScore * 100));
                }

                record.ScorePercent = percentScore;
                record.ScoreConfident = confidentScore;
            }

            // Update result
            VisionContext.UpdateKYCRecord(record);

            return result && FunctionBase.IsInArray(record.ResponseCode + string.Empty,
                EyeQTechResponseEnum.Successful, EyeQTechResponseEnum.NotRegisterYet);
        }
    }
}