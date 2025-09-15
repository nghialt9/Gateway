using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;

using Plugins.VisionGateway.Enum;
using Plugins.VisionGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.VisionGateway.Services
{
    public class EyeQTechService : MasterService
    {
        private static readonly string OCRUrl;
        private static readonly string OCRAccessToken;

        private static readonly string FaceRecognizeUrl;
        private static readonly string FaceRecognizeAccessToken;

        private static readonly string FaceRegisterUrl;
        private static readonly string FaceRegisterAccessToken;

        private static readonly string FaceRegisterByOpIDUrl;
        private static readonly string FaceRegisterByOpIDAccessToken;

        private static readonly string KYCMatchUrl;
        private static readonly string KYCMatchAccessToken;

        private static readonly string KYCVerifyUrl;
        private static readonly string KYCVerifyAccessToken;

        private static readonly string OrganizationCode;

        static EyeQTechService()
        {
            OrganizationCode = PluginSetting.Get(PluginSettingEnum.EyeQTechOrganizationCode);

            OCRUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechOCRUrl);
            OCRAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechOCRToken);

            FaceRecognizeUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRecognizeUrl);
            FaceRecognizeAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRecognizeToken);

            FaceRegisterUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRegisterUrl);
            FaceRegisterAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRegisterToken);

            FaceRegisterByOpIDUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRegisterByOpIDUrl);
            FaceRegisterByOpIDAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechFaceRegisterByOpIDToken);

            KYCMatchUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechKYCMatchUrl);
            KYCMatchAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechKYCMatchToken);

            KYCVerifyUrl = PluginSetting.Get(PluginSettingEnum.EyeQTechKYCVerifyUrl);
            KYCVerifyAccessToken = PluginSetting.Get(PluginSettingEnum.EyeQTechKYCVerifyToken);
        }

        public EyeQTechService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;
        }

        public bool RequestOCR(
            List<OCRImageData> images, 
            out string responseBody, 
            out string responseStatus)
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (OCRImageData image in images)
                {
                    if (image?.ImageContent != null &&
                        image.ImageContent.Length > 0)
                    {
                        ByteArrayContent imageContent = new ByteArrayContent(image.ImageContent);
                        imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");

                        form.Add(imageContent, image.ImageName, image.ImageName + ".jpg");
                    }
                }

                StringContent readQR = new StringContent("true");
                form.Add(readQR, "read_qr");
                StringContent readMRZ = new StringContent("true");
                form.Add(readMRZ, "read_mrz");

                bool result = Post(OCRUrl, form, OCRAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }

        public bool RecognizeFace(
            List<FaceImageData> images,
            out string responseBody,
            out string responseStatus) // here
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (FaceImageData image in images)
                {
                    ByteArrayContent imageContent = new ByteArrayContent(image.Content);
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    form.Add(imageContent, image.ParameterKey, image.FileName);
                }

                StringContent organization = new StringContent(OrganizationCode);
                form.Add(organization, "organization");

                bool result = Post(FaceRecognizeUrl, form, FaceRecognizeAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }

        public bool RegisterFace(
            List<FaceImageData> images,
            string aliasID,
            out string responseBody,
            out string responseStatus)
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (FaceImageData image in images)
                {
                    ByteArrayContent imageContent = new ByteArrayContent(image.Content);
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    form.Add(imageContent, image.ParameterKey, image.FileName);
                }

                StringContent aliasIDContent = new StringContent(aliasID);
                form.Add(aliasIDContent, "alias_id");

                StringContent organization = new StringContent(OrganizationCode);
                form.Add(organization, "organization");

                bool result = Post(FaceRegisterUrl, form, FaceRegisterAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }
        public bool RegisterFaceByOpID(
            string aliasID,
            string opID,
            out string responseBody,
            out string responseStatus)
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();

                StringContent opIDContent = new StringContent(opID);
                form.Add(opIDContent, "op_id");

                StringContent aliasIDContent = new StringContent(aliasID);
                form.Add(aliasIDContent, "alias_id");

                StringContent organization = new StringContent(OrganizationCode);
                form.Add(organization, "organization");

                bool result = Post(FaceRegisterByOpIDUrl, form, FaceRegisterByOpIDAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }

        public bool RequestKYC(
            List<FaceImageData> images,
            out string responseBody,
            out string responseStatus)
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (FaceImageData image in images)
                {
                    ByteArrayContent imageContent = new ByteArrayContent(image.Content);
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    form.Add(imageContent, image.ParameterKey, image.FileName);
                }

                bool result = Post(KYCMatchUrl, form, KYCMatchAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }

        public bool VerifyFace(
            List<FaceImageData> images,
            string applicationNumber,
            out string responseBody,
            out string responseStatus)
        {
            try
            {
                MultipartFormDataContent form = new MultipartFormDataContent();
                foreach (FaceImageData image in images)
                {
                    ByteArrayContent imageContent = new ByteArrayContent(image.Content);
                    imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
                    form.Add(imageContent, image.ParameterKey, image.FileName);
                }

                StringContent aliasIDContent = new StringContent(applicationNumber);
                form.Add(aliasIDContent, "alias_id");

                StringContent organization = new StringContent(OrganizationCode);
                form.Add(organization, "organization");

                bool result = Post(KYCVerifyUrl, form, KYCVerifyAccessToken);
                responseBody = ResponseBody;
                responseStatus = HttpStatusCode.ToString();

                return result;
            }
            catch (Exception e)
            {
                LogController.LogError(e.Message);

                responseBody = e.Message;
                responseStatus = ResponseEnum.BadRequest;
                return false;
            }
        }
    }
}