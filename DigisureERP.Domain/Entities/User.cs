using DigisureERP.Domain.Identity;

namespace DigisureERP.Domain.Entities;

public class User : ITokenIdentity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    public Role? Role { get; set; }
    public string RoleName => Role?.Name ?? string.Empty;

    public IEnumerable<(string Type, string Value)> GetAdditionalClaims()
    {
        yield return (TokenClaimTypes.Email, Email);
    }
}

public class PasswordResetRequest
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}


public class GetPasswordResetRequest
{
    public int RequestId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public int? Status { get; set; }
    public string StatusValue { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
}

public class CreateCustomPlugInRequest
{
    public int? UserID { get; set; }
    public string Token { get; set; } = string.Empty;
}