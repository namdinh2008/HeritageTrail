using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HeritageTrail.Services;

// Dich vu gui email: su dung SMTP that khi cau hinh Smtp:Host trong appsettings.json, nguoc lai ghi log an toan
public class LocalEmailService(IConfiguration config, ILogger<LocalEmailService> logger) : IEmailService
{
    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            // Che do phat trien: chua cau hinh SMTP -> ghi log thay vi bao loi
            logger.LogInformation("SMTP not configured (Dev mode). To={To}, Subject={Subject}", to, subject);
            return;
        }

        var port = int.TryParse(config["Smtp:Port"], out var p) ? p : 587;
        var username = config["Smtp:Username"];
        var password = config["Smtp:Password"];
        var from = config["Smtp:From"] ?? username ?? "noreply@heritagetrail.local";
        var enableSsl = !string.Equals(config["Smtp:EnableSsl"], "false", StringComparison.OrdinalIgnoreCase);

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            Credentials = string.IsNullOrWhiteSpace(username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(username, password)
        };

        using var message = new MailMessage(from, to, subject, htmlBody) { IsBodyHtml = true };
        await client.SendMailAsync(message);
        logger.LogInformation("SMTP email sent successfully to {To}", to);
    }
}
