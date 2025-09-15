using System.Collections.Generic;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using Plugins.ApplicationGateway.Services;

using ServiceGateway.Core.Controllers;
using ServiceGateway.Core.Models;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;

namespace Plugins.ApplicationGateway.Business
{
    public static class KalapaBusiness
    {
        /// <summary>
        /// User Score Query
        /// </summary>
        public static bool QueryScore(
            string requestID,
            string applicationNumber,
            string identityNumber,
            string oldIdentityNumber,
            string userName,
            out object score,
            out string responseCode,
            out string responseMessage)
        {
            score = null;
            responseCode = string.Empty;
            responseMessage = string.Empty;

            KalapaService service = new KalapaService(requestID);
            bool result = service.QueryScore(identityNumber, out responseCode, out KalapaScoreData response);

            if (FunctionBase.IsInvalidIdentityNumber(oldIdentityNumber) == false && oldIdentityNumber != identityNumber)
            {
                result = service.QueryScore(oldIdentityNumber, out responseCode, out KalapaScoreData responseOld);
                if (responseOld?.SInfos != null && responseOld.SInfos.Count > 0)
                {
                    response.SInfos.AddRange(responseOld.SInfos);
                }
            }

            // Store request & response
            WorkUnitScoreData userScore = new WorkUnitScoreData();
            userScore.RequestID = requestID;
            userScore.IdentityNumber = identityNumber;
            userScore.OldIdentityNumber = oldIdentityNumber;
            userScore.ApplicationNumber = applicationNumber;
            userScore.UserName = userName;
            userScore.UserScores = FunctionBase.Serialize(response.SInfos);
            userScore.ResponseCode = responseCode;
            userScore.ResponseDescription = responseMessage;
            userScore.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert Score Request",
                () => InsertScore(userScore));
            TaskController.Enqueue(task);

            // Response
            score = response?.SInfos;
            responseMessage = ResponseEnum.GetDescription(responseCode);
            return result;
        }

        /// <summary>
        /// Mobile 2 ID Query
        /// </summary>
        public static bool Mobile2ID(
            string requestID,
            string applicationNumber,
            string phoneNumber,
            string userName,
            out KalapaMobile2IDData idInfo,
            out string responseCode,
            out string responseMessage)
        {
            KalapaService service = new KalapaService(requestID);
            bool result = service.Mobile2ID(phoneNumber, out responseCode, out KalapaMobile2IDData response);

            // Store request & response
            AssessmentDAO assessment = new AssessmentDAO();
            assessment.RequestID = requestID;
            assessment.PhoneNumber = phoneNumber;
            assessment.IdentityNumber = "";
            assessment.OldIdentityNumber = "";
            assessment.ApplicationNumber = applicationNumber;
            assessment.UserName = userName;
            assessment.AssessmentType = AssessmentTypeEnum.AssessmentTypeMobile2ID;
            assessment.ResponseData = FunctionBase.Serialize(response);
            assessment.ResponseCode = responseCode;
            assessment.ResponseDescription = "";
            assessment.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert Mobile2ID Request",
                () => InsertRecord(assessment));

            TaskController.Enqueue(task);

            // Response
            idInfo = response;
            responseMessage = ResponseEnum.GetDescription(responseCode);
            return result;
        }

        /// <summary>
        /// Family Info Query
        /// </summary>
        public static bool FamilyInfo(
            string requestID,
            string applicationNumber,
            string identityNumber,
            string oldIdentityNumber,
            string userName,
            out KalapaFamilyData familyInfo,
            out string responseCode,
            out string responseMessage)
        {
            KalapaService service = new KalapaService(requestID);
            bool result = service.QueryFamilyInfo(identityNumber, out responseCode, out KalapaFamilyData response);
            if (FunctionBase.IsInvalidIdentityNumber(oldIdentityNumber) == false && oldIdentityNumber != identityNumber)
            {
                result = service.QueryFamilyInfo(oldIdentityNumber, out responseCode, out KalapaFamilyData responseOld);
                if (responseOld?.FamilyMember != null && responseOld.FamilyMember.Count > 0)
                {
                    response.FamilyMember.AddRange(responseOld.FamilyMember);
                }
            }

            // Store request & response
            AssessmentDAO assessment = new AssessmentDAO();
            assessment.RequestID = requestID;
            assessment.PhoneNumber = "";
            assessment.IdentityNumber = identityNumber;
            assessment.OldIdentityNumber = oldIdentityNumber;
            assessment.ApplicationNumber = applicationNumber;
            assessment.UserName = userName;
            assessment.AssessmentType = AssessmentTypeEnum.AssessmentTypeFamily;
            assessment.ResponseData = FunctionBase.Serialize(response);
            assessment.ResponseCode = responseCode;
            assessment.ResponseDescription = "";
            assessment.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert FamilyInfo Request",
                () => InsertRecord(assessment));

            TaskController.Enqueue(task);

            // Response
            familyInfo = response;
            responseMessage = ResponseEnum.GetDescription(responseCode);
            return result;
        }

        /// <summary>
        /// ID Tampering Validate
        /// </summary>
        public static bool IDTampering(
            string requestID,
            string applicationNumber,
            string identityNumber,
            string identityFrontImage,
            string identityBackImage,
            string selfieImage,
            string userName,
            out KalapaIDTamperingData idTamperingInfo,
            out string responseCode)
        {
            List<IDTamperingImageData> images = new List<IDTamperingImageData>();
            IDTamperingImageData idFrontImage = new IDTamperingImageData(GetImageFromURL(identityFrontImage), "front_image", "front.jpg");
            images.Add(idFrontImage);
            IDTamperingImageData idBackImage = new IDTamperingImageData(GetImageFromURL(identityBackImage), "back_image", "back.jpg");
            images.Add(idBackImage);
            IDTamperingImageData selfie = new IDTamperingImageData(GetImageFromURL(selfieImage), "selfie_image", "selfie.jpg");
            images.Add(selfie);

            KalapaService service = new KalapaService(requestID);
            bool result = service.IDTampering(images, out responseCode, out string response);

            // Store request & response
            AssessmentDAO assessment = new AssessmentDAO();
            assessment.RequestID = requestID;
            assessment.PhoneNumber = "";
            assessment.IdentityNumber = identityNumber;
            assessment.OldIdentityNumber = "";
            assessment.ApplicationNumber = applicationNumber;
            assessment.UserName = userName;
            assessment.AssessmentType = AssessmentTypeEnum.AssessmentTypeIDTampering;
            assessment.ResponseData = response;
            assessment.ResponseCode = responseCode;
            assessment.ResponseDescription = "";
            assessment.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert IDTampering Request",
                () => InsertRecord(assessment));
            TaskController.Enqueue(task);

            // Response
            idTamperingInfo = FunctionBase.Deserialize<KalapaIDTamperingData>(response);
            return result;
        }

        /// <summary>
        /// Mobile 2 ID Query
        /// </summary>
        public static bool ID2Mobile(
            string requestID,
            string applicationNumber,
            string identityNumber,
            string oldIdentityNumber,
            string userName,
            out KalapaID2MobileData idInfo,
            out string responseCode,
            out string responseMessage)
        {

            KalapaService service = new KalapaService(requestID);
            bool result = service.ID2Mobile(identityNumber, out responseCode, out KalapaID2MobileData response);

            if (FunctionBase.IsInvalidIdentityNumber(oldIdentityNumber) == false && oldIdentityNumber != identityNumber)
            {
                result = service.ID2Mobile(oldIdentityNumber, out responseCode, out KalapaID2MobileData responseOld);

                if (responseOld?.IDs != null && responseOld?.IDs.Count > 0)
                {
                    response.IDs.AddRange(responseOld.IDs);
                }
            }
            // Store request & response
            AssessmentDAO assessment = new AssessmentDAO();
            assessment.RequestID = requestID;
            assessment.IdentityNumber = identityNumber;
            assessment.PhoneNumber = "";
            assessment.OldIdentityNumber = oldIdentityNumber;
            assessment.ApplicationNumber = applicationNumber;
            assessment.UserName = userName;
            assessment.AssessmentType = AssessmentTypeEnum.AssessmentTypeID2Mobile;
            assessment.ResponseData = FunctionBase.Serialize(response);
            assessment.ResponseCode = responseCode;
            assessment.ResponseDescription = "";
            assessment.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert ID2Mobile Request",
                () => InsertRecord(assessment));

            TaskController.Enqueue(task);

            // Response
            idInfo = response;
            responseMessage = ResponseEnum.GetDescription(responseCode);
            return result;
        }
        public static bool QueryAntifraud(
            string requestID,
            string applicationNumber,
            string identityNumber,
            string oldIdentityNumber,
            string userName,
            out object antifraud,
            out string responseCode,
            out string responseMessage)
        {
            KalapaService service = new KalapaService(requestID);
            KalapaAntifraudData antifraudData = new KalapaAntifraudData();
            bool result = service.QueryAntifraud(identityNumber, oldIdentityNumber, out responseCode, out KalapaAntifraudData response);
            antifraudData = response;
            if (result == true && response.Summary != null)
            {
                antifraudData.SumPresCount1m = response.Summary.Prescreening != null ? response.Summary.Prescreening.Count1m : 0;
                antifraudData.SumPresCount3m = response.Summary.Prescreening != null ? response.Summary.Prescreening.Count3m : 0;
                antifraudData.SumPresCount6m = response.Summary.Prescreening != null ? response.Summary.Prescreening.Count6m : 0;
                antifraudData.SumDebtCount3m = response.Summary.DebtCollection != null ? response.Summary.DebtCollection.Count3m : 0;
                antifraudData.SumDebtCount6m = response.Summary.DebtCollection != null ? response.Summary.DebtCollection.Count6m : 0;
            }

            // Store request & response
            AssessmentDAO assessment = new AssessmentDAO();
            assessment.RequestID = requestID;
            assessment.PhoneNumber = "";
            assessment.IdentityNumber = identityNumber;
            assessment.OldIdentityNumber = oldIdentityNumber;
            assessment.ApplicationNumber = applicationNumber;
            assessment.UserName = userName;
            assessment.AssessmentType = AssessmentTypeEnum.AssessmentTypeAntifraud;
            assessment.ResponseData = FunctionBase.Serialize(antifraudData);
            assessment.ResponseCode = responseCode;
            assessment.ResponseDescription = "";
            assessment.DateTimeCreate = FunctionBase.GetDateTimeModify();

            TaskData task = new TaskData(
                requestID,
                "Insert Antifraud Request",
                () => InsertRecord(assessment));
            TaskController.Enqueue(task);

            // Response         
            antifraud = antifraudData;
            responseMessage = ResponseEnum.GetDescription(responseCode);
            return result;
        }
        private static byte[] GetImageFromURL(string imageURL)
        {
             AmazonBusiness.Download(imageURL, out byte[] content);
             return content;
        }

        /// <summary>
        /// Insert score request
        /// </summary>
        public static bool InsertScore(WorkUnitScoreData score)
        {
            return WorkUnitScoreContext.InsertScore(score);
        }

        /// <summary>
        /// Insert Mobile2ID request
        /// </summary>
        public static bool InsertRecord(AssessmentDAO score)
        {
            return AssessmentContext.InsertRecord(score);
        }
    }
}