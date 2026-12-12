using System.Data;
using System.Security.Claims;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;

namespace DigisureERP.Application.Services;

public class AuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly IEmailEventsRepository _emailEventRepo;

    public AuthService(IUnitOfWork uow, ITokenService tokenService, IEmailEventsRepository emailEventRepo)
    {
        _uow = uow;
        _tokenService = tokenService;
        _emailEventRepo = emailEventRepo;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _uow.Users.GetByEmailOrUsernameAsync(request.Email)
           ?? throw new DomainException("Invalid credentials.");

        var financialYear = await _uow.Users.GetFinancialYearAsync();

        if(financialYear.FinancialYearID == 0)
        {
            throw new DomainException("Financial Year not found.");
        }

        if (!user.IsActive)
            throw new DomainException("Account is deactivated.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new DomainException("Invalid credentials.");

        // EFFECTIVE permissions: union across every role in UserRoles, overlaid with
        // per-user UserPermissions overrides.
        var grants = (await _uow.Permissions.GetEffectiveGrantsAsync(user.Id))
            .Where(g => g.CanView || g.CanAdd || g.CanEdit || g.CanDelete)
            .ToList();

        var roleNames = (await _uow.Roles.GetRoleNamesByUserIdAsync(user.Id)).ToList();
        var rolesList = roleNames.Count > 0 ? roleNames
                      : !string.IsNullOrEmpty(user.Role?.Name) ? new List<string> { user.Role!.Name }
                      : new List<string>();

        var permissionCodes = grants.Select(g => g.PermissionCode);
        var operationClaims = grants.Select(g => ("perm_ops", $"{g.PermissionCode}:{OpFlags(g)}"));

        // One Role claim per assigned role beyond the primary (the token service adds the
        // primary from the identity). Powers multi-role checks and the Admin bypass.
        var primary = user.Role?.Name ?? string.Empty;
        var roleClaims = roleNames
            .Where(r => !string.Equals(r, primary, StringComparison.OrdinalIgnoreCase))
            .Select(r => (ClaimTypes.Role, r));

        var token = _tokenService.GenerateToken(
            user, permissionCodes, extraClaims: operationClaims.Concat(roleClaims));

        return new LoginResponseDto
        {
            Token       = token,
            UserId       = user.Id,
            FullName    = user.FullName,
            Email       = user.Email,
            FinancialYearId = financialYear.FinancialYearID,
            FinancialYearName = financialYear.FinancialYearName,
            Role        = string.Join(", ", rolesList),
            Roles       = rolesList.AsReadOnly(),
            Permissions = grants.ToDictionary(
                              g => g.PermissionCode,
                              g => new PermissionActionsDto { CanView = g.CanView, CanAdd = g.CanAdd, CanEdit = g.CanEdit, CanDelete = g.CanDelete },
                              StringComparer.OrdinalIgnoreCase)
        };
    }

    private static string OpFlags(RolePermissionGrantDto grant)
    {
        var flags = string.Empty;
        if (grant.CanView) flags += "V";
        if (grant.CanAdd) flags += "A";
        if (grant.CanEdit) flags += "E";
        if (grant.CanDelete) flags += "D";
        return flags;
    }

    public async Task<CommonResponse> CreatePasswordResetRequestAsync(CreatePasswordResetRequestDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new PasswordResetRequest
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Passsword),
            };
            var result = await _uow.Users.CreatePasswordResetRequestAsync(entity);
            if (result != null)
            {
                res.Code = result.Code;
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }

    public async Task<CommonResponse> ConsumePasswordResetRequestAsync(int requestId)
    {
        var res = new CommonResponse();
        try
        {
            
            var result = await _uow.Users.ConsumePasswordResetRequestAsync(requestId);
            if (result != null)
            {
                res.Code = result.Code;
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }

    public async Task<CommonResponse> CreateCustomPlugInAsync(CreateCustomPlugInRequestDto dto)
    {
        var res = new CommonResponse();
        try
        {
            var entity = new CreateCustomPlugInRequest
            {
                Token = dto.Token,
                UserID = dto.UserID,
            };
            var result = await _uow.Users.CreateCustomPlugInAsync(entity);
            if (result != null)
            {
                res.Code = result.Code;
                res.Success = result.Success;
                res.Message = result.Message;
            }
        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }


    public async Task<CommonResponse> SendPasswordResetRequestAsync(string resetLink,int requestId)
    {
        var res = new CommonResponse();
        try
        {
            var requestData = await _uow.Users.GetPasswordResetRequestByIdAsync(requestId);

            var result = await _uow.Users.SendPasswordResetRequestAsync(resetLink, requestData.UserEmail);
            res = result;

            return res;



        }
        catch (Exception ex)
        {
            res.Code = "999";
            res.Success = false;
            res.Message = ex.Message;
        }
        return res;
    }
}
