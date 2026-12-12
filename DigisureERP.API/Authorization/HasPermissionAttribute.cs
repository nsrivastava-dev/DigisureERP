using Microsoft.AspNetCore.Authorization;

namespace DigisureERP.API.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permissionCode)
        : base($"{PermissionPolicyProvider.PolicyPrefix}{permissionCode}")
    {
        PermissionCode = permissionCode;
    }

    public string PermissionCode { get; }
}
