using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly UserService _userService;
    private readonly IPasswordResetTokenRepository _resetTokens;
    private readonly EmailTemplateService _emailTemplates;
    private readonly IConfiguration _config;

    public AuthController(
        AuthService authService,
        UserService userService,
        IPasswordResetTokenRepository resetTokens,
        EmailTemplateService emailTemplates,
        IConfiguration config)
    {
        _authService = authService;
        _userService = userService;
        _resetTokens = resetTokens;
        _emailTemplates = emailTemplates;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var res = await _authService.LoginAsync(request);
        return Ok(res);
    }
       

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var user = await _userService.GetByEmailAsync(dto.Email);
        if (user == null)
            return Ok(new { message = "If the email is registered you will receive a reset link." });

        await _resetTokens.InvalidateByUserIdAsync(user.Id);

        var token = Guid.NewGuid().ToString("N");
        await _resetTokens.CreateAsync(new PasswordResetToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            CreatedAt = DateTime.UtcNow
        });

        var portalUrl = _config["Portal:BaseUrl"] ?? "https://localhost:7061";
        var resetLink = $"{portalUrl}/Auth/ResetPassword?token={token}";

        await _emailTemplates.QueueAsync(user.Email, user.FullName, "password-reset", new()
        {
            ["RECIPIENT_NAME"] = user.FullName,
            ["USER_EMAIL"] = user.Email,
            ["RESET_LINK"] = resetLink,
            ["REQUEST_DATE"] = DateTime.Now.ToString("dd MMM yyyy HH:mm")
        });

        return Ok(new { message = "If the email is registered you will receive a reset link." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var record = await _resetTokens.GetByTokenAsync(dto.Token)
            ?? throw new DomainException("Invalid or expired reset link.");

        if (record.ExpiresAt < DateTime.UtcNow)
        {
            await _resetTokens.MarkUsedAsync(record.Id);
            throw new DomainException("Reset link has expired. Please request a new one.");
        }

        await _userService.ResetPasswordAsync(record.UserId, dto.NewPassword);
        await _resetTokens.MarkUsedAsync(record.Id);

        return Ok(new { message = "Password has been reset successfully." });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        await _userService.ChangePasswordAsync(userId, dto);
        return NoContent();
    }

    [HttpPost("CreatePasswordResetRequest")]
    [AllowAnonymous]
    public async Task<IActionResult> CreatePasswordResetRequest([FromBody] CreatePasswordResetRequestDto dto)
    {
        var res = new CommonResponse();
        res = await _authService.CreatePasswordResetRequestAsync(dto);
        return Ok(res);
    } 
    [HttpPost("ConsumePasswordResetRequest")]
    [AllowAnonymous]
    public async Task<IActionResult> ConsumePasswordResetRequest(int requestId)
    {
        var res = new CommonResponse();
        res = await _authService.ConsumePasswordResetRequestAsync(requestId);
        return Ok(res);
    }

    [HttpPost("CreateCustomPlugIn")]
    [Authorize]
    public async Task<IActionResult> CreateCustomPlugIn([FromBody] CreateCustomPlugInRequestDto dto)
    {
        var res = new CommonResponse();
        res = await _authService.CreateCustomPlugInAsync(dto);
        return Ok(res);
    }

    [HttpPost("SendPasswordResetLink")]
    [Authorize]
    public async Task<IActionResult> SendPasswordResetLink([FromBody] SendPasswordResetLinkRequestDto dto)
    {
        var res = new CommonResponse();
        res = await _authService.SendPasswordResetRequestAsync(dto.ResetLink,dto.RequestId);
        return Ok(res);
    }
}
