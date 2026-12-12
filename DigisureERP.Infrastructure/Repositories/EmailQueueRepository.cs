using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class EmailQueueRepository : IEmailQueueRepository
{
    private readonly DapperContext _ctx;

    public EmailQueueRepository(DapperContext ctx) => _ctx = ctx;

    public async Task EnqueueAsync(EmailQueue email)
    {
        const string sql = @"
            INSERT INTO dbo.EmailQueue (ToEmail, ToName, Subject, Body, Status, CreatedAt)
            VALUES (@ToEmail, @ToName, @Subject, @Body, @Status, @CreatedAt)";
        await _ctx.Connection.ExecuteAsync(sql, email, _ctx.Transaction);
    }

    public async Task<IEnumerable<EmailQueue>> GetPendingAsync(int batchSize = 10)
    {
        var sql = $"SELECT TOP ({batchSize}) * FROM dbo.EmailQueue WHERE Status = 'Pending' ORDER BY CreatedAt";
        return await _ctx.Connection.QueryAsync<EmailQueue>(sql, transaction: _ctx.Transaction);
    }

    public async Task UpdateStatusAsync(int id, string status, string? errorMessage = null, DateTime? sentAt = null)
    {
        const string sql = @"
            UPDATE EmailQueue
            SET Status = @Status,
                ErrorMessage = @ErrorMessage,
                SentAt = @SentAt,
                RetryCount = RetryCount + CASE WHEN @Status = 'Failed' THEN 1 ELSE 0 END
            WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, new { Id = id, Status = status, ErrorMessage = errorMessage,SentAt = sentAt }, _ctx.Transaction);
    }
}
