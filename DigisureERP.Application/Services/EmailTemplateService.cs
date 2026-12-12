using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;

namespace DigisureERP.Application.Services;

public class EmailTemplateService
{
    private readonly IEmailTemplateRepository _templates;
    private readonly IEmailQueueRepository    _queue;

    public EmailTemplateService(IEmailTemplateRepository templates, IEmailQueueRepository queue)
    {
        _templates = templates;
        _queue     = queue;
    }

    public async Task<IEnumerable<EmailTemplateDto>> GetAllAsync()
        => (await _templates.GetAllAsync()).Select(Map);

    public async Task<EmailTemplateDto> GetByKeyAsync(string key)
    {
        var t = await _templates.GetByKeyAsync(key)
            ?? throw new NotFoundException("EmailTemplate", key);
        return Map(t);
    }

    public async Task UpdateAsync(string key, UpdateEmailTemplateDto dto, string updatedBy)
    {
        var t = await _templates.GetByKeyAsync(key)
            ?? throw new NotFoundException("EmailTemplate", key);

        t.Subject   = dto.Subject;
        t.BodyHtml  = dto.BodyHtml;
        t.UpdatedBy = updatedBy;
        t.UpdatedAt = DateTime.UtcNow;

        await _templates.UpdateAsync(t);
    }

    public async Task QueueAsync(
        string toEmail,
        string toName,
        string templateKey,
        Dictionary<string, string> tokens)
    {
        var t = await _templates.GetByKeyAsync(templateKey);
        if (t == null || !t.IsActive) return;

        await _queue.EnqueueAsync(new EmailQueue
        {
            ToEmail   = toEmail,
            ToName    = toName,
            Subject   = ApplyTokens(t.Subject,   tokens),
            Body      = ApplyTokens(t.BodyHtml,  tokens),
            Status    = "Pending",
            CreatedAt = DateTime.UtcNow
        });
    }

    private static string ApplyTokens(string text, Dictionary<string, string> tokens)
    {
        foreach (var (key, value) in tokens)
            text = text.Replace($"{{{{{key}}}}}", value ?? string.Empty);
        return text;
    }

    private static EmailTemplateDto Map(EmailTemplate t) => new()
    {
        Id          = t.Id,
        TemplateKey = t.TemplateKey,
        Name        = t.Name,
        Category    = t.Category,
        Subject     = t.Subject,
        BodyHtml    = t.BodyHtml,
        IsActive    = t.IsActive,
        UpdatedBy   = t.UpdatedBy,
        UpdatedAt   = t.UpdatedAt
    };
}
