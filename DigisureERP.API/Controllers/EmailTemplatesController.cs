using System.Security.Claims;
using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/email-templates")]
[Authorize]
//[HasPermission(PermissionCodes.ManageEmailTemplates)]
public class EmailTemplatesController : ControllerBase
{
    private readonly EmailTemplateService _service;

    public EmailTemplatesController(EmailTemplateService service) => _service = service;

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageEmailTemplates, PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{key}")]
    //[RequiresPermission(PermissionCodes.ManageEmailTemplates, PermissionOp.View)]
    public async Task<IActionResult> GetByKey(string key)
        => Ok(await _service.GetByKeyAsync(key));

    [HttpPost("{key}")]
   // [RequiresPermission(PermissionCodes.ManageEmailTemplates, PermissionOp.Edit)]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateEmailTemplateDto dto)
    {
        var updatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
        await _service.UpdateAsync(key, dto, updatedBy);
        return NoContent();
    }

    [HttpPost("test")]
   // [RequiresPermission(PermissionCodes.ManageEmailTemplates, PermissionOp.Edit)]
    public async Task<IActionResult> SendTest([FromQuery] string toEmail, [FromQuery] string templateKey)
    {
        var tokens = new Dictionary<string, string>
        {
            ["RECIPIENT_NAME"] = "Test User",
            ["USER_EMAIL"]     = toEmail,
            ["PORTAL_URL"]     = "https://localhost:7061",
            ["TEMP_PASSWORD"]  = "Test@123",
            ["RESET_LINK"]     = "https://localhost:7061/Auth/ResetPassword?token=test-token",
            ["REQUEST_DATE"]   = DateTime.Today.ToString("dd MMM yyyy")
        };
        await _service.QueueAsync(toEmail, "Test User", templateKey, tokens);
        return Ok(new { message = $"Test email queued to {toEmail}" });
    }
}
