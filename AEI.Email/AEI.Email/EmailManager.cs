using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using Newtonsoft.Json;

namespace AEI.Email
{
    public class EmailManager
    {
        // SMTP configuration loaded from JSON
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public bool EnableSsl { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string From { get; set; }

        // Email message properties
        public List<string> ToRecipients { get; set; } = new List<string>();
        public List<string> CcRecipients { get; set; } = new List<string>();
        public List<string> BccRecipients { get; set; } = new List<string>();
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsBodyHtml { get; set; } = true;
        public List<string> Attachments { get; set; } = new List<string>();

        // Load config from shared JSON
        public static EmailManager CreateFromConfig(string configPath = @"\\deluge\References\EmailSettings.json")
        {
            var json = File.ReadAllText(configPath);
            var config = JsonConvert.DeserializeObject<EmailManager>(json);
            return config;
        }

        // Send email
        public void Send()
        {
            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(From);

                foreach (var to in ToRecipients) mail.To.Add(to);
                foreach (var cc in CcRecipients) mail.CC.Add(cc);
                foreach (var bcc in BccRecipients) mail.Bcc.Add(bcc);

                mail.Subject = Subject;
                mail.Body = Body;
                mail.IsBodyHtml = IsBodyHtml;

                foreach (var attachmentPath in Attachments)
                {
                    if (File.Exists(attachmentPath))
                        mail.Attachments.Add(new Attachment(attachmentPath));
                }

                using (var smtp = new SmtpClient())
                {
                    smtp.UseDefaultCredentials = UseDefaultCredentials;
                    smtp.Host = SmtpHost;
                    smtp.Port = SmtpPort;
                    smtp.Credentials = new NetworkCredential(Username, Password);
                    smtp.EnableSsl = EnableSsl;

                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    smtp.Send(mail);
                }
            }
        }
    }
}
