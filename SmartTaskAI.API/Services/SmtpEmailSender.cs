using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using SmartTaskAI.API.Configurations;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Services;

public sealed class SmtpEmailSender : IEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailSettings> settings, ILogger<SmtpEmailSender> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        if (!_settings.IsConfigured)
        {
            _logger.LogWarning("SMTP is not configured. Skipping reminder email to {Email}.", toEmail);
            return;
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(toEmail);

        using var smtpClient = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(_settings.SmtpUsername))
        {
            smtpClient.Credentials = new NetworkCredential(
                _settings.SmtpUsername,
                _settings.SmtpPassword);
        }

        await smtpClient.SendMailAsync(message, cancellationToken);
    }
}
