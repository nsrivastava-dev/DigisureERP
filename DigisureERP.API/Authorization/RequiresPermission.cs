using Microsoft.AspNetCore.Authorization;

namespace DigisureERP.API.Authorization;

public enum PermissionOp { View, Add, Edit, Delete }

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequiresPermissionAttribute : AuthorizeAttribute
{
    public RequiresPermissionAttribute(string permissionCode, PermissionOp op)
        : base($"{PermissionPolicyProvider.OpPolicyPrefix}{permissionCode}:{op}")
    {
        PermissionCode = permissionCode;
        Op = op;
    }

    public string PermissionCode { get; }
    public PermissionOp Op { get; }
}

public sealed record RequiresPermissionRequirement(string PermissionCode, PermissionOp Op)
    : IAuthorizationRequirement;

public sealed class RequiresPermissionAuthorizationHandler
    : AuthorizationHandler<RequiresPermissionRequirement>
{
    public const string OpsClaimType = "perm_ops";

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RequiresPermissionRequirement requirement)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var letter = requirement.Op switch
        {
            PermissionOp.View => 'V',
            PermissionOp.Add => 'A',
            PermissionOp.Edit => 'E',
            PermissionOp.Delete => 'D',
            _ => '\0'
        };

        var prefix = requirement.PermissionCode + ":";
        var granted = context.User.Claims.Any(c =>
            c.Type == OpsClaimType &&
            c.Value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
            c.Value[prefix.Length..].IndexOf(letter) >= 0);

        if (granted)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
