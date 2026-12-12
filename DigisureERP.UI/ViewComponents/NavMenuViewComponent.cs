using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.ViewComponents;

public class NavMenuViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var menuJson = HttpContext.Session.GetString("UserMenu");

        var data = string.IsNullOrEmpty(menuJson)
            ? null
            : JsonHelper.Deserialize<UserPermissionsDto>(menuJson);

        var tree = data?.MenuItems ?? new List<MenuItemDto>();

        /*
         * IMPORTANT:
         *
         * Do NOT flatten the menu for single-module users.
         *
         * The MenuItems already contain the complete parent/child
         * hierarchy through MenuItemDto.Children.
         *
         * Returning the tree directly allows _NavNode.cshtml to
         * recursively render:
         *
         * Finance
         *   ├── Activities
         *   ├── Masters
         *   ├── Processes
         *   │     ├── Direct Purchase
         *   │     └── Purchase Register
         *   └── Reports
         *         └── Sales Register
         *
         * This is also how the Admin menu is already working.
         */

        return View(
            (IReadOnlyList<MenuItemDto>)tree
        );
    }

    // Distinct business modules across every node (excludes the cross-cutting "System").
    private static void CollectModules(IEnumerable<MenuItemDto> items, ISet<string> set)
    {
        foreach (var it in items)
        {
            if (!string.IsNullOrEmpty(it.Module) &&
                !string.Equals(it.Module, "System", StringComparison.OrdinalIgnoreCase))
                set.Add(it.Module!);
            if (it.Children.Count > 0) CollectModules(it.Children, set);
        }
    }

    private static void CollectLeaves(IEnumerable<MenuItemDto> items, List<MenuItemDto> sink)
    {
        foreach (var it in items)
        {
            if (!string.IsNullOrEmpty(it.Url)) sink.Add(it);
            if (it.Children.Count > 0) CollectLeaves(it.Children, sink);
        }
    }
}
