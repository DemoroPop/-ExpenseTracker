using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Web.Services;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogInformation(
            "EMAIL TO: {Email}\nSUBJECT: {Subject}\nMESSAGE: {Message}",
            email,
            subject,
            htmlMessage);

        return Task.CompletedTask;
    }
}