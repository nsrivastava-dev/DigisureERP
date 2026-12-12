using System.ComponentModel.DataAnnotations;

namespace DigisureERP.UI.Models;

public class LoginViewModel
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LicenseRequest
{
    public string? ClientName { get; set; }
    public string? ModuleName { get; set; }
}
public class LicenseResponse
{
    public string? message { get; set; }
    public bool? success { get; set; }
    public int? code { get; set; }

    public LicenseData? licenseData { get; set; }
}

public class LicenseData
{
    public string? clientName { get; set; }

    public string? moduleName { get; set; }

    public DateTime? expiryDate { get; set; }

    public string? expiryMessage { get; set; }

    public DateTime? warningDate { get; set; }

    public string? warningMessage { get; set; }

    public string? licenseKey { get; set; }
}
public class ExternalLoginRequest
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}
public class ExternalLoginResponse
{
    public string? token { get; set; }
    public string? expiration { get; set; }
}

public class PasswordResetRequestViewModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;
}
public class PasswordResetLinkResultViewModel
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;
}
public class ChangeFinancialYearRequest
{
    public int FinancialYearID { get; set; }
}