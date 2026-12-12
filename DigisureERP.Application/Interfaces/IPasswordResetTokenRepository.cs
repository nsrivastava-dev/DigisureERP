using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task CreateAsync(PasswordResetToken token);
    Task<PasswordResetToken?> GetByTokenAsync(string token);
    Task MarkUsedAsync(int id);
    Task InvalidateByUserIdAsync(int userId);
}
