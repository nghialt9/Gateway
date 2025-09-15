using System;
using System.Collections.Generic;
using Plugins.EContractGateway.Business;
using Plugins.EContractGateway.Enum;
using Plugins.EContractGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Core.Services;
using ServiceGateway.Library.Business;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using ServiceGateway.Model.Enum;

namespace Plugins.EContractGateway.Services
{
    public class SavisService : MasterService
    {
        private static readonly object Locker = new object();

        private static readonly string EContractCreateUrl;
        private static readonly string EContractSignConfirmUrl;
        private static readonly string EContractSignRequestUrl;
        private static readonly string EContractSignRenewOTPUrl;
        private static readonly string EContractSignRejectUrl;
        private static readonly string EContractDeleteUrl;
        private static readonly string EContractQueryUrl;

        private static readonly string EContractApproveUrl;
        private static readonly string EContractRejectUrl;

        private static readonly string EFormSignUrl;
        private static readonly string EFormCreateUrl;

        private static readonly string DocumentQueryUrl;

        private static readonly string DeviceUpdateUrl;

        static SavisService()
        {
            string eContractUrl = PluginSetting.Get(PluginSettingEnum.SavisEContractUrl);

            EContractCreateUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractCreateUrl);
            EContractSignRequestUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractSignRequestUrl);
            EContractQueryUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractQueryUrl);
            EContractDeleteUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractDeleteUrl);
            EContractSignRenewOTPUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractSignRenewOTPUrl);
            EContractSignConfirmUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractSignConfirmUrl);
            EContractSignRejectUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractSignRejectUrl);

            EContractApproveUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractApproveUrl);
            EContractRejectUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEContractRejectUrl);

            DocumentQueryUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisDocumentQueryUrl);
            EFormCreateUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEFormCreateUrl);
            EFormSignUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisEFormSignUrl);

            DeviceUpdateUrl = eContractUrl + PluginSetting.Get(PluginSettingEnum.SavisDeviceUpdateUrl);
        }

        public SavisService(string requestID) : base(requestID)
        {
            IsLogMessage = true;
            BasicAuthentication = null;

            string accessToken;
            lock (Locker)
            {
                accessToken = SavisAuthorizationService.GetAccessToken();
            }

            Headers.Add(FieldEnum.Authorization, $"Bearer {accessToken}");
            Headers.Add(PluginFieldEnum.OrganizationAccess, accessToken);
            // Timeout = 60 * 1000;
        }


        #region EContract

        private static SavisEContractCreateRequestData CreateEContractRequest(ApplicationContractData application)
        {
            SavisDocumentRequest document = new SavisDocumentRequest();
            document.CustomerConnectId = application.CIFNumber.ToString();
            document.DocumentName = application.DocumentName;
            document.Document3rdId = application.ApplicationNumber;
            document.WorkFlowUser = new List<string>
            {
                application.CIFNumber.ToString()
            };
            document.ListMetaData = application.MapMetaFields();
            document.MetaData = new List<MetaKeyValueData>
            {
                new MetaKeyValueData
                {
                    Key = nameof(application.CardTypeName),
                    Value = application.CardTypeName
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.CardTypeCode),
                    Value = application.CardTypeCode
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.CardMark),
                    Value = application.CardMark
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.CardEffectiveTime),
                    Value = application.CardEffectiveTime
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.RequestID),
                    Value = application.RequestID
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.PlasticType),
                    Value = application.PlasticType
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.EmbossedCardInfo),
                    Value = application.EmbossedCardInfo
                }
            };


            SavisUserData user = new SavisUserData();
            user.UserConnectId = application.CIFNumber.ToString();
            user.UserEmail = application.Email;
            user.Birthday = application.BirthDayFormat;
            user.UserFullName = application.FullName;
            user.UserPhoneNumber = application.PhoneNumber;
            user.IdentityNumber = application.IdentityNumber;
            user.IdentityType = application.IdentityType;
            user.IssueBy = application.IssuePlace;
            user.IssueDate = application.IssueDateFormat;
            user.Address = application.AlternativeFullAddress;
            user.Sex = application.Sex;
            user.DistrictName = application.DistrictName;
            user.ProvinceName = application.CityName;
            user.CountryName = application.CountryName;

            SavisEContractCreateRequestData request = new SavisEContractCreateRequestData();
            request.WorkFlowCode = application.WorkFlowCode;
            request.RequestID = application.RequestID;
            request.DocumentTypeCode = application.DocumentTypeCode;
            request.OrganizationCode = application.RegionCode;
            request.ListDocument.Add(document);
            request.ListUser.Add(user);

            return request;
        }

        /// <summary>
        ///     Create eContract
        /// </summary>
        public bool CreateEContract(
            ApplicationContractData contract,
            out SavisEContractCreateResponseData response)
        {
            SavisEContractCreateRequestData request = CreateEContractRequest(contract);
            bool result = Post(EContractCreateUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success;
        }

        /// <summary>
        ///     Get latest eContract by cifNumber
        /// </summary>
        public bool QueryEContract(string cifNumber, List<string> listDocumentTypeCode, out SavisEContractQueryResponseData response)
        {
            SavisEContractQueryRequestData request = new SavisEContractQueryRequestData();
            request.RequestID = RequestID;
            request.UserConnectId = cifNumber;

            if (listDocumentTypeCode != null)
            {
                request.ListDocumentTypeCode = listDocumentTypeCode;
            }

            bool result = Post(EContractQueryUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data != null;
        }

        /// <summary>
        ///     Delete eContract
        /// </summary>
        public bool DeleteEContract(
            string eContractCode,
            string reason,
            out SavisEContractDeleteResponseData response)
        {
            SavisEContractDeleteRequestData request = new SavisEContractDeleteRequestData();
            request.RequestID = RequestID;
            request.DocumentCode = eContractCode;
            request.Reason = reason;

            bool result = Post(EContractDeleteUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Reject Sign eContract
        /// </summary>
        public bool RejectSignEContract(
            EContractSignRejectRequestData rejectRequest,
            out SavisEContractSignRejectResponseData response)
        {
            SavisEContractSignRejectRequestData request = new SavisEContractSignRejectRequestData();
            request.RequestID = rejectRequest.RequestID;
            request.DocumentCode = rejectRequest.EContractCode;
            request.DeviceInfo = rejectRequest.DeviceInfo;
            request.Location = rejectRequest.Location;
            request.UserConnectId = rejectRequest.CIFNumber;
            request.Reason = rejectRequest.Reason;

            bool result = Post(EContractSignRejectUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Sign Request eContract
        /// </summary>
        public bool RequestSignEContract(
            EContractSignRequestData signRequest,
            out SavisEContractSignResponseData response)
        {
            SavisEContractSignRequestData request = new SavisEContractSignRequestData();
            request.RequestID = signRequest.RequestID;
            request.DocumentCode = signRequest.EContractCode;
            request.DeviceInfo = signRequest.DeviceInfo;
            request.Location = signRequest.Location;
            request.UserConnectId = signRequest.CIFNumber;

            byte[] bytes = AmazonBusiness.DownloadFile(signRequest.SignatureURL);
            request.SignatureBase64 = Convert.ToBase64String(bytes);

            bool result = Post(EContractSignRequestUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data != null;
        }

        /// <summary>
        ///     Sign Confirm eContract
        /// </summary>
        public bool ConfirmSignEContract(
            CustomerData customer,
            EContractSignConfirmData requestContent,
            out SavisEContractSignConfirmResponseData response)
        {
            SavisEContractSignConfirmRequestData request = new SavisEContractSignConfirmRequestData();
            request.RequestID = requestContent.RequestID;
            request.PartnerRequestId = requestContent.PartnerRequestID;
            request.SadRequestId = requestContent.SadRequestID;
            request.JWT = requestContent.JWT;
            request.OTP = requestContent.OTP;
            request.DeviceId = requestContent.DeviceID;

            request.IdentityNo = customer.IdentityNumber;
            request.Phone = customer.PhoneNumber;
            request.Email = customer.Email;
            request.UserId = customer.CIFNumber;
            request.Username = customer.CIFNumber;

            bool result = Post(EContractSignConfirmUrl, request, out response);
            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Resend OTP
        /// </summary>
        public bool RenewOTP(
            string partnerRequestID,
            out SavisEContractRenewOTPResponseData response)
        {
            SavisEContractRenewOTPRequestData request = new SavisEContractRenewOTPRequestData();
            request.RequestID = RequestID;
            request.PartnerRequestID = partnerRequestID;

            bool result = Post(EContractSignRenewOTPUrl, request, out response);
            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Approve EContract
        /// </summary>
        public bool ApproveEContract(
            string eContractCode,
            out SavisBaseResponseData output)
        {
            SavisEContractApproveRequestData request = new SavisEContractApproveRequestData();
            request.RequestID = RequestID;
            request.DocumentCode = eContractCode;

            bool result = Post(EContractApproveUrl, request, out SavisEContractApproveResponseData response);
            output = response;

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Reject EContract
        /// </summary>
        public bool RejectEContract(
            string eContractCode,
            string reason,
            out SavisBaseResponseData output)
        {
            SavisEContractRejectRequestData request = new SavisEContractRejectRequestData();
            request.RequestID = RequestID;
            request.DocumentCode = eContractCode;
            request.Reason = reason;

            bool result = Post(EContractRejectUrl, request, out SavisEContractApproveResponseData response);
            output = response;

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        #region Disbursement
        private static SavisEContractCreateRequestData CreateEContractRequest(DisbursementContractData application)
        {
            SavisDocumentRequest document = new SavisDocumentRequest();
            document.CustomerConnectId = application.CIFNumber.ToString();
            document.DocumentName = application.DocumentName;
            document.Document3rdId = application.ApplicationNumber;
            document.WorkFlowUser = new List<string>
            {
                application.CIFNumber.ToString()
            };
            document.ListMetaData = application.MapMetaFields();
            document.MetaData = new List<MetaKeyValueData>
            {
                new MetaKeyValueData
                {
                    Key = nameof(application.BankName),
                    Value = application.BankName
                },
                new MetaKeyValueData
                {
                    Key = nameof(application.RequestID),
                    Value = application.RequestID
                }
            };

            SavisUserData user = new SavisUserData();
            user.UserConnectId = application.CIFNumber.ToString();
            user.UserEmail = application.Email;
            user.Birthday = application.BirthDayFormat;
            user.UserFullName = application.FullName;
            user.UserPhoneNumber = application.PhoneNumber;
            user.IdentityNumber = application.IdentityNumber;
            //user.IdentityType = application.IdentityType;
            user.IssueBy = application.IssuePlace;

            SavisEContractCreateRequestData request = new SavisEContractCreateRequestData();
            request.RequestID = application.RequestID;
            request.DocumentTypeCode = application.DocumentTypeCode;
            request.WorkFlowCode = WorkflowCodeEnum.Disbursement;
            //request.OrganizationCode = application.RegionCode;
            request.ListDocument.Add(document);
            request.ListUser.Add(user);

            return request;
        }

        /// <summary>
        ///     Create Disbursement eContract
        /// </summary>
        public bool CreateDisbursementEContract(
            DisbursementContractData contract,
            out SavisEContractCreateResponseData response)
        {
            SavisEContractCreateRequestData request = CreateEContractRequest(contract);
            bool result = Post(EContractCreateUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success;
        }
        #endregion

        #endregion

        #region EForm

        /// <summary>
        ///     Create EForm
        /// </summary>
        public bool CreateEForm(
            string cifNumber,
            out SavisEFormCreateResponseData response)
        {
            SavisEFormCreateRequestData request = new SavisEFormCreateRequestData();
            request.RequestID = RequestID;
            request.UserConnectId = cifNumber;

            bool result = Post(EFormCreateUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success;
        }

        /// <summary>
        ///     Sign eForm
        /// </summary>
        public bool SignEForm(
            EFormSignRequestData signRequest,
            out SavisEFormSignResponseData response)
        {
            SavisEFormSignRequestData request = new SavisEFormSignRequestData();
            request.RequestID = RequestID;
            request.UserConnectId = signRequest.CIFNumber;
            request.DocumentCode = signRequest.EFormCode;
            request.Location = signRequest.Location;
            request.DeviceInfo = signRequest.DeviceInfo;

            bool result = Post(EFormSignUrl, request, out response);

            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data.IsSuccess;
        }

        #endregion

        /// <summary>
        ///     Update Device
        /// </summary>
        public bool UpdateDevice(
            DeviceUpdateData device,
            out SavisDeviceUpdateResponseData response)
        {
            SavisDeviceUpdateRequestData request = new SavisDeviceUpdateRequestData();
            request.RequestID = RequestID;
            request.UserConnectId = device.CIFNumber;
            request.DeviceInfo = device.DeviceInfo;
            request.Location = device.Location;

            bool result = Post(DeviceUpdateUrl, request, out response);
            return result &&
                   response.ResponseCode == SavisResponseEnum.Success &&
                   response.Data;
        }

        /// <summary>
        ///     Base POST Request control service api
        /// </summary>
        public bool Post<T1, T2>(
            string url,
            T1 request,
            out T2 response)
            where T1 : SavisBaseRequestData
            where T2 : class
        {
            response = null;

            try
            {
                string content = FunctionBase.Serialize(request);
                string responseBody = Post(url, content);

                response = FunctionBase.Deserialize<T2>(responseBody);
                return response != null;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(request.RequestID, exception);
                return false;
            }
        }

        /// <summary>
        ///     Base GET Request control service api
        /// </summary>
        public bool Get<T>(
            string requestID,
            string url,
            string queries,
            out T response)
            where T : class
        {
            response = null;

            try
            {
                string responseBody = Get($"{url}?{queries}");

                response = FunctionBase.Deserialize<T>(responseBody);
                return response != null;
            }
            catch (Exception exception)
            {
                LogController.LogTrace(requestID, exception);
                return false;
            }
        }


        ///// <summary>
        /////     Query Document Url
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="responseBody"></param>
        ///// <param name="responseStatus"></param>
        ///// <param name="response"></param>
        ///// <returns></returns>
        //public bool DocumentQueryInfo(
        //    DocumentUrlQueryRequestData request,
        //    out string responseBody,
        //    out string responseStatus,
        //    out DocumentUrlQueryResponseData response)
        //{
        //    string queries = $"?{nameof(request.DocumentCode)}={request.DocumentCode}";
        //    return BaseGetRequest(
        //        DocumentQueryUrl,
        //        request.RequestID,
        //        queries,
        //        out responseBody,
        //        out responseStatus,
        //        out response);
        //}
    }
}