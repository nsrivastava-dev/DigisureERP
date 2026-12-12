namespace DigisureERP.Application.DTOs;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int FinancialYearId { get; set; }
    public int UserId { get; set; }
    public string FinancialYearName { get; set; } = string.Empty;

    /// <summary>Comma-joined role names (back-compat display).</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Every role assigned to the user (multi-role).</summary>
    public IReadOnlyList<string> Roles { get; set; } = [];

    /// <summary>Effective permission map (code → V/A/E/D) after role-union + overrides.</summary>
    public IReadOnlyDictionary<string, PermissionActionsDto> Permissions { get; set; }
        = new Dictionary<string, PermissionActionsDto>();
}

public class ForgotPasswordDto
{
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordDto
{
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class CreatePasswordResetRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Passsword { get; set; } = string.Empty;
}
public class CreateCustomPlugInRequestDto
{
    public string Token { get; set; } = string.Empty;
    public int? UserID { get; set; }
}
public class SendPasswordResetLinkRequestDto
{
    public string ResetLink { get; set; } = string.Empty;
    public int RequestId { get; set; }
}

