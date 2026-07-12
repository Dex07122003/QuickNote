using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace QuickNote.Services;

public class MailService
{
    public async Task<bool> SendNoteAsync(
        string to,
        string title,
        string content)
    {
        try
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    "QuickNote",
                    "EMAIL_GUI@gmail.com"));

            message.To.Add(
                MailboxAddress.Parse(to));

            message.Subject = title;

            message.Body = new TextPart("plain")
            {
                Text = content
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                "EMAIL_GUI@gmail.com",
                "APP_PASSWORD");

            await smtp.SendAsync(message);

            await smtp.DisconnectAsync(true);

            return true;
        }
        catch
        {
            return false;
        }
    }
}