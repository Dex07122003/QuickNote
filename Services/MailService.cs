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

            // Code chuẩn sau khi sửa:
            message.From.Add(new MailboxAddress("QuickNote", "votientrien26@gmail.com"));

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
                "votientrien26@gmail.com",
                "xrfa wenr hfjo qwye");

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