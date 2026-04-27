using MailKit.Net.Smtp;
using MimeKit;

namespace Veterinaria.Services;

public class EmailServiceEnv
{
    public async Task SendAsync(string to, string subject, string body)
    {
        var email = new MimeMessage();

        email.From.Add(MailboxAddress.Parse("tucorreo@gmail.com"));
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
            "tucorreo@gmail.com",
            "TU_APP_PASSWORD");

        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}