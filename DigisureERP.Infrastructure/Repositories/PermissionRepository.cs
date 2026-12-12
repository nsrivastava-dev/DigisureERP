using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Infrastructure.Persistence;
using System.Data;

namespace DigisureERP.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly DapperContext _ctx;

    public PermissionRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<Permission?> GetByIdAsync(int id) =>
        await _ctx.Connection.QueryFirstOrDefaultAsync<Permission>(
            "SELECT * FROM dbo.Permissions WHERE Id = @Id",
            new { Id = id }, _ctx.Transaction);

    public async Task<IEnumerable<Permission>> GetAllAsync(bool isAdmin = false)
    {
        const string sql = "ERP_GetAllPermissions";
        return await _ctx.Connection.QueryAsync<Permission>(sql, new { IsAdmin = isAdmin }, transaction: _ctx.Transaction,commandType:CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<Permission>> GetByRoleIdAsync(int roleId)
    {
        const string sql = @"
            SELECT p.*
            FROM   dbo.Permissions     p
            JOIN   dbo.RolePermissions rp ON rp.PermissionId = p.Id
            WHERE  rp.RoleId = @RoleId
            ORDER  BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<Permission>(
            sql, new { RoleId = roleId }, _ctx.Transaction);
    }

    public async Task<IEnumerable<Permission>> GetByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT DISTINCT p.*
            FROM   dbo.Permissions     p
            JOIN   dbo.RolePermissions rp ON rp.PermissionId = p.Id
            JOIN   dbo.UserRoles       ur ON ur.RoleId       = rp.RoleId
            WHERE  ur.UserId = @UserId
            ORDER  BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<Permission>(
            sql, new { UserId = userId }, _ctx.Transaction);
    }

    public async Task<IEnumerable<RolePermissionGrantDto>> GetEffectiveGrantsAsync(int userId)
    {
        // Role union (any assigned role granting an action wins) overlaid with
        // per-user overrides (a UserPermissions row replaces the role union for it).
        const string sql = @"
            ;WITH RoleAgg AS (
                SELECT rp.PermissionId,
                       MAX(CAST(rp.CanView   AS INT)) AS CanView,
                       MAX(CAST(rp.CanAdd    AS INT)) AS CanAdd,
                       MAX(CAST(rp.CanEdit   AS INT)) AS CanEdit,
                       MAX(CAST(rp.CanDelete AS INT)) AS CanDelete
                FROM   dbo.RolePermissions rp
                JOIN   dbo.UserRoles       ur ON ur.RoleId = rp.RoleId
                WHERE  ur.UserId = @UserId
                GROUP  BY rp.PermissionId
            )
            SELECT p.Id            AS PermissionId,
                   p.PermissionCode,
                   p.PermissionName,
                   p.MenuParentId,
                   p.Module,
                   p.OrderIndex,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanView   ELSE ISNULL(ra.CanView,   0) END AS BIT) AS CanView,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanAdd    ELSE ISNULL(ra.CanAdd,    0) END AS BIT) AS CanAdd,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanEdit   ELSE ISNULL(ra.CanEdit,   0) END AS BIT) AS CanEdit,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanDelete ELSE ISNULL(ra.CanDelete, 0) END AS BIT) AS CanDelete
            FROM   dbo.Permissions p
            LEFT   JOIN RoleAgg             ra ON ra.PermissionId = p.Id
            LEFT   JOIN dbo.UserPermissions up ON up.PermissionId = p.Id AND up.UserId = @UserId
            WHERE  ra.PermissionId IS NOT NULL OR up.UserId IS NOT NULL
            ORDER  BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<RolePermissionGrantDto>(
            sql, new { UserId = userId }, _ctx.Transaction);
    }

    public async Task<IEnumerable<RolePermissionGrantDto>> GetRolePermissionGrantsAsync(int roleId)
    {
        const string sql = @"
            SELECT p.Id                    AS PermissionId,
                   p.PermissionCode,
                   p.PermissionName,
                   p.MenuParentId,
                   p.Module,
                   p.OrderIndex,
                   ISNULL(rp.CanView,   0) AS CanView,
                   ISNULL(rp.CanAdd,    0) AS CanAdd,
                   ISNULL(rp.CanEdit,   0) AS CanEdit,
                   ISNULL(rp.CanDelete, 0) AS CanDelete
            FROM   dbo.Permissions p
            LEFT   JOIN dbo.RolePermissions rp ON p.Id = rp.PermissionId AND rp.RoleId = @RoleId
            ORDER  BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<RolePermissionGrantDto>(
            sql, new { RoleId = roleId }, _ctx.Transaction);
    }

    public async Task<bool> AssignToRoleAsync(int roleId, int permissionId)
    {
        const string sql = @"
            IF NOT EXISTS (
                SELECT 1 FROM dbo.RolePermissions
                WHERE RoleId = @RoleId AND PermissionId = @PermissionId
            )
                INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
                VALUES (@RoleId, @PermissionId);";
        return await _ctx.Connection.ExecuteAsync(
            sql, new { RoleId = roleId, PermissionId = permissionId }, _ctx.Transaction) >= 0;
    }

    public async Task<bool> RemoveFromRoleAsync(int roleId, int permissionId) =>
        await _ctx.Connection.ExecuteAsync(
            "DELETE FROM dbo.RolePermissions WHERE RoleId = @RoleId AND PermissionId = @PermissionId",
            new { RoleId = roleId, PermissionId = permissionId }, _ctx.Transaction) > 0;

    public async Task SetForRoleAsync(int roleId, IEnumerable<RolePermissionGrantInputDto> grants)
    {
        await _ctx.Connection.ExecuteAsync(
            "DELETE FROM dbo.RolePermissions WHERE RoleId = @RoleId",
            new { RoleId = roleId }, _ctx.Transaction);

        // Only insert modules that have at least one operation granted.
        // A module with all flags false = revoked (no row needed).
        var rows = grants
            .Where(g => g.CanView || g.CanAdd || g.CanEdit || g.CanDelete)
            .GroupBy(g => g.PermissionId)
            .Select(g => g.First())
            .Select(g => new
            {
                RoleId       = roleId,
                g.PermissionId,
                g.CanView,
                g.CanAdd,
                g.CanEdit,
                g.CanDelete
            })
            .ToList();

        if (rows.Count > 0)
            await _ctx.Connection.ExecuteAsync(
                @"INSERT INTO dbo.RolePermissions (RoleId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
                  VALUES (@RoleId, @PermissionId, @CanView, @CanAdd, @CanEdit, @CanDelete)",
                rows, _ctx.Transaction);
    }

    public async Task<IEnumerable<RolePermissionGrantDto>> GetUserPermissionGrantsAsync(int userId)
    {
        // Every permission with the user's EFFECTIVE flags (role union overlaid with overrides).
        const string sql = @"
            ;WITH RoleAgg AS (
                SELECT rp.PermissionId,
                       MAX(CAST(rp.CanView AS INT)) AS CanView, MAX(CAST(rp.CanAdd AS INT)) AS CanAdd,
                       MAX(CAST(rp.CanEdit AS INT)) AS CanEdit, MAX(CAST(rp.CanDelete AS INT)) AS CanDelete
                FROM dbo.RolePermissions rp JOIN dbo.UserRoles ur ON ur.RoleId = rp.RoleId
                WHERE ur.UserId = @UserId GROUP BY rp.PermissionId
            )
            SELECT p.Id AS PermissionId, p.PermissionCode, p.PermissionName, p.MenuParentId, p.Module, p.OrderIndex,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanView   ELSE ISNULL(ra.CanView,   0) END AS BIT) AS CanView,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanAdd    ELSE ISNULL(ra.CanAdd,    0) END AS BIT) AS CanAdd,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanEdit   ELSE ISNULL(ra.CanEdit,   0) END AS BIT) AS CanEdit,
                   CAST(CASE WHEN up.UserId IS NOT NULL THEN up.CanDelete ELSE ISNULL(ra.CanDelete, 0) END AS BIT) AS CanDelete
            FROM dbo.Permissions p
            LEFT JOIN RoleAgg             ra ON ra.PermissionId = p.Id
            LEFT JOIN dbo.UserPermissions up ON up.PermissionId = p.Id AND up.UserId = @UserId
            ORDER BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<RolePermissionGrantDto>(sql, new { UserId = userId }, _ctx.Transaction);
    }

    public async Task<IEnumerable<RolePermissionGrantDto>> GetUserRoleBaselineGrantsAsync(int userId)
    {
        // Every permission with the user's ROLE-union flags only (no overrides).
        const string sql = @"
            ;WITH RoleAgg AS (
                SELECT rp.PermissionId,
                       MAX(CAST(rp.CanView AS INT)) AS CanView, MAX(CAST(rp.CanAdd AS INT)) AS CanAdd,
                       MAX(CAST(rp.CanEdit AS INT)) AS CanEdit, MAX(CAST(rp.CanDelete AS INT)) AS CanDelete
                FROM dbo.RolePermissions rp JOIN dbo.UserRoles ur ON ur.RoleId = rp.RoleId
                WHERE ur.UserId = @UserId GROUP BY rp.PermissionId
            )
            SELECT p.Id AS PermissionId, p.PermissionCode, p.PermissionName, p.MenuParentId, p.Module, p.OrderIndex,
                   CAST(ISNULL(ra.CanView,   0) AS BIT) AS CanView,
                   CAST(ISNULL(ra.CanAdd,    0) AS BIT) AS CanAdd,
                   CAST(ISNULL(ra.CanEdit,   0) AS BIT) AS CanEdit,
                   CAST(ISNULL(ra.CanDelete, 0) AS BIT) AS CanDelete
            FROM dbo.Permissions p
            LEFT JOIN RoleAgg ra ON ra.PermissionId = p.Id
            ORDER BY p.OrderIndex, p.MenuParentId, p.Id";
        return await _ctx.Connection.QueryAsync<RolePermissionGrantDto>(sql, new { UserId = userId }, _ctx.Transaction);
    }

    public async Task SetForUserAsync(int userId, IEnumerable<RolePermissionGrantInputDto> overrides)
    {
        await _ctx.Connection.ExecuteAsync(
            "DELETE FROM dbo.UserPermissions WHERE UserId = @UserId",
            new { UserId = userId }, _ctx.Transaction);

        // Every supplied row is a deliberate override (including all-false revokes).
        var rows = overrides
            .GroupBy(g => g.PermissionId)
            .Select(g => g.First())
            .Select(g => new { UserId = userId, g.PermissionId, g.CanView, g.CanAdd, g.CanEdit, g.CanDelete })
            .ToList();

        if (rows.Count > 0)
            await _ctx.Connection.ExecuteAsync(
                @"INSERT INTO dbo.UserPermissions (UserId, PermissionId, CanView, CanAdd, CanEdit, CanDelete)
                  VALUES (@UserId, @PermissionId, @CanView, @CanAdd, @CanEdit, @CanDelete)",
                rows, _ctx.Transaction);
    }
}
