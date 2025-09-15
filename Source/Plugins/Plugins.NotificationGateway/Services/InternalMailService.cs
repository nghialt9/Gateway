using System;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using Plugins.NotificationGateway.Enums;
using Plugins.NotificationGateway.Models;

using ServiceGateway.Core.Extension;
using ServiceGateway.Model.Enum;

namespace Plugins.NotificationGateway.Services
{
    public class InternalMailService
    {
        private static readonly string Host = PluginSetting.Get(PluginSettingEnum.SMTPHost);
        private static readonly int Port = PluginSetting.Get<int>(PluginSettingEnum.SMTPPort);
        private static readonly string Username = PluginSetting.Get(PluginSettingEnum.SMTPUsername);
        private static readonly string Password = PluginSetting.Get(PluginSettingEnum.SMTPPassword);
        private static readonly string EmailAddress = PluginSetting.Get(PluginSettingEnum.SMTPEmailAddress);
        private static readonly bool IsEnableSSL = PluginSetting.Get<bool>(PluginSettingEnum.SMTPEnableSSL);

        private static readonly string EmailTemplate = PluginSetting.Get(PluginSettingEnum.EmailTemplate);
        private static readonly string EmailEnvelope = PluginSetting.Get(PluginSettingEnum.EmailEnvelope);
        private static readonly string Logo = PluginSetting.Get(PluginSettingEnum.EmailLogo);
        public static readonly char[] Delimiter = { ',', ';' };

        private static readonly string ExternalHost = PluginSetting.Get(PluginSettingEnum.SMTPExternalHost);
        private static readonly string ExternalUsername = PluginSetting.Get(PluginSettingEnum.SMTPExternalUsername);
        private static readonly string ExternalPassword = PluginSetting.Get(PluginSettingEnum.SMTPExternalPassword);
        private static readonly string ExternalEmailAddress = PluginSetting.Get(PluginSettingEnum.SMTPExternalEmailAddress);

        public static void SendEmail(EmailData email)
        {
            string host = Host;
            string username = Username;
            string password = Password;

            string addressFrom = email.From;
            string addressTo = email.To;
            string addressCc = email.Cc;
            string addressBcc = email.Bcc;
            string subject = email.Title;
            string body = email.Content;

            // Set default value if input parameter is emitted
            if (string.IsNullOrWhiteSpace(addressFrom))
            {
                addressFrom = email.IsInternalEmail ? EmailAddress : ExternalEmailAddress;
            }

            // Switch account to send email outside
            if (email.IsInternalEmail == false)
            {
                host = ExternalHost;
                username = ExternalUsername;
                password = ExternalPassword;
            }

            // Apply email template
            AlternateView alternateView;
            if (email.IsUseTemplate)
            {
                LinkedResource emailEnvelope = CreateLinkedResource(EmailEnvelope);
                LinkedResource logo = CreateLinkedResource(Logo);
                body = EmailTemplate
                    .Replace("@Envelope", emailEnvelope.ContentId)
                    .Replace("@Logo", logo.ContentId)
                    .Replace("@Content", body);

                alternateView =
                    AlternateView.CreateAlternateViewFromString(body, Encoding.UTF8, MediaTypeNames.Text.Html);
                alternateView.LinkedResources.Add(emailEnvelope);
                alternateView.LinkedResources.Add(logo);
            }
            else
            {
                alternateView =
                    AlternateView.CreateAlternateViewFromString(body, Encoding.UTF8, MediaTypeNames.Text.Html);
            }


            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(addressFrom);
            mail.Subject = subject;
            mail.IsBodyHtml = true;
            mail.AlternateViews.Add(alternateView);

            // Attachments
            if (email.Attachments != null)
            {
                foreach (Attachment attachment in email.Attachments)
                {
                    mail.Attachments.Add(attachment);
                }
            }

            // Cc & Bcc
            AddEmails(addressCc, mail.CC);
            AddEmails(addressBcc, mail.Bcc);

            // To
            AddEmails(addressTo, mail.To);
            SendEmail(host, username, password, mail);
        }

        private static void SendEmail(string host, string username, string password, MailMessage message)
        {
            SmtpClient smtpServer = new SmtpClient(host);
            smtpServer.Port = Port;
            smtpServer.Credentials = new System.Net.NetworkCredential(username, password);
            smtpServer.EnableSsl = IsEnableSSL;

            Task.Run(() =>
            {
                smtpServer.Send(message);
            });
        }

        public static LinkedResource CreateLinkedResource(string imageBase64)
        {
            byte[] byteArray = Convert.FromBase64String(imageBase64);
            MemoryStream stream = new MemoryStream(byteArray);
            LinkedResource resource = new LinkedResource(stream, MediaTypeNames.Image.Jpeg);
            resource.ContentId = Guid.NewGuid().ToString();
            return resource;
        }

        public static Attachment CreateAttachment(string imageBase64, string name)
        {
            byte[] byteArray = Convert.FromBase64String(imageBase64);
            MemoryStream stream = new MemoryStream(byteArray);
            Attachment attachment = new Attachment(stream, name, MediaTypeNames.Image.Jpeg)
            {
                ContentId = Guid.NewGuid().ToString(PatternEnum.GuidDigits)
            };
            return attachment;
        }

        private static void AddEmails(string emails, MailAddressCollection collection)
        {
            if (string.IsNullOrWhiteSpace(emails))
            {
                return;
            }

            foreach (string email in emails.Split(Delimiter))
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    continue;
                }

                collection.Add(email);
            }
        }
    }
}