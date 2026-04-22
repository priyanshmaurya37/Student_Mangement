using System.Net;
using System.Net.Mail;

namespace StudentMangement.Services
{
    public class EmailSender
    {

        // Replace these with your actual details
        private readonly string _senderEmail = "mauryapriyansh326@gmail.com";
        private readonly string _appPassword = "anyqoccjwldacfpx";

        public void SendMail(string toEmail, string subject, string body)
        {
            var mailMessage = new MailMessage(_senderEmail, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true // Set to true if you want to send HTML
            };

            using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
            {
                smtpClient.Credentials = new NetworkCredential(_senderEmail, _appPassword);
                smtpClient.EnableSsl = true;
                smtpClient.Send(mailMessage);
            }
        }

        //private SmtpClient _smtpClient;
        //private string username = "student@programmerkashyap.com";
        //private string password = "xpn?KpMWtmuJqq?l";
        //private int port = 587; // 465 - secured  //587

        //public EmailSender()
        //{
        //    _smtpClient = new SmtpClient("mail.programmerkashyap.com")
        //    {
        //        Port = port,
        //        Credentials = new NetworkCredential(username, password),
        //        EnableSsl = true,
        //    };
        //}

        //public async Task SendEmail(string sendto, string subject, string mailbody)
        //{
        //    var mailMessage = new MailMessage
        //    {
        //        From = new MailAddress(username),
        //        Subject = subject,
        //        Body = mailbody,
        //        IsBodyHtml = true,
        //    };

        //    mailMessage.To.Add(sendto);

        //    await _smtpClient.SendMailAsync(mailMessage);
        //}
    }
}
