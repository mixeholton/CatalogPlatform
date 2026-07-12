using Catalog.Application.Email;
using Microsoft.Extensions.Logging;

namespace Catalog.Infrastructure.Email;

/// <summary>
/// Dev-friendly email sender: writes the email to the log instead of sending it.
/// You'll see the 6-digit code in the API console window — copy it into the Blazor
/// 2FA prompt to complete login. No SMTP server, no SendGrid account, no fuss.
/// </summary>
public sealed class LogEmailSender : IEmailSender
{
    private readonly ILogger<LogEmailSender> _logger;

    public LogEmailSender(ILogger<LogEmailSender> logger) => _logger = logger;

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "\n──────────── EMAIL (dev) ────────────\n" +
            "To:      {To}\n" +
            "Subject: {Subject}\n\n" +
            "{Body}\n" +
            "─────────────────────────────────────\n",
            toEmail, subject, body);
        return Task.CompletedTask;
    }
}
