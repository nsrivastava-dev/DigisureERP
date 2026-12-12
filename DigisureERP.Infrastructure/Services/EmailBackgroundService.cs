using DigisureERP.Application.Interfaces;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace DigisureERP.Infrastructure.Services;

public class EmailBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<EmailBackgroundService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public EmailBackgroundService(
     IServiceScopeFactory scopeFactory,
     IConfiguration config,
     ILogger<EmailBackgroundService> logger,
     IHttpClientFactory httpClientFactory)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await ProcessQueueAsync(); }
            catch (Exception ex) { _logger.LogError(ex, "Email background service error"); }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ProcessQueueAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var queue = scope.ServiceProvider.GetRequiredService<IEmailQueueRepository>();

        var pending = await queue.GetPendingAsync(20);
        foreach (var email in pending)
        {
            try
            {
                await SendSmtpAsync(email.ToEmail, email.ToName, email.Subject, email.Body);
                await queue.UpdateStatusAsync(email.Id, "Sent", null, DateTime.UtcNow);
                _logger.LogInformation("Email sent to {To} (id={Id})", email.ToEmail, email.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Email failed id={Id}: {Msg}", email.Id, ex.Message);
                await queue.UpdateStatusAsync(email.Id, "Failed", ex.Message);
            }
        }
    }

    private async Task SendSmtpAsync(string toEmail, string toName, string subject, string body)
    {
        var host = _config["Email:SmtpHost"] ?? throw new InvalidOperationException("Email:SmtpHost not configured.");
        var port = int.Parse(_config["Email:SmtpPort"] ?? "587");
        var user = _config["Email:Username"] ?? string.Empty;
        var pass = _config["Email:Password"] ?? string.Empty;
        var from = _config["Email:SenderEmail"] ?? user;
        var fromName = _config["Email:SenderName"] ?? "ERP System";

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(user, pass),
            EnableSsl = true
        };

        using var message = new MailMessage
        {
            From = new MailAddress(from, fromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        message.To.Add(new MailAddress(toEmail, toName));

        await client.SendMailAsync(message);
    }


  

}
