using Dapper;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;

namespace DigisureERP.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly DapperContext _ctx;

    public RoleRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        const string sql = "SELECT * FROM dbo.Roles ORDER BY Name";
        return await _ctx.Connection.QueryAsync<Role>(sql, transaction: _ctx.Transaction);
    }

    public async Task<Role?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM dbo.Roles WHERE Id = @Id";
        return await _ctx.Connection.QueryFirstOrDefaultAsync<Role>(sql, new { Id = id }, _ctx.Transaction);
    }

    public async Task<int> AddAsync(Role entity)
    {
        const string sql = @"
            INSERT INTO dbo.Roles (Name, Description, IsActive, CreatedAt)
            VALUES (@Name, @Description, @IsActive, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        return await _ctx.Connection.ExecuteScalarAsync<int>(sql, entity, _ctx.Transaction);
    }

    public async Task UpdateAsync(Role entity)
    {
        const string sql = "UPDATE dbo.Roles SET Name = @Name, Description = @Description, IsActive = @IsActive WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, entity, _ctx.Transaction);
    }

    public async Task<IEnumerable<string>> GetRoleNamesByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT r.Name
            FROM   dbo.Roles     r
            JOIN   dbo.UserRoles ur ON ur.RoleId = r.Id
            WHERE  ur.UserId = @UserId";
        return await _ctx.Connection.QueryAsync<string>(sql, new { UserId = userId }, _ctx.Transaction);
    }
}
