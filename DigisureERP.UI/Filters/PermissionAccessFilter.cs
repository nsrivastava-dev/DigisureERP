using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DigisureERP.UI.Filters;

/// <summary>
/// Module boundary guard. A controller tagged with [Module("Finance")] is only
/// reachable by users who have at least one permission in that module — otherwise
/// they are redirected to AccessDenied regardless of the URL they typed. Controllers
/// without a [Module] attribute (e.g. Dashboard, Admin) are unaffected.
/// </summary>
public class PermissionAccessFilter : IActionFilter
{
    private readonly PermissionContext _perms;

    public PermissionAccessFilter(PermissionContext perms) => _perms = perms;

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor cad) return;

        var module = cad.ControllerTypeInfo
            .GetCustomAttributes(typeof(ModuleAttribute), inherit: true)
            .Cast<ModuleAttribute>()
            .FirstOrDefault()?.Module;

        if (string.IsNullOrEmpty(module)) return;   // not a module-scoped controller
        if (_perms.IsAdmin) return;
        if (_perms.AccessibleModules.Contains(module)) return;

        context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}

/// <summary>Tags a UI controller as belonging to a functional module (e.g. "Finance").</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class ModuleAttribute : Attribute
{
    public string Module { get; }
    public ModuleAttribute(string module) => Module = module;
}
