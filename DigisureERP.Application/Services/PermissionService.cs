using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;

namespace DigisureERP.Application.Services;

public class PermissionService
{
    private readonly IUnitOfWork _uow;

    public PermissionService(IUnitOfWork uow) => _uow = uow;

    public async Task<UserPermissionsDto> GetUserMenuAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var roleNames = (await _uow.Roles.GetRoleNamesByUserIdAsync(userId)).ToList();
        bool isAdmin  = roleNames.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));

        var allPerms = (await _uow.Permissions.GetAllAsync(isAdmin)).ToList();

        Dictionary<string, PermissionActionsDto> map;
        IEnumerable<Permission> viewable;

        if (isAdmin)
        {
            // Admin sees and can do everything.
            map = allPerms.ToDictionary(
                p => p.PermissionCode,
                _ => new PermissionActionsDto { CanView = true, CanAdd = true, CanEdit = true, CanDelete = true },
                StringComparer.OrdinalIgnoreCase);
            viewable = allPerms;
        }
        else
        {
            var grants = (await _uow.Permissions.GetEffectiveGrantsAsync(userId)).ToList();
            map = grants.ToDictionary(
                g => g.PermissionCode,
                g => new PermissionActionsDto { CanView = g.CanView, CanAdd = g.CanAdd, CanEdit = g.CanEdit, CanDelete = g.CanDelete },
                StringComparer.OrdinalIgnoreCase);

            var viewableIds = grants.Where(g => g.CanView).Select(g => g.PermissionId).ToHashSet();

            // Include the ancestor chain of every viewable leaf so parent menu groups
            // still render even when the container node itself wasn't granted directly.
            var byId = allPerms.ToDictionary(p => p.Id);
            foreach (var id in viewableIds.ToList())
            {
                var parent = byId.TryGetValue(id, out var p) ? p.MenuParentId : null;
                while (parent is int pid && viewableIds.Add(pid))
                    parent = byId.TryGetValue(pid, out var anc) ? anc.MenuParentId : null;
            }

            viewable = allPerms.Where(p => viewableIds.Contains(p.Id));
        }

        var visibleDtos = viewable.Select(ToDto).ToList().AsReadOnly();

        return new UserPermissionsDto
        {
            UserId          = user.Id,
            UserName        = user.FullName,
            Role            = roleNames.Count > 0 ? string.Join(", ", roleNames) : (user.Role?.Name ?? string.Empty),
            PermissionCodes = map.Where(kv => kv.Value.CanView).Select(kv => kv.Key).ToList().AsReadOnly(),
            Permissions     = map,
            MenuItems       = BuildMenuTree(visibleDtos)
        };
    }

    /// <summary>Effective permission map (code → V/A/E/D) for service-level checks.</summary>
    public async Task<IReadOnlyDictionary<string, PermissionActionsDto>> GetEffectiveMapAsync(int userId)
    {
        var roleNames = (await _uow.Roles.GetRoleNamesByUserIdAsync(userId)).ToList();
        if (roleNames.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase)))
        {
            return (await _uow.Permissions.GetAllAsync()).ToDictionary(
                p => p.PermissionCode,
                _ => new PermissionActionsDto { CanView = true, CanAdd = true, CanEdit = true, CanDelete = true },
                StringComparer.OrdinalIgnoreCase);
        }

        return (await _uow.Permissions.GetEffectiveGrantsAsync(userId)).ToDictionary(
            g => g.PermissionCode,
            g => new PermissionActionsDto { CanView = g.CanView, CanAdd = g.CanAdd, CanEdit = g.CanEdit, CanDelete = g.CanDelete },
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>True if the map grants <paramref name="action"/> on <paramref name="code"/>.</summary>
    public static bool HasPermission(
        IReadOnlyDictionary<string, PermissionActionsDto> map, string code, PermissionAction action)
        => map.TryGetValue(code, out var a) && action switch
        {
            PermissionAction.View   => a.CanView,
            PermissionAction.Add    => a.CanAdd,
            PermissionAction.Edit   => a.CanEdit,
            PermissionAction.Delete => a.CanDelete,
            _                       => false
        };

    /// <summary>Throws ForbiddenException("Access Denied") (→ HTTP 403) when not granted.</summary>
    public static void Require(
        IReadOnlyDictionary<string, PermissionActionsDto> map, string code, PermissionAction action)
    {
        if (!HasPermission(map, code, action))
            throw new ForbiddenException();
    }

    private static PermissionDto ToDto(Permission p) => new()
    {
        Id             = p.Id,
        PermissionCode = p.PermissionCode,
        PermissionName = p.PermissionName,
        MenuParentId   = p.MenuParentId,
        Url            = p.Url,
        Icon           = p.Icon,
        Module         = p.Module,
        OrderIndex     = p.OrderIndex
    };

    private static IReadOnlyList<MenuItemDto> BuildMenuTree(IReadOnlyList<PermissionDto> flat)
        => flat.Where(p => p.MenuParentId is null)
               .OrderBy(p => p.OrderIndex)
               .Select(p => ToMenuItem(p, flat))
               .ToList()
               .AsReadOnly();

    private static MenuItemDto ToMenuItem(PermissionDto p, IReadOnlyList<PermissionDto> all)
        => new()
        {
            Id             = p.Id,
            PermissionCode = p.PermissionCode,
            PermissionName = p.PermissionName,
            MenuParentId   = p.MenuParentId,
            Url            = p.Url,
            Icon           = p.Icon,
            Module         = p.Module,
            OrderIndex     = p.OrderIndex,
            Children       = all.Where(c => c.MenuParentId == p.Id)
                                .OrderBy(c => c.OrderIndex)
                                .Select(c => ToMenuItem(c, all))
                                .ToList()
        };
}
