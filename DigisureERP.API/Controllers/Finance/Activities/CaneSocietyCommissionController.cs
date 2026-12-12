using System.Security.Claims;
using DigisureERP.API.Services;
using DigisureERP.Application.DTOs.Finance.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/CaneSocietyCommission")]
[Authorize]
public class CaneSocietyCommissionController : ControllerBase
{
    private readonly CaneSocietyCommissionService _svc;
    public CaneSocietyCommissionController(CaneSocietyCommissionService svc) => _svc = svc;

    [HttpPost("Fetch")]
    public async Task<IActionResult> Fetch([FromBody] CaneSocietyCommissionFetchRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FromDate) || string.IsNullOrWhiteSpace(dto.ToDate) || dto.Season <= 0)
            return BadRequest(new { success = false, message = "FromDate, ToDate and Season are required." });
        return Ok(await _svc.FetchAsync(dto));
    }

    [HttpPost("Post")]
    public async Task<IActionResult> Post([FromBody] CaneSocietyCommissionPostRequestDto dto)
    {
        if (dto.Lines.Count == 0)
            return BadRequest(new { success = false, message = "No line items." });

        var userCode = User.FindFirstValue(ClaimTypes.Name) ?? "SA";
        if (userCode.Length > 3) userCode = userCode[..3];

        var result = await _svc.PostAsync(dto, userCode.ToUpper());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}