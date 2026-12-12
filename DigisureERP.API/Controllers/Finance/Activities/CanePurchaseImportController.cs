using System.Security.Claims;
using DigisureERP.API.Services;
using DigisureERP.Application.DTOs.Finance.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 31 Oct 2026
//== Cane Purchase Import – fetch preview & post JV
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/CanePurchaseImport")]
[Authorize]
public class CanePurchaseImportController : ControllerBase
{
    private readonly CanePurchaseImportService _svc;
    public CanePurchaseImportController(CanePurchaseImportService svc) => _svc = svc;

    /// <summary>Fetch daily purchase data from Cane API (preview only, no changes).</summary>
    [HttpPost("Fetch")]
    public async Task<IActionResult> Fetch([FromBody] CanePurchaseFetchRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PurDate) || dto.Season <= 0)
            return BadRequest(new { success = false, message = "PurDate and Season are required." });

        var result = await _svc.FetchAsync(dto);
        return Ok(result);
    }

    /// <summary>Post JV to ERP then lock data in Cane system.</summary>
    [HttpPost("Post")]
    public async Task<IActionResult> Post([FromBody] CanePurchasePostRequestDto dto)
    {
        if (dto.Lines.Count == 0)
            return BadRequest(new { success = false, message = "No line items." });

        var userCode = User.FindFirstValue(ClaimTypes.Name) ?? "SA";
        if (userCode.Length > 3) userCode = userCode[..3];

        var result = await _svc.PostAsync(dto, userCode.ToUpper());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
