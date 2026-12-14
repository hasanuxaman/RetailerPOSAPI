using AFP.DTOS.DTOs.MailDtos;
using AFP.Repository.IRepository.IEmailRepository;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;


namespace AFP.Repository.IRepository.EmailServiceRepository
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettingsDtos _emailSettings;

        public EmailService(IOptions<EmailSettingsDtos> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));
                emailMessage.To.Add(MailboxAddress.Parse(email));
                emailMessage.Subject = subject;
                string recipientName = email.Split('@')[0].ToUpper();
                //string EmailTemplate = GenerateEmailContent(recipientName, message);

                emailMessage.Body = new TextPart(TextFormat.Html)
                {
                    Text = message
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, true);
                    await client.AuthenticateAsync(_emailSettings.SmtpUser, _emailSettings.SmtpPass);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception)
            {
                throw new Exception("Email send Failed");
            }

        }

        private string GenerateEmailContent(string recipientName, string messageBody)
        {

            string emailTemplate = @"<!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>Your Email Title</title>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        line-height: 1.6;
                        color: #333;
                    }}
                    .container {{
                        max-width: 600px;
                        margin: 0 auto;
                        padding: 20px;
                    }}
                    .header {{
                        background-color: #f4f4f4;
                        padding: 20px;
                        text-align: center;
                    }}
                    .content {{
                        padding: 20px;
                        background-color: #ffffff;
                    }}
                    .footer {{
                        background-color: #f4f4f4;
                        padding: 10px;
                        text-align: center;
                        font-size: 12px;
                    }}
                    .password-span {{
                        font-weight: bold;
                        background-color: #f0f0f0;
                        padding: 5px;
                        border-radius: 3px;
                    }}
                    #cp_btn {{
                        cursor: pointer;
                        margin-left: 10px;
                        padding: 5px 10px;
                        background-color: #007bff;
                        color: #ffffff;
                        border: none;
                        border-radius: 3px;
                    }}
                    #cp_btn:hover {{
                        background-color: #0056b3;
                    }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>
                        <h1>Al FATAH GROUP</h1>
                    </div>
                    <div class='content'>
                        <h2>Hello {0},</h2>
                        <p>{1}</p>
                        <p>Please log in using your username: {0}</p>
                        <p>{2}</p>
                        <p>If you have any questions, feel free to contact us.</p>
                        <p>Best regards,<br>MIS Team</p>
                    </div>
                    <div class='footer'>
                        <p>© 2024 Al FATAH GROUP. All rights reserved.</p>
                    </div>
                </div>
            </body>
            </html>";

            
            string message = string.Format(emailTemplate, recipientName, messageBody);
            return message;

        }
    }
}
