using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace DigisureERP.API.Authorization;

public sealed class PermissionPolicyProvider : IAuthorizationPolicyProvider
{
    internal const string PolicyPrefix = "Permission:";
    internal const string OpPolicyPrefix = "PermOp:";

    private readonly DefaultAuthorizationPolicyProvider _fallback;

    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options)
        => _fallback = new DefaultAuthorizationPolicyProvider(options);

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(OpPolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var spec = policyName[OpPolicyPrefix.Length..];
            var sep = spec.LastIndexOf(':');
            var code = spec[..sep];
            var op = Enum.Parse<PermissionOp>(spec[(sep + 1)..], ignoreCase: true);

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new RequiresPermissionRequirement(code, op))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        if (policyName.StartsWith(PolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var code = policyName[PolicyPrefix.Length..];
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(code))
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return _fallback.GetPolicyAsync(policyName);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        => _fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        => _fallback.GetFallbackPolicyAsync();
}
