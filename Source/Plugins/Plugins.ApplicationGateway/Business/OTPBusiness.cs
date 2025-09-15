using Amazon.SimpleEmail.Model;
using Plugins.ApplicationGateway.Enum;
using Plugins.ApplicationGateway.Models.Otp;
using Plugins.ApplicationGateway.Providers;
using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;
using ServiceGateway.Log.Controllers;
using System;
using System.Collections.Generic;

namespace Plugins.ApplicationGateway.Business
{
    public class OTPBusiness
    {
        private static readonly string VerifyEmailTemplate = PluginSetting.Get(PluginSettingEnum.VerifyEmailTemplate);
        private static readonly string EmailBannerUrl = PluginSetting.Get(PluginSettingEnum.EmailBannerUrl);
        private static readonly string EmailLogoUrl = PluginSetting.Get(PluginSettingEnum.EmailLogoUrl);
        private static readonly string AWSSenderName = PluginSetting.Get(PluginSettingEnum.AWSSenderName);
        private static readonly string AWSSenderEmail = PluginSetting.Get(PluginSettingEnum.AWSSenderEmail);
        private static readonly string AWSAccessID = PluginSetting.Get<string>(PluginSettingEnum.AWSAccessID);
        private static readonly string AWSSecretKey = PluginSetting.Get<string>(PluginSettingEnum.AWSSecretKey);
        private static readonly int EmailSendingLimit = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLimit);
        private static readonly int EmailSendingLockTime = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLockTime);
        private static readonly int EmailExpiryTime = PluginSetting.Get<int>(PluginSettingEnum.EmailSendingLockTime);

        public OtpResult SendOTP(SendOtpRequest request)
        {
            OtpResult response = new OtpResult();
            try
            {
                // Validate inputs
                if (FunctionBase.IsNullOrWhiteSpace(request.PhoneNumber, request.IdCard, request.Email))
                {
                    response.Success = false;
                    response.Message = "IDCard và PhoneNumber là bắt buộc";
                    return response;
                }
                DateTime timeWindow = DateTime.Now.AddMinutes(-EmailSendingLockTime);
                int attemptCount = ApplicationContext.GetOtpAttemptCount(request.IdCard, request.PhoneNumber, request.Email, timeWindow);

                if (attemptCount < 0)
                {
                    response.Success = false;
                    response.Message = "Lỗi khi kiểm tra số lần gửi OTP";
                    return response;
                }

                if (attemptCount >= EmailSendingLimit)
                {
                    response.Success = false;
                    response.Message = $"Vượt quá giới hạn {EmailSendingLimit} lần gửi OTP trong {EmailSendingLockTime} phút";
                    return response;
                }

                // Tạo OTP
                string otpCode = GenerateOtp();
                // Mã hóa OTP
                string encryptedOtp = CryptographyBase.EncryptSymmetric(ApplicationSetting.MasterKey, otpCode);

                DateTime expiryTime = DateTime.Now.AddMinutes(EmailExpiryTime);

                // Lưu OTP mã hóa vào database
                var otpRecord = new OtpRecord
                {
                    IdCard = request.IdCard,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    OtpCode = encryptedOtp,
                    ExpiryTime = expiryTime,
                    IsUsed = false,
                    CreatedAt = DateTime.Now // CreatedAt sẽ được database gán mặc định, nhưng có thể set ở đây
                };

                bool saved = ApplicationContext.SaveOtp(otpRecord);
                if (!saved)
                {
                    response.Success = false;
                    response.Message = "Lỗi khi lưu OTP vào cơ sở dữ liệu";
                    return response;
                }
                // Gửi OTP qua Email nếu có
                bool emailSent = SendOtpViaEmail(request.Email, otpCode);

                if (emailSent)
                {
                    response.Success = true;
                    response.Message = "OTP đã được gửi thành công";
                    return response;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Lỗi khi gửi OTP";
                    return response;
                }
            }
            catch (Exception ex)
            {
                LogController.LogError(ex);
                response.Success = false;
                response.Message = "Lỗi khi gửi OTP";
                return response;
            }
        }

        private string GenerateOtp()
        {
            // Tạo OTP 6 chữ số
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        private bool SendOtpViaEmail(string email, string otpCode)
        {
            // TODO: Thay thế bằng API Email thực tế (SendGrid, SMTP, v.v.)
            SendEmailAWS(email, otpCode);
            LogController.LogError($"Gửi Email đến {email}: Mã OTP của bạn là {otpCode}");
            return true; // Giả lập gửi Email thành công
        }

        public bool VerifyOtp(OtpVerifyRequest request, out string message)
        {
            try
            {
                // Lấy OTP từ database
                var otpRecord = ApplicationContext.GetOtpRecord(request.IdCard, request.PhoneNumber, request.Email);
                if (otpRecord == null)
                {
                    message = "Dữ liệu không hợp lệ";
                    return false;
                }
                if (otpRecord.IsUsed && otpRecord.ExpiryTime <= DateTime.Now)
                {
                    message = "OTP không có hiệu lực";
                    return false;
                }
                //so sanh OTP
                bool isValidOTP = CryptographyBase.Hash(CryptographyBase.DecryptSymmetric(ApplicationSetting.MasterKey, otpRecord.OtpCode), request.RawRequestID).Equals(request.HashOTPNumber, StringComparison.OrdinalIgnoreCase);
                // Đánh dấu OTP đã sử dụng
                if (isValidOTP)
                {
                    bool marked = ApplicationContext.MarkOtpAsUsed(request.IdCard, request.PhoneNumber, request.Email, otpRecord.OtpCode);
                    message = "Thành công";
                    return marked;
                }
                else
                {
                    message = "OTP không hợp lệ";
                    return false;
                }
            }
            catch (Exception e)
            {
                message = "Có lỗi xảy ra";
                LogController.LogError($"ApplicationEmailVerifyOTP + {e}");
                return false;
            }
        }

        private static bool SendEmailAWS(string email, string otp)
        {
            SendEmailRequest request = new SendEmailRequest();

            // Create a new SendEmailRequest object.
            List<string> listTo = new List<string>();
            listTo.Add(email);
            List<string> listCC = new List<string>();
            List<string> listBC = new List<string>();
            //add Destination
            Destination destination = new Destination();
            destination.ToAddresses = listTo;
            destination.CcAddresses = listCC;
            destination.BccAddresses = listBC;
            //Create Request
            request.Source = $"{AWSSenderName} <{AWSSenderEmail}>";
            request.Destination = destination;

            Message message = new Message();
            string htmlTemplate = VerifyEmailTemplate.Replace("@Link", otp)
                                                       .Replace("cid:@footerBanner", EmailBannerUrl)
                                                        .Replace("cid:@logo", EmailLogoUrl);
            //Add Content
            Content contentBody = new Content();
            contentBody.Data = htmlTemplate;
            contentBody.Charset = "UTF-8";
            //Preheader text
            Content preHeader = new Content();
            preHeader.Data = AWSSenderName;
            preHeader.Charset = "UTF-8";

            Content subject = new Content();
            subject.Data = "XÁC THỰC THÔNG TIN EMAIL";
            subject.Charset = "UTF-8";

            // Add content to body
            Body body = new Body();
            body.Html = contentBody;
            body.Text = contentBody;

            //Add Email message
            message.Subject = subject;
            message.Body = body;

            request.Message = message;

            return AmazonBusiness.SendEmailAWS(request, AWSAccessID, AWSSecretKey).Result;
        }

        //    private static bool ValidateOTP(
        //OTPData otpInfo,
        //string rawRequestID,
        //string hashOTPNumber)
        //    {
        //        string otpNumber;
        //        switch (otpInfo.AuthenticationTypeCode)
        //        {
        //            case AuthenticationTypeEnum.ShortMessageService:
        //                otpNumber = otpInfo.OTPNumber;
        //                break;

        //            default:
        //                otpNumber = string.Empty;
        //                break;
        //        }

        //        return CryptographyBase.Hash(otpNumber, rawRequestID)
        //            .Equals(hashOTPNumber, StringComparison.OrdinalIgnoreCase);
        //    }
    }
}
