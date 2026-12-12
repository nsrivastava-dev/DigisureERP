using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class GreetingRepository : IGreetingRepository
{
    private readonly DapperContext _ctx;

    public GreetingRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Greeting>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, Message, IsActive, CreatedAt, CreatedBy
            FROM dbo.Greetings
            WHERE IsActive = 1
            ORDER BY CreatedAt DESC";

        return await _ctx.Connection.QueryAsync<Greeting>(sql, transaction: _ctx.Transaction);
    }

    public async Task<Greeting?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, Message, IsActive, CreatedAt, CreatedBy
            FROM dbo.Greetings
            WHERE Id = @Id";

        return await _ctx.Connection.QueryFirstOrDefaultAsync<Greeting>(sql, new { Id = id }, _ctx.Transaction);
    }

    public async Task<int> AddAsync(Greeting entity)
    {
        const string sql = @"
            INSERT INTO dbo.Greetings (Message, IsActive, CreatedAt, CreatedBy)
            VALUES (@Message, @IsActive, @CreatedAt, @CreatedBy);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await _ctx.Connection.ExecuteScalarAsync<int>(sql, entity, _ctx.Transaction);
    }
}
