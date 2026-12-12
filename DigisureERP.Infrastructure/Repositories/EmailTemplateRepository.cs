using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class EmailTemplateRepository : IEmailTemplateRepository
{
    private readonly DapperContext _ctx;

    public EmailTemplateRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<EmailTemplate>> GetAllAsync()
    {
        const string sql = "SELECT * FROM dbo.EmailTemplates ORDER BY Category, Name";
        return await _ctx.Connection.QueryAsync<EmailTemplate>(sql, transaction: _ctx.Transaction);
    }

    public async Task<EmailTemplate?> GetByKeyAsync(string templateKey)
    {
        const string sql = "SELECT * FROM dbo.EmailTemplates WHERE TemplateKey = @Key";
        return await _ctx.Connection.QueryFirstOrDefaultAsync<EmailTemplate>(sql, new { Key = templateKey }, _ctx.Transaction);
    }

    public async Task UpdateAsync(EmailTemplate entity)
    {
        const string sql = @"
            UPDATE dbo.EmailTemplates SET Subject = @Subject, BodyHtml = @BodyHtml,
                   IsActive = @IsActive, UpdatedBy = @UpdatedBy, UpdatedAt = SYSUTCDATETIME()
            WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, entity, _ctx.Transaction);
    }
}
