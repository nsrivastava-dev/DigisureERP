
using System.Net;
using System.Net.Mail;
using DigisureERP.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace DigisureERP.Infrastructure.Services;

public class MailService : IEmailService
{
    private readonly IConfiguration _config;

    public MailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string body)
    {
        await SendEmailWithDocumentsAsync(
            to,
            to,
            subject,
            body,
            Enumerable.Empty<string>());
    }

    // Existing method: keeps compatibility with current callers.
    public Task SendEmailWithDocumentsAsync(
        string toEmail,
        string toName,
        string subject,
        string body,
        IEnumerable<string> documentNames,
        CancellationToken cancellationToken = default)
    {
        return SendEmailWithDocumentsAsync(
            toEmail,
            toName,
            subject,
            body,
            documentNames,
            null,
            null,
            cancellationToken);
    }

    // New overload: attaches existing documents and generated enquiry PDF.
    public async Task SendEmailWithDocumentsAsync(
        string toEmail,
        string toName,
        string subject,
        string body,
        IEnumerable<string> documentNames,
        byte[]? enquiryPdf,
        string? enquiryPdfFileName,
        CancellationToken cancellationToken = default)
    {
        var host = _config["Email:SmtpHost"]
            ?? throw new InvalidOperationException(
                "Email:SmtpHost not configured.");

        var port = int.Parse(_config["Email:SmtpPort"] ?? "587");
        var user = _config["Email:Username"] ?? string.Empty;
        var pass = _config["Email:Password"] ?? string.Empty;

        var from = _config["Email:FromAddress"] ?? user;
        var fromName = _config["Email:FromName"] ?? "DigisureERP";

        var baseUrl = _config["DocumentSettings:BaseUrl"]
            ?? throw new InvalidOperationException(
                "DocumentSettings:BaseUrl not configured.");

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) ||
            (baseUri.Scheme != Uri.UriSchemeHttp &&
             baseUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "DocumentSettings:BaseUrl must be a valid HTTP or HTTPS URL.");
        }

        using var httpClient = new HttpClient();

        using var smtp = new SmtpClient(host, port)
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

        var attachmentStreams = new List<MemoryStream>();

        try
        {
            // 1. Attach existing indent documents.
            var uniqueDocuments = (documentNames ?? Enumerable.Empty<string>())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var documentName in uniqueDocuments)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var fileName = Path.GetFileName(documentName);

                if (string.IsNullOrWhiteSpace(fileName))
                    continue;

                var documentUrl = new Uri(
                    baseUri,
                    $"Indent/ViewDocument?file={Uri.EscapeDataString(fileName)}");

                using var httpResponse = await httpClient.GetAsync(
                    documentUrl,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                httpResponse.EnsureSuccessStatusCode();

                var fileBytes = await httpResponse.Content
                    .ReadAsByteArrayAsync(cancellationToken);

                if (fileBytes.Length == 0)
                    continue;

                var stream = new MemoryStream(fileBytes);
                attachmentStreams.Add(stream);

                var attachment = new Attachment(
                    stream,
                    fileName,
                    httpResponse.Content.Headers.ContentType?.MediaType
                        ?? "application/octet-stream");

                message.Attachments.Add(attachment);
            }

            // 2. Attach runtime-generated enquiry PDF.
            if (enquiryPdf is { Length: > 0 })
            {
                var pdfFileName = Path.GetFileName(
                    enquiryPdfFileName ?? "Enquiry.pdf");

                if (string.IsNullOrWhiteSpace(pdfFileName))
                    pdfFileName = "Enquiry.pdf";

                var pdfStream = new MemoryStream(enquiryPdf);
                attachmentStreams.Add(pdfStream);

                var pdfAttachment = new Attachment(
                    pdfStream,
                    pdfFileName,
                    "application/pdf");

                message.Attachments.Add(pdfAttachment);
            }
            else if (!string.IsNullOrWhiteSpace(enquiryPdfFileName))
            {
                throw new InvalidOperationException(
                    "An enquiry PDF filename was provided, but its content is empty.");
            }

            // 3. Send email with all attachments.
            cancellationToken.ThrowIfCancellationRequested();

            await smtp.SendMailAsync(message, cancellationToken);
        }
        finally
        {
            // Dispose streams only after the send operation completes.
            foreach (var stream in attachmentStreams)
            {
                stream.Dispose();
            }
        }
    }
}
