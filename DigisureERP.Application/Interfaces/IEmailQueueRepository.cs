using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IEmailQueueRepository
{
    Task EnqueueAsync(EmailQueue email);
    Task<IEnumerable<EmailQueue>> GetPendingAsync(int batchSize = 10);
    Task UpdateStatusAsync(int id, string status, string? errorMessage = null, DateTime? sentAt = null);
}
