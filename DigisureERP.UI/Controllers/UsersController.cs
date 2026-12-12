using DigisureERP.Application.DTOs;
using DigisureERP.UI.Models;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly DigisureERPApiClient _api;
    private readonly EncryptionService _encryptionService;
    public UsersController(DigisureERPApiClient api, EncryptionService encryptionService) {
        _api = api;
        _encryptionService = encryptionService;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "User Management";
        return View();
    }
    public IActionResult PasswordResetRequestIndex()
    {
        ViewData["Title"] = "Password Reset Request";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetPasswordResetRequests()
    {
        try
        {
            var result = await _api.GetPasswordResetRequestAsync();

            return Json(result ?? new List<PasswordResetRequestDto>());
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetUsersAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }
    [HttpGet]
    public async Task<IActionResult> GetDataPeriod()
    {
        var data = await _api.GetDataPeriodAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }

    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _api.GetRolesAsync() ?? [];
        return Json(roles);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        try { return Ok(await _api.CreateUserAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        try { await _api.UpdateUserAsync(id, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    [HttpGet]
    public async Task<IActionResult> GeneratePasswordResetLink(int requestId)
    {
        if (requestId <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid password reset request."
            });
        }

        // Encrypt the RequestId
        var encryptedRequestId = _encryptionService.Encrypt(
            requestId.ToString());

        // Generate absolute URL
        var resetLink = Url.Action(
            "ConsumeResetPasswordLink",
            "Auth",
            new { token = encryptedRequestId },
            Request.Scheme);

        var dto = new SendPasswordResetLinkRequestDto
        {
            ResetLink = resetLink,
            RequestId = requestId
        };

        var response = await _api.SendResetPasswordLinkRequestAsync(dto);

        return Json(new
        {
            success = response.Success,
            message = response.Message,
            code = response.Code
        });
    }
    [HttpGet]
    public async Task<IActionResult> GetFinancialYears()
    {
        try
        {
            var data = await _api.GetFinancialYearListAsync() ?? [];

            return Json(new
            {
                result = data,
                count = data.Count
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeFinancialYear([FromBody] ChangeFinancialYearRequest request)
    {
        try
        {
            if (request == null || request.FinancialYearID <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Please select a valid financial year."
                });
            }

            // Fetch the available financial years from the API.
            var financialYears = await _api.GetFinancialYearListAsync();

            var selectedYear = financialYears?.FirstOrDefault(
                x => x.FinancialYearID == request.FinancialYearID);

            if (selectedYear == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid financial year or access denied."
                });
            }

            // Update session only after validating the selected year.
            HttpContext.Session.SetInt32(
                "FinancialYearID",
                selectedYear.FinancialYearID);

            HttpContext.Session.SetString(
                "FinancialYearName",
                selectedYear.FinancialYearName);

            return Ok(new
            {
                success = true,
                message = "Financial year changed successfully.",
                financialYearID = selectedYear.FinancialYearID,
                financialYearName = selectedYear.FinancialYearName
            });
        }
        catch (Exception ex)
        {
            // Log the exception through your configured logger in production.
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to change the financial year."
            });
        }
    }

   
}
