using Microsoft.AspNetCore.Authorization;

namespace DigisureERP.API.Authorization;

public sealed record PermissionRequirement(string PermissionCode) : IAuthorizationRequirement;
