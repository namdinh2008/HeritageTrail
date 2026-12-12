using Microsoft.Extensions.Logging;

namespace HeritageTrail.Services;

public class LocalEmailService(ILogger<LocalEmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string htmlBody)
    {
        logger.LogWarning("Email chưa được cấu hình SMTP. Email đích={To}, Tiêu đề={Subject}", to, subject);
        return Task.CompletedTask;
    }
}
