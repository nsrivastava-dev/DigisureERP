using AutoMapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;
using System.Security.Claims;

namespace DigisureERP.Application.Services;

public class RoleService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public RoleService(IUnitOfWork uow, IMapper mapper)
    {
        _uow    = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
        => _mapper.Map<IEnumerable<RoleDto>>(await _uow.Roles.GetAllAsync());

    public async Task<RoleDto> GetByIdAsync(int id)
    {
        var role = await _uow.Roles.GetByIdAsync(id)
            ?? throw new NotFoundException("Role", id);
        return _mapper.Map<RoleDto>(role);
    }

    public async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        var name = dto.Name.Trim();
        var existing = (await _uow.Roles.GetAllAsync())
            .FirstOrDefault(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
            throw new DomainException($"A role named '{name}' already exists.");

        var entity = new Role
        {
            Name        = name,
            Description = dto.Description?.Trim(),
            IsActive    = true,
            CreatedAt   = DateTime.UtcNow
        };
        entity.Id = await _uow.Roles.AddAsync(entity);
        return _mapper.Map<RoleDto>(entity);
    }

    public async Task UpdateAsync(int id, UpdateRoleDto dto)
    {
        var role = await _uow.Roles.GetByIdAsync(id)
            ?? throw new NotFoundException("Role", id);

        var name = dto.Name.Trim();
        var clash = (await _uow.Roles.GetAllAsync())
            .FirstOrDefault(r => r.Id != id &&
                                 string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));
        if (clash != null)
            throw new DomainException($"A role named '{name}' already exists.");

        role.Name        = name;
        role.Description = dto.Description?.Trim();
        role.IsActive    = dto.IsActive;
        await _uow.Roles.UpdateAsync(role);
    }

    public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync(int userId)
    {
        
        var user = await _uow.Users.GetByIdAsync(userId)
            ?? throw new NotFoundException("User", userId);

        var roleNames = (await _uow.Roles.GetRoleNamesByUserIdAsync(userId)).ToList();
        bool isAdmin = roleNames.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
        return _mapper.Map<IEnumerable<PermissionDto>>(await _uow.Permissions.GetAllAsync(isAdmin));
    }

    public async Task<RolePermissionDto> GetRolePermissionsAsync(int roleId)
    {
        var role = await _uow.Roles.GetByIdAsync(roleId)
            ?? throw new NotFoundException("Role", roleId);
        var grants = await _uow.Permissions.GetRolePermissionGrantsAsync(roleId);
        return new RolePermissionDto
        {
            RoleId      = role.Id,
            RoleName    = role.Name,
            Permissions = grants
        };
    }

    public async Task<bool> AssignPermissionAsync(int roleId, int permissionId)
    {
        _ = await _uow.Roles.GetByIdAsync(roleId)
            ?? throw new NotFoundException("Role", roleId);
        _ = await _uow.Permissions.GetByIdAsync(permissionId)
            ?? throw new NotFoundException("Permission", permissionId);
        return await _uow.Permissions.AssignToRoleAsync(roleId, permissionId);
    }

    public async Task<bool> RemovePermissionAsync(int roleId, int permissionId)
        => await _uow.Permissions.RemoveFromRoleAsync(roleId, permissionId);

    /// <summary>
    /// Atomically replaces the entire permission set for <paramref name="roleId"/>.
    /// Runs DELETE + INSERT inside a transaction so a partial failure leaves
    /// the previous assignment intact.
    /// </summary>
    public async Task SetPermissionsAsync(int roleId, IEnumerable<RolePermissionGrantInputDto> grants)
    {
        _ = await _uow.Roles.GetByIdAsync(roleId)
            ?? throw new NotFoundException("Role", roleId);

        _uow.BeginTransaction();
        try
        {
            await _uow.Permissions.SetForRoleAsync(roleId, grants);
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }
}
