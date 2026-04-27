using MailKit.Net.Smtp;
using MimeKit;

namespace Veterinaria.Services;

public class EmailService
{
    public async Task<bool> SendAsync(string to, string subject, string body)
    {
        try
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse("jmra0226@gmail.com"));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587,
                MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                "jmra0226@gmail.com",
                "cxzudyradnddqlgh");

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error correo: " + ex.Message);
            return false;
        }
    }
}