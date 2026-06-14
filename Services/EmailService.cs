using bienbadong.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net.Mail;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

public class EmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config) => _config = config;

    public async Task SendBookingConfirmationAsync(BookingForm form)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Ba Động Tourism", _config["Email:From"]));
        message.To.Add(MailboxAddress.Parse(form.Email));
        // CC cho admin
        message.Cc.Add(MailboxAddress.Parse(_config["Email:AdminEmail"]));
        message.Subject = $"✅ Xác nhận đặt tour: {form.TourName}";

        var builder = new BodyBuilder
        {
            HtmlBody = $@"
            <div style='font-family:Arial;max-width:600px;margin:auto;'>
              <div style='background:#0077b6;padding:20px;text-align:center;'>
                <h2 style='color:white;'>🌊 Ba Động Tourism</h2>
              </div>
              <div style='padding:24px;'>
                <h3>Xin chào {form.FullName}!</h3>
                <p>Yêu cầu đặt tour của bạn đã được tiếp nhận:</p>
                <table style='width:100%;border-collapse:collapse;'>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><b>Tour</b></td>
                      <td style='padding:8px;border:1px solid #ddd;'>{form.TourName}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><b>Ngày khởi hành</b></td>
                      <td style='padding:8px;border:1px solid #ddd;'>{form.TravelDate:dd/MM/yyyy}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><b>Số người</b></td>
                      <td style='padding:8px;border:1px solid #ddd;'>{form.Guests} người</td></tr>
                </table>
                <p style='margin-top:16px;'>Chúng tôi sẽ liên hệ bạn trong vòng <b>24h</b>.</p>
              </div>
            </div>"
        };
        message.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config["Email:Host"], 587, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_config["Email:User"], _config["Email:Password"]);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }
}