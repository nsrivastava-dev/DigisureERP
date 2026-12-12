namespace DigisureERP.Application.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int RoleId { get; set; }
}

public class UpdateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; }
}

public class DataPeriodDto
{
    public int DCode { get; set; }
    public string DName { get; set; } = string.Empty;
}

public class PasswordResetRequestDto
{
    public int RequestId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public int? Status { get; set; }
    public string StatusValue { get; set; } = string.Empty;
}

public class CheckChildRecordsResultDto
{
    public string? Message { get; set; }
    public bool? Success { get; set; }
    public string? Code { get; set; }

    public bool? CanDelete { get; set; }

    public string? ParentTable { get; set; }
    public string? PrimaryKeyColumn { get; set; }
    public string? PrimaryKeyValue { get; set; }

    public string? ChildSchema { get; set; }
    public string? ChildTable { get; set; }
    public string? ForeignKeyName { get; set; }
    public string? ForeignKeyColumn { get; set; }

    public long? RecordCount { get; set; }
}