namespace DigisureERP.Application.Interfaces;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
    Task SendEmailWithDocumentsAsync(
       string toEmail,
       string toName,
       string subject,
       string body,
       IEnumerable<string> documentNames,
        byte[]? enquiryPdf,
    string? enquiryPdfFileName,
       CancellationToken cancellationToken = default);
}
