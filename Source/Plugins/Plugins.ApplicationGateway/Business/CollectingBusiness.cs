using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Library.Global;
using ServiceGateway.Model.Enum;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.IO;

namespace Plugins.ApplicationGateway.Business
{
    public static class CollectingBusiness
    {
        public static bool UploadFile(List<FileRequestData> listFile, int minutes, bool isPublic, out List<FileResponseData> responseDatas, out string responseCode, out string responseMessage)
        {
            responseDatas = new List<FileResponseData>();
            responseCode = responseMessage = string.Empty;

            if (listFile != null && listFile.Count > 0)
            {
                foreach (FileRequestData file in listFile)
                {
                    FileResponseData fileRespone = new FileResponseData();
                    fileRespone.PathPublic = new List<string>();
                    fileRespone.Path = new List<string>();

                    foreach (FileData fileData in file.FileDatas)
                    {
                        string fileName = $"{file.KeyName}_{DateTime.Now.ToString(PatternEnum.Date)}_{FunctionBase.GetGUID()}.{fileData.Extension}";
                        byte[] bytes = { };

                        using (MemoryStream s = new MemoryStream())
                        {
                            fileData.FileContent.WriteTo(s);
                            bytes = s.ToArray();
                        }

                        AmazonBusiness.Upload(fileName, bytes, out string url);
                        fileRespone.FileName = file.KeyName;
                        fileRespone.Path.Add(url);

                        if (isPublic)
                        {
                            AmazonBusiness.GetPreSignedUrl(url, out string preSignedUrl, minutes);
                            fileRespone.PathPublic.Add(preSignedUrl);
                        }
                    }

                    responseDatas.Add(fileRespone);
                }

                responseCode = ResponseEnum.Success;
            }
            else
            {
                responseCode = ResponseEnum.BadRequest;
                responseMessage = "Không tìm thấy file";
            }

            return true;
        }

        public static bool Verify(string loanApplicationID, string schoolTaxCode, out string responseCode, out string responseMessage)
        {
            responseMessage = string.Empty;

            if (LoanApplicationContext.IsLoanApplicationExistByID(loanApplicationID) && GeneralContext.IsUniversityExistByTaxCode(schoolTaxCode))
            {
                responseCode = ResponseEnum.Success;
                return true;
            }

            responseCode = ResponseEnum.NotFound;

            return false;
        }

        public static bool Insert(CollectingRequestData requestData, out string responseCode, out string responseMessage)
        {
            responseCode = ResponseEnum.Success;
            responseMessage = string.Empty;

            try
            {
                if (FunctionBase.IsNullOrWhiteSpace(
                    requestData.PersonalInfo.FullName
                ))
                {
                    responseMessage = "Các thông tin bắt buộc không được để trống";
                    return false;
                }

                CollectingData collecting = BuildCollecting(requestData);

                if (ApplicationContext.CollectingInsert(collecting) == false)
                {
                    responseCode = ResponseEnum.BadRequest;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                responseMessage = ex.Message;
                responseCode = ResponseEnum.BadRequest;
                return false;
            }
        }

        private static CollectingData BuildCollecting(CollectingRequestData request)
        {
            CollectingData collecting = new CollectingData();

            collecting.LoanApplicationID = request.LoanApplicationID;
            collecting.FullName = request.PersonalInfo.FullName;
            collecting.IdentityNumber = request.PersonalInfo.IdentityNumber;
            collecting.Gender = request.PersonalInfo.Gender;
            collecting.BirthDay = request.PersonalInfo.BirthDay;
            collecting.PhoneNumber = request.PersonalInfo.PhoneNumber;
            collecting.CurrentAddress = request.PersonalInfo.CurrentAddress;
            collecting.RegisteredAddress = request.PersonalInfo.RegisteredAddress;
            collecting.Email = request.PersonalInfo.Email;
            collecting.HealthInsuranceNumber = request.PersonalInfo.HealthInsuranceNumber;
            collecting.BankName = request.PersonalInfo.BankName;
            collecting.BankAccountNumber = request.PersonalInfo.BankAccountNumber;
            collecting.MotherFullName = request.PersonalInfo.MotherFullName;
            collecting.FatherFullName = request.PersonalInfo.FatherFullName;
            collecting.ReferencePhoneNumber = request.PersonalInfo.ReferencePhoneNumber;

            collecting.UniversityName = request.StudentInfo.UniversityName;
            collecting.UniversityCode = request.StudentInfo.UniversityCode;
            collecting.StudentCode = request.StudentInfo.StudentCode;
            collecting.GradeCode = request.StudentInfo.GradeCode;
            collecting.StatusStudy = request.StudentInfo.StatusStudy;
            collecting.EntryYear = request.StudentInfo.EntryYear;
            collecting.TermYear = request.StudentInfo.TermYear;
            collecting.Course = request.StudentInfo.Course;
            collecting.Faculty = request.StudentInfo.Faculty;
            collecting.Major = request.StudentInfo.Major;
            collecting.TrainingType = request.StudentInfo.TrainingType;
            collecting.ScoreScale = request.StudentInfo.ScoreScale;

            collecting.GPALastSemester = request.StudyInfo.GPALastSemester;
            collecting.AcademicRankLatestMonth = request.StudyInfo.AcademicRankLatestMonth;
            collecting.AccumulatedAverageMark = request.StudyInfo.AccumulatedAverageMark;
            collecting.NumberRegisteredCredits = request.StudyInfo.NumberRegisteredCredits;
            collecting.DateEntryGroup = request.StudyInfo.DateEntryGroup;
            collecting.DateEntryParty = request.StudyInfo.DateEntryParty;
            collecting.UniversityWebsiteLink = request.StudyInfo.UniversityWebsiteLink;

            collecting.DocumentStudentInfo = request.DocumentInfo.DocumentStudentInfo;
            collecting.DocumentScoreTable = request.DocumentInfo.DocumentScoreTable;
            collecting.DocumentInfoTable = request.DocumentInfo.DocumentInfoTable;

            collecting.DateTimeCreate = FunctionBase.ConvertToLong(DateTime.Now.ToString(PatternEnum.DateTime));

            return collecting;
        }
    }
}