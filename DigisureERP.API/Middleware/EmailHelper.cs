
using System.Net;
using System.Net.Mail;


namespace DigisureERP.API.API.Middleware
{
    public class EmailHelper
    {
        private readonly IConfiguration _configuration;
    

        public EmailHelper(IConfiguration configuration)
        {
            _configuration = configuration;
          
        }

        public string SendEmail(string EmailBody,string Subject, string EmailAddress)
        {
            string ErrorMsg = string.Empty;
            int LineNumber = 101;
            // Retrieve SMTP settings from configuration
            var smtpHost = _configuration["Email:SmtpHost"];
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
            var senderName = "BCML Support Team";
            var senderEmail = "bcmcane@gmail.com";
            var senderPassword = "emfl tfbt roze lwhm";
            LineNumber++;
            string body = $@"{EmailBody}";
            LineNumber++;
            try
            {
                var addr = new MailAddress(senderEmail, senderName);
                LineNumber++;
                var message = new MailMessage
                {
                    From = addr,
                    Subject = Subject,
                    Body = body,
                    IsBodyHtml = true
                };
                LineNumber++;
                message.To.Add(new MailAddress(EmailAddress));
                LineNumber++;
                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = true,
                    Timeout = 30000
                };
                LineNumber++;
                smtpClient.Send(message);
                LineNumber++;
                Console.WriteLine("Email sent successfully.");
            }
            catch (Exception ex)
            {
                ErrorMsg = ex.Message;
                Console.WriteLine($"Error: {ex.Message}");
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
            ErrorMsg = "Line Number : " + LineNumber.ToString() + " - " + ErrorMsg;
            return ErrorMsg;
        }

        public string SendPasswordOnEmail(string EmailBody, string Subject, string EmailAddress)
        {
            string ErrorMsg = string.Empty;
            int LineNumber = 101;
            // Retrieve SMTP settings from configuration
            var smtpHost = _configuration["Email:SmtpHost"];
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
            var senderName = "Digisure Support Team";
            var senderEmail = "digisuretech2022@gmail.com";
            var senderPassword = "bqqq pcer snvx gjau";
            LineNumber++;
            string body = $@"{EmailBody}";
            LineNumber++;
            try
            {
                var addr = new MailAddress(senderEmail, senderName);
                LineNumber++;
                var message = new MailMessage
                {
                    From = addr,
                    Subject = Subject,
                    Body = body,
                    IsBodyHtml = true
                };
                LineNumber++;
                message.To.Add(new MailAddress(EmailAddress));
                LineNumber++;
                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(senderEmail, senderPassword),
                    EnableSsl = true,
                    Timeout = 30000
                };
                LineNumber++;
                smtpClient.Send(message);
                LineNumber++;
                Console.WriteLine("Email sent successfully.");
            }
            catch (Exception ex)
            {
                ErrorMsg = ex.Message;
                Console.WriteLine($"Error: {ex.Message}");
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
            ErrorMsg = "Line Number : " + LineNumber.ToString() + " - " + ErrorMsg;
            return ErrorMsg;
        }

    }
}
