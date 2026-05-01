using Microsoft.Extensions.Logging;

namespace WAIs.Modules.Identity.Infrastructure.Email;

internal interface IEmailService
{
    Task SendPasswordResetAsync(string email, string fullName, string resetToken, CancellationToken ct);

    Task SendWelcomeAsync(string email, string fullName, string setupToken, CancellationToken ct);
}

internal sealed class LoggingEmailService(ILogger<LoggingEmailService> logger) : IEmailService
{
    public Task SendPasswordResetAsync(string email, string fullName, string resetToken, CancellationToken ct)
    {
        logger.LogInformation(
            "[EMAIL STUB] Password reset for {Email} ({FullName}). Token: {Token}",
            email, fullName, resetToken);
        return Task.CompletedTask;
    }

    public Task SendWelcomeAsync(string email, string fullName, string setupToken, CancellationToken ct)
    {
        logger.LogInformation(
            "[EMAIL STUB] Welcome email for {Email} ({FullName}). Setup token: {Token}",
            email, fullName, setupToken);
        return Task.CompletedTask;
    }
}
