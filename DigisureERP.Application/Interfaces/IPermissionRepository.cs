using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(int id);
    Task<IEnumerable<Permission>> GetAllAsync(bool isAdmin = false);

    /// <summary>Permissions directly granted to a role via RolePermissions.</summary>
    Task<IEnumerable<Permission>> GetByRoleIdAsync(int roleId);

    /// <summary>
    /// Every permission with the role's access flags (View/Add/Edit/Delete).
    /// Flags are all false for modules the role has no grant on.
    /// </summary>
    Task<IEnumerable<RolePermissionGrantDto>> GetRolePermissionGrantsAsync(int roleId);

    /// <summary>All permissions reachable by a user, resolved through their role.</summary>
    Task<IEnumerable<Permission>> GetByUserIdAsync(int userId);

    /// <summary>
    /// The user's EFFECTIVE permission grants: the union of every role assigned via
    /// UserRoles, then overlaid with any per-user UserPermissions overrides (a row in
    /// UserPermissions replaces the role union for that permission).
    /// Only permissions the user has some relationship to are returned.
    /// </summary>
    Task<IEnumerable<RolePermissionGrantDto>> GetEffectiveGrantsAsync(int userId);

    Task<bool> AssignToRoleAsync(int roleId, int permissionId);
    Task<bool> RemoveFromRoleAsync(int roleId, int permissionId);

    /// <summary>
    /// Atomically replaces every permission grant for <paramref name="roleId"/>.
    /// Only grants with at least one flag set produce a row; everything else is revoked.
    /// Must be called inside an active transaction.
    /// </summary>
    Task SetForRoleAsync(int roleId, IEnumerable<RolePermissionGrantInputDto> grants);

    /// <summary>
    /// Every permission with the user's EFFECTIVE flags (role union overlaid with
    /// per-user overrides) — what the Admin matrix shows for a User target.
    /// </summary>
    Task<IEnumerable<RolePermissionGrantDto>> GetUserPermissionGrantsAsync(int userId);

    /// <summary>
    /// Every permission with the user's ROLE-baseline flags (role union only, no
    /// overrides). Used to diff on save so overrides are stored only where they differ.
    /// </summary>
    Task<IEnumerable<RolePermissionGrantDto>> GetUserRoleBaselineGrantsAsync(int userId);

    /// <summary>
    /// Replaces the user's UserPermissions overrides. Each supplied row is written
    /// verbatim (including all-false rows, which deliberately revoke an inherited grant).
    /// Must be called inside an active transaction.
    /// </summary>
    Task SetForUserAsync(int userId, IEnumerable<RolePermissionGrantInputDto> overrides);
}
