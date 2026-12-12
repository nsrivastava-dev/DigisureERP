using DigisureERP.Application.DTOs;
using Microsoft.AspNetCore.Http;

namespace DigisureERP.UI.Services;

/// <summary>
/// Per-request view of the signed-in user's effective permissions, read once from
/// the session payload (UserMenu) that the login flow stored. Backs the
/// asp-permission TagHelper and the module-boundary action filter.
/// </summary>
public class PermissionContext
{
    private readonly IHttpContextAccessor _http;
    private UserPermissionsDto? _cache;
    private bool _loaded;

    public PermissionContext(IHttpContextAccessor http) => _http = http;

    private UserPermissionsDto? Data
    {
        get
        {
            if (_loaded) return _cache;
            _loaded = true;
            var json = _http.HttpContext?.Session.GetString("UserMenu");
            _cache = string.IsNullOrEmpty(json) ? null : JsonHelper.Deserialize<UserPermissionsDto>(json);
            return _cache;
        }
    }

    public bool IsAdmin => _http.HttpContext?.User?.IsInRole("Admin") ?? false;

    public IReadOnlyDictionary<string, PermissionActionsDto> Permissions
        => Data?.Permissions ?? new Dictionary<string, PermissionActionsDto>();

    /// <summary>True when the user is granted <paramref name="action"/> on <paramref name="code"/> (Admin always true).</summary>
    public bool Has(string code, PermissionAction action)
    {
        if (IsAdmin) return true;
        return Permissions.TryGetValue(code, out var a) && action switch
        {
            PermissionAction.View   => a.CanView,
            PermissionAction.Add    => a.CanAdd,
            PermissionAction.Edit   => a.CanEdit,
            PermissionAction.Delete => a.CanDelete,
            _                       => false
        };
    }

    /// <summary>Distinct modules the user can see (from the rendered menu items).</summary>
    public ISet<string> AccessibleModules
    {
        get
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var d = Data;
            if (d != null) Walk(d.MenuItems, set);
            return set;
        }
    }

    private static void Walk(IEnumerable<MenuItemDto> items, ISet<string> set)
    {
        foreach (var it in items)
        {
            if (!string.IsNullOrEmpty(it.Module)) set.Add(it.Module!);
            if (it.Children.Count > 0) Walk(it.Children, set);
        }
    }
}
