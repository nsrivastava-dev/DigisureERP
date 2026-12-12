using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly DapperContext _ctx;

    public PasswordResetTokenRepository(DapperContext ctx) => _ctx = ctx;

    public async Task CreateAsync(PasswordResetToken token)
    {
        const string sql = @"
            INSERT INTO dbo.PasswordResetTokens (UserId, Token, ExpiresAt, IsUsed, CreatedAt)
            VALUES (@UserId, @Token, @ExpiresAt, @IsUsed, @CreatedAt)";
        await _ctx.Connection.ExecuteAsync(sql, token, _ctx.Transaction);
    }

    public async Task<PasswordResetToken?> GetByTokenAsync(string token)
    {
        const string sql = "SELECT * FROM dbo.PasswordResetTokens WHERE Token = @Token AND IsUsed = 0";
        return await _ctx.Connection.QueryFirstOrDefaultAsync<PasswordResetToken>(sql, new { Token = token }, _ctx.Transaction);
    }

    public async Task MarkUsedAsync(int id)
    {
        const string sql = "UPDATE dbo.PasswordResetTokens SET IsUsed = 1 WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, new { Id = id }, _ctx.Transaction);
    }

    public async Task InvalidateByUserIdAsync(int userId)
    {
        const string sql = "UPDATE dbo.PasswordResetTokens SET IsUsed = 1 WHERE UserId = @UserId AND IsUsed = 0";
        await _ctx.Connection.ExecuteAsync(sql, new { UserId = userId }, _ctx.Transaction);
    }
}
