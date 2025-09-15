using System.IO;
using System.Net.Mail;
using System.Text;
using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;
using Plugins.NotificationGateway.Services;

using ServiceGateway.Core.Extension;
using ServiceGateway.Library.Global;

namespace Plugins.NotificationGateway.Business
{
    public static class EmailBusiness
    {
        public static readonly string EmailDomain = PluginSetting.Get(PluginSettingEnum.EmailDomain);
        private static string SecretKey => PluginSetting.Get(PluginSettingEnum.SecretKey);

        public static bool Send(EmailRequestData request, string rawRequestId = "")
        {
            if (request == null ||
                FunctionBase.IsNullOrWhiteSpace(
                    request.To,
                    request.Title,
                    request.Content))
            {
                return false;
            }

            if (request.IsEncrypt)
            {
                request.Content = GetClearContent(rawRequestId, request.Content);
            }

            EmailData email = new EmailData();
            email.From = request.From;
            email.To = request.To;
            email.Title = request.Title;
            email.Content = request.Content;
            email.Cc = request.Cc;
            email.Bcc = request.Bcc;
            email.IsInternalEmail = request.To.ToLower().EndsWith(EmailDomain);

            // Add Attachments
            foreach (AttachmentData attachment in request.Attachments)
            {
                if (string.IsNullOrWhiteSpace(attachment.FileName) ||
                    attachment.FileContent.Length == 0)
                {
                    continue;
                }

                if (FunctionBase.IsInArray(attachment.FileType, FileTypeEnum.Excel, FileTypeEnum.Pdf))
                {
                    MemoryStream stream = new MemoryStream(attachment.FileContent);
                    Attachment item = new Attachment(stream, attachment.FileName);
                    email.Attachments.Add(item);
                }
            }

            return SendEmail(email);
        }

        private static bool SendEmail(EmailData email)
        {
            InternalMailService.SendEmail(email);
            return true;
        }

        private static string GetClearContent(string rawRequestID, string content)
        {
            int keyLength = CryptographyBase.AesKeySizeEnum.Length256 / 8;
            string masterKey = FunctionBase.ExtractLeft(SecretKey + rawRequestID, keyLength);
            masterKey = FunctionBase.ConvertToBase64String(masterKey);

            return CryptographyBase.DecryptSymmetric(masterKey, content, encoding: Encoding.UTF8);
        }
    }
}