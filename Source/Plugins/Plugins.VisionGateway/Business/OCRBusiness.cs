using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;
using Plugins.VisionGateway.Providers;
using Plugins.VisionGateway.Services;

using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Business
{
    public static class OCRBusiness
    {
        private static readonly Semaphore SemaphoreDownload = new Semaphore(4, 10, FunctionBase.GetGUID());

        private static Thread SpawnThreadDownload(ThreadStart threadStart)
        {
            SemaphoreDownload.WaitOne();
            return new Thread(threadStart);
        }

        private static void DownloadDocuments(List<OCRImageData> images)
        {
            CountdownEvent countdownEvent = new CountdownEvent(images.Count);

            foreach (OCRImageData image in images)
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

        private static void DownloadDocument(OCRImageData imageData)
        {
            try
            {
                AmazonBusiness.GetPreSignedUrl(imageData.Link, out string preSignedUrl);
                byte[] content = FunctionBase.Download(preSignedUrl);

                if (content != null && 
                    content.Length > 0)
                {
                    imageData.ImageContent = content;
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


        public static bool RequestIdentityOCR(
            OCRRecordData record,
            out string message)
        {
            message = string.Empty;

            //1. Save OCR request
            record.DateTimeCreate = FunctionBase.GetDateTimeModify();
            VisionContext.InsertOCRRecord(record);

            //2. download img and convert to byte[]
            List<OCRImageData> images = record.ToOCRImages();
            DownloadDocuments(images);

            // Validate image content
            foreach (OCRImageData image in images)
            {
                if (image.ImageContent == null ||
                    image.ImageContent.Length <= 0)
                {
                    message = "Image URL invalid.";
                    record.ResponseStatus = ResponseEnum.BadRequest;
                    record.ResponseCode = ResponseEnum.BadRequest;
                    record.ResponseMessage = message;

                    VisionContext.UpdateOCRRecord(record);

                    return false;
                }
            }
           
            //3. call to vendor api
            bool result = new EyeQTechService(record.RequestID)
                .RequestOCR(images, out string responseBody, out string responseStatus);


            OCRResponseData response = null;
            if (result)
            {
                response = FunctionBase.Deserialize<OCRResponseData>(responseBody);

                if (response?.Data != null)
                {
                    OCRData data = response.Data;

                    record.FullName = data.FullName;
                    record.IdentityNumber = data.IdentityNumber;
                    record.Gender = data.Gender;
                    record.Birthday = data.Birthday;
                    record.DateOfBirth = data.DateOfBirth;
                    record.FullAddress = data.FullAddress;
                    record.DateIssue = data.DateIssue;
                    record.DateExpire = data.DateExpire;
                    record.IssuePlace = data.IssuePlace;
                    record.Characteristic = data.Characteristic;
                    record.Ethnic = data.Ethnic;
                    record.Religion = data.Religion;
                    record.CardType = data.CardType;
                    record.Nation = data.Nation;
                    record.HomeTown = data.HomeTown;
                }
            }

            record.Vendor = "EyeQTech";
            record.ResponseData = responseBody;
            record.ResponseStatus = responseStatus;
            record.ResponseMessage = response?.Message;

            VisionContext.UpdateOCRRecord(record);

            message = EyeQTechResponseEnum.GetDescription(response?.Code, response?.Message);
            return response?.Data != null;
        }

        public static int ConvertToDateTimeInt(string value)
        {
            value = (value + string.Empty)
                .Replace("/", "")
                .Replace("-", "")
                .Replace(":", "");

            if (string.IsNullOrWhiteSpace(value) ||
                value == "N/A" ||
                FunctionBase.IsInArray(value.Length, 6, 8) == false)
            {
                return 0;
            }

            bool isFullDate = value.Length == 8;
            string pattern = isFullDate ? DateTimePatternEnum.Date : DateTimePatternEnum.MonthYear;

            bool result = DateTime.TryParseExact(value, pattern, 
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime dateResult);

            if (result == false)
            {
                return 0;
            }

            pattern = isFullDate ? PatternEnum.Date : PatternEnum.YearMonth;
            return int.Parse(dateResult.ToString(pattern));
        }
    }
}