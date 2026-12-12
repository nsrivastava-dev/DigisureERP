using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;

namespace DigisureERP.Application.Services;

public class UserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _uow.Users.GetAllAsync();
        return users.Select(u => new UserDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Username = u.Username,
            Email = u.Email,
            Phone = u.Phone,
            RoleId = u.RoleId,
            RoleName = u.Role?.Name ?? string.Empty,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt
        });
    }

    public Task<User?> GetByEmailAsync(string email) => _uow.Users.GetByEmailAsync(email);

    public async Task<UserDto> CreateAsync(CreateUserDto dto, string createdBy)
    {
        var existing = await _uow.Users.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new DomainException("A user with this email already exists.");

        var entity = new User
        {
            FullName = dto.FullName.Trim(),
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            RoleId = dto.RoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        entity.Id = await _uow.Users.AddAsync(entity);

        return new UserDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Username = entity.Username,
            Email = entity.Email,
            Phone = entity.Phone,
            RoleId = entity.RoleId,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task UpdateAsync(int id, UpdateUserDto dto, string updatedBy)
    {
        var user = await _uow.Users.GetByIdAsync(id)
            ?? throw new NotFoundException("User", id);

        user.FullName = dto.FullName.Trim();
        user.Username = dto.Username.Trim();
        user.Email = dto.Email.Trim().ToLowerInvariant();
        user.Phone = dto.Phone;
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        user.UpdatedBy = updatedBy;

        await _uow.Users.UpdateAsync(user);
    }

    public async Task ResetPasswordAsync(int userId, string newPassword)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _uow.Users.UpdatePasswordAsync(userId, hash);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new DomainException("Current password is incorrect.");

        var hash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _uow.Users.UpdatePasswordAsync(userId, hash);
    }

    // ── Per-user permission overrides (Admin matrix, User target) ──────────────

    public async Task<UserPermissionDto> GetUserPermissionsAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);
        var grants = await _uow.Permissions.GetUserPermissionGrantsAsync(userId);
        return new UserPermissionDto { UserId = user.Id, UserName = user.FullName, Permissions = grants };
    }

    /// <summary>
    /// Persists per-user overrides. Only permissions whose flags differ from the
    /// user's role baseline are stored, so the user keeps inheriting from roles
    /// everywhere else. Runs in a transaction.
    /// </summary>
    public async Task SetUserPermissionsAsync(int userId, IEnumerable<RolePermissionGrantInputDto> grants)
    {
        _ = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var baseline = (await _uow.Permissions.GetUserRoleBaselineGrantsAsync(userId))
            .ToDictionary(g => g.PermissionId);

        var overrides = grants.Where(g =>
            !baseline.TryGetValue(g.PermissionId, out var b) ||
            b.CanView != g.CanView || b.CanAdd != g.CanAdd ||
            b.CanEdit != g.CanEdit || b.CanDelete != g.CanDelete)
            .ToList();

        _uow.BeginTransaction();
        try
        {
            await _uow.Permissions.SetForUserAsync(userId, overrides);
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }

    // Added by Jaya Srivastava 28 Sept 2026
    public async Task<IEnumerable<DataPeriodDto>> GetDataPeriodsAsync()
    {
        var dataPeriods = await _uow.Users.GetDataPeriodsAsync();

        return dataPeriods ?? Enumerable.Empty<DataPeriodDto>();
    }
     public async Task<IEnumerable<FinancialYearResponse>> GetFinancialYearListAsync()
    {
        var finacialYearList = await _uow.Users.GetFinancialYearListAsync();

        return finacialYearList ?? Enumerable.Empty<FinancialYearResponse>();
    }


    public async Task<IEnumerable<PasswordResetRequestDto>> GetAllPasswordResetRequestAsync()
    {
        var users = await _uow.Users.GetAllPasswordResetRequestAsync();
        return users.Select(u => new PasswordResetRequestDto
        {
            RequestId = u.RequestId,
            Username = u.Username,
            PasswordHash = u.PasswordHash,
            CreatedAt = u.CreatedAt,
            Status = u.Status,
            StatusValue = u.StatusValue,
            
        });
    }


}
