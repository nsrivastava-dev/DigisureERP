using System.Data;
using System.Numerics;
using Dapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using static Dapper.SqlMapper;

namespace DigisureERP.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DapperContext _ctx;

    public UserRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = @"
            SELECT u.*, r.Id, r.Name, r.Description, r.IsActive, r.CreatedAt
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.Id
            ORDER BY u.CreatedAt DESC";

        return await _ctx.Connection.QueryAsync<User, Role, User>(sql, (user, role) =>
        {
            user.Role = role;
            return user;
        }, transaction: _ctx.Transaction);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT u.*, r.Id, r.Name, r.Description, r.IsActive, r.CreatedAt
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.Id
            WHERE u.Id = @Id";

        var result = await _ctx.Connection.QueryAsync<User, Role, User>(sql, (user, role) =>
        {
            user.Role = role;
            return user;
        }, new { Id = id }, _ctx.Transaction);

        return result.FirstOrDefault();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT u.*, r.Id, r.Name, r.Description, r.IsActive, r.CreatedAt
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON u.RoleId = r.Id
            WHERE u.Email = @Email";

        var result = await _ctx.Connection.QueryAsync<User, Role, User>(sql, (user, role) =>
        {
            user.Role = role;
            return user;
        }, new { Email = email }, _ctx.Transaction);

        return result.FirstOrDefault();
    }
    public async Task<User?> GetByEmailOrUsernameAsync(string login)
    {
        const string sql = @"
        SELECT 
            u.*,
            r.Id,
            r.Name,
            r.Description,
            r.IsActive,
            r.CreatedAt
        FROM dbo.Users u
        INNER JOIN dbo.Roles r ON u.RoleId = r.Id
        WHERE u.Email = @Login
           OR u.Username = @Login";

        var result = await _ctx.Connection.QueryAsync<User, Role, User>(
            sql,
            (user, role) =>
            {
                user.Role = role;
                return user;
            },
            new { Login = login },
            _ctx.Transaction);

        return result.FirstOrDefault();
    }

    public async Task<int> AddAsync(User entity)
    {
        const string sql = @"Create_ERPUser";
        var parameter = new
        {
            FullName        = entity.FullName,
            Username        = entity.Username,
            Email           = entity.Email       ,
            PasswordHash    = entity.PasswordHash,
            Phone           = entity.Phone       ,
            RoleId          = entity.RoleId     , 
            IsActive        = entity.IsActive   , 
            CreatedAt       = entity.CreatedAt   ,
            CreatedBy       = entity.CreatedBy   

        };

        return await _ctx.Connection.ExecuteScalarAsync<int>(sql, param: parameter, _ctx.Transaction);
    }

    public async Task UpdateAsync(User entity)
    {
        const string sql = @"
            UPDATE dbo.Users SET FullName = @FullName,Username = @Username, Email = @Email, Phone = @Phone,
                   RoleId = @RoleId, IsActive = @IsActive, UpdatedAt = @UpdatedAt, UpdatedBy = @UpdatedBy
            WHERE Id = @Id
Update dbo.UserRoles SET RoleId  = @RoleId WHERE UserId = @Id ";

        await _ctx.Connection.ExecuteAsync(sql, entity, _ctx.Transaction);
    }

    public async Task UpdatePasswordAsync(int userId, string passwordHash)
    {
        const string sql = "UPDATE dbo.Users SET PasswordHash = @Hash, UpdatedAt = SYSUTCDATETIME() WHERE Id = @Id";
        await _ctx.Connection.ExecuteAsync(sql, new { Id = userId, Hash = passwordHash }, _ctx.Transaction);
    }

    // Added by Jaya Srivastava 28 Sept 2026
    public async Task<IEnumerable<DataPeriodDto>> GetDataPeriodsAsync()
    {
        var response = await _ctx.Connection.QueryAsync<DataPeriodDto>(
            "[Admin].[GetDataPeriods]",
            commandType: CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        return response ?? Enumerable.Empty<DataPeriodDto>();
    }

    public async Task<CommonResponse> CreatePasswordResetRequestAsync(PasswordResetRequest entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "ERP_CreatePasswordResetRequest",
           entity,
           commandType: CommandType.StoredProcedure,
           transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;

                if (resData.Success)
                {
                    var emailEvent = await _ctx.Connection.QueryFirstOrDefaultAsync<EmailEvents>("ERP_EmailEvents_Get",param:new {EventCode = "PASSWORD_RESET_REQUEST_RAISED"},
                      commandType: CommandType.StoredProcedure,
                      transaction: _ctx.Transaction);

                    var emailMessage = emailEvent.EmailBody.Replace("{UserName}", entity.Username);

                    var emailParams = new
                    {
                        toRecipients = emailEvent.Recipients,
                        Subject = emailEvent.EmailSubject,
                        BodyHtml = emailMessage,
                        ccRecipients = string.IsNullOrWhiteSpace(emailEvent.CC_Recipients)
        ? null : emailEvent.CC_Recipients,
                        bccRecipients = string.IsNullOrWhiteSpace(emailEvent.BCC_Recipients)
        ? null : emailEvent.BCC_Recipients

                    };

                    using var multi = await _ctx.Connection.QueryMultipleAsync(
                        "ERP_SendEmail",
                        emailParams,
                        commandType: CommandType.StoredProcedure,
                        transaction: _ctx.Transaction
                    );
                    // Ignore all result sets
                    while (!multi.IsConsumed)
                    {
                        await multi.ReadAsync();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }


        return res;
    }

    public async Task<CommonResponse> CreateCustomPlugInAsync(CreateCustomPlugInRequest entity)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "ERP_CreateCustomPlugIn",
           entity,
           commandType: CommandType.StoredProcedure,
           transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }


        return res;
    }

    public async Task<IEnumerable<GetPasswordResetRequest>> GetAllPasswordResetRequestAsync()
    {
        const string sql = @"ERP_GetPasswordResetRequest";

        return await _ctx.Connection.QueryAsync<GetPasswordResetRequest>(sql, transaction: _ctx.Transaction);
    }

    public async Task<GetPasswordResetRequest> GetPasswordResetRequestByIdAsync(int requestId)
    {
        const string sql = @"ERP_GetPasswordResetRequestById";

        var res =  await _ctx.Connection.QueryFirstOrDefaultAsync<GetPasswordResetRequest>(sql, transaction: _ctx.Transaction, param: new
        {
            RequestId = requestId
        });
        return res;
    }

    public async Task<CommonResponse> ConsumePasswordResetRequestAsync(int requestId)
    {
        var res = new CommonResponse();
        try
        {
            var resData = await _ctx.Connection.QueryFirstOrDefaultAsync<CommonResponse>(
           "ERP_ConsumePasswordResetRequest",
           param: new
           {
               RequestId = requestId,
           },
           commandType: CommandType.StoredProcedure,
           transaction: _ctx.Transaction);
            if (resData != null)
            {
                res.Success = resData.Success;
                res.Message = resData.Message;
                res.Code = resData.Code;
            }
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }


        return res;
    }
    public async Task<FinancialYearResponse> GetFinancialYearAsync()
    {
        var response = await _ctx.Connection.QueryFirstOrDefaultAsync<FinancialYearResponse>(
            "ERP_GetFinancialYear",
            commandType:CommandType.StoredProcedure,
            transaction: _ctx.Transaction);

        return response ?? new FinancialYearResponse();
    }
    public async Task<IEnumerable<FinancialYearResponse>> GetFinancialYearListAsync()
    {

        const string sql = @"ERP_GetFinancialYearList";

        return await _ctx.Connection.QueryAsync<FinancialYearResponse>(sql, transaction: _ctx.Transaction);
       
    }

    public async Task<CommonResponse> SendPasswordResetRequestAsync(string ResetLink, string UserEmail)
    {
        var res = new CommonResponse();
        try
        {
                var emailEvent = await _ctx.Connection.QueryFirstOrDefaultAsync<EmailEvents>("ERP_EmailEvents_Get", param: new { EventCode = "SEND_PASSWORD_RESET_REQUEST_LINK" },
                  commandType: CommandType.StoredProcedure,
                  transaction: _ctx.Transaction);

                var emailMessage = emailEvent.EmailBody.Replace("{ResetLink}", ResetLink);

                var emailParams = new
                {
                    toRecipients = UserEmail,
                    Subject = emailEvent.EmailSubject,
                    BodyHtml = emailMessage,
                    ccRecipients = string.IsNullOrWhiteSpace(emailEvent.CC_Recipients)
    ? null : emailEvent.CC_Recipients,
                    bccRecipients = string.IsNullOrWhiteSpace(emailEvent.BCC_Recipients)
    ? null : emailEvent.BCC_Recipients

                };

            using var multi = await _ctx.Connection.QueryMultipleAsync(
                "ERP_SendEmail",
                emailParams,
                commandType: CommandType.StoredProcedure,
                transaction: _ctx.Transaction
            );
            // Ignore all result sets
            while (!multi.IsConsumed)
            {
                await multi.ReadAsync();
            }

            res.Message = "Resent Link sent";
            res.Success = true;
            res.Code = "200";
        }
        catch (Exception ex)
        {
            res.Success = false;
            res.Message = ex.Message;
            res.Code = "999";
        }


        return res;
    }

}
