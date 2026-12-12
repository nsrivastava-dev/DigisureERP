using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync();
    Task<Role?> GetByIdAsync(int id);
    Task<int> AddAsync(Role entity);
    Task UpdateAsync(Role entity);

    /// <summary>Names of every role assigned to the user via UserRoles (multi-role).</summary>
    Task<IEnumerable<string>> GetRoleNamesByUserIdAsync(int userId);
}
