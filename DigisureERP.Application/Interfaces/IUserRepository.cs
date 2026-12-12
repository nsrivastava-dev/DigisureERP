using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByEmailOrUsernameAsync(string userName);
    Task<int> AddAsync(User entity);
    Task UpdateAsync(User entity);
    Task UpdatePasswordAsync(int userId, string passwordHash);
    Task<CommonResponse> CreatePasswordResetRequestAsync(PasswordResetRequest entity);
    Task<CommonResponse> CreateCustomPlugInAsync(CreateCustomPlugInRequest entity);

    Task<IEnumerable<GetPasswordResetRequest>> GetAllPasswordResetRequestAsync();
    Task<CommonResponse> ConsumePasswordResetRequestAsync(int requestId);
    Task<GetPasswordResetRequest> GetPasswordResetRequestByIdAsync(int requestId);

    Task<CommonResponse> SendPasswordResetRequestAsync(string ResetLink,string UserEmail);

    // Added by Jaya Srivastava 28 Sept 2026
    Task<IEnumerable<DataPeriodDto>> GetDataPeriodsAsync();
    Task<FinancialYearResponse> GetFinancialYearAsync();
    Task<IEnumerable<FinancialYearResponse>> GetFinancialYearListAsync();
}
