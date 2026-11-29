
using MimeKit;
using MailKit.Security;

namespace _31241025748_DangDinhQuyen.Extension;

public class EmailServiceNew
{
    public static async Task<bool> SendMailGoogleSmtp(
        string from,
        string to,
        string subject,
        string body,
        string gmail,
        string appPassword)
    {
        string step = "Khởi tạo email";

        try
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress("MvcMovie", from));

            message.To.Add(
                MailboxAddress.Parse(to));

            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = body
            }.ToMessageBody();

            using var client =
                new MailKit.Net.Smtp.SmtpClient();

            client.Timeout = 20000;

            // Kết nối Gmail qua STARTTLS
            step = "Kết nối SMTP";

            await client.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls);

            // Đăng nhập bằng Gmail App Password
            step = "Xác thực Gmail";

            await client.AuthenticateAsync(
                gmail.Trim(),
                appPassword.Replace(" ", "").Trim());

            // Gửi email
            step = "Gửi email";

            await client.SendAsync(message);

            await client.DisconnectAsync(true);

            Console.WriteLine(
                "SMTP đã chấp nhận email thành công!");

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("===== SMTP ERROR =====");
            Console.WriteLine("Bước lỗi: " + step);
            Console.WriteLine("Loại lỗi: " + ex.GetType().Name);
            Console.WriteLine("Chi tiết: " + ex.Message);
            Console.WriteLine(
                "InnerError: " + ex.InnerException?.Message);

            return false;
        }
    }
}
