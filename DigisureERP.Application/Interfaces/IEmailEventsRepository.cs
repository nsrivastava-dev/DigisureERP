using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IEmailEventsRepository
{
    Task<IEnumerable<EmailEvents>> GetAllAsync();
    Task<EmailEvents?> GetByKeyAsync(string eventCode);
    Task UpdateAsync(EmailEvents entity);
}
