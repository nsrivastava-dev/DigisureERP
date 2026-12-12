using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IEmailTemplateRepository
{
    Task<IEnumerable<EmailTemplate>> GetAllAsync();
    Task<EmailTemplate?> GetByKeyAsync(string templateKey);
    Task UpdateAsync(EmailTemplate entity);
}
