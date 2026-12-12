using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class EmailEventsRepository : IEmailEventsRepository
{
    private readonly DapperContext _ctx;

    public EmailEventsRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<EmailEvents>> GetAllAsync()
    {
        const string sql = "SELECT * FROM dbo.EmailTemplates ORDER BY Category, Name";
        return await _ctx.Connection.QueryAsync<EmailEvents>(sql, transaction: _ctx.Transaction);
    }

    public async Task<EmailEvents?> GetByKeyAsync(string templateKey)
    {
        const string sql = "SELECT * FROM dbo.EmailTemplates WHERE TemplateKey = @Key";
        return await _ctx.Connection.QueryFirstOrDefaultAsync<EmailEvents>(sql, new { Key = templateKey }, _ctx.Transaction);
    }

    public async Task UpdateAsync(EmailEvents entity)
    {
        const string sql = @"
            UPDATE dbo.EmailTemplates SET Subject = @Subject, BodyHtml = @BodyHtml,
                   IsActive = @IsActive, UpdatedBy = @UpdatedBy, UpdatedAt = SYSUTCDATETIME()
            WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, entity, _ctx.Transaction);
    }
}
