using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize(Roles = "Admin")]
public class EmailTemplatesController : Controller
{
    private readonly DigisureERPApiClient _api;

    public EmailTemplatesController(DigisureERPApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Email Templates";
        var templates = await _api.GetEmailTemplatesAsync() ?? [];
        var grouped = templates.GroupBy(t => t.Category).OrderBy(g => g.Key).ToList();
        return View(grouped);
    }

    public async Task<IActionResult> Edit(string key)
    {
        ViewData["Title"] = "Edit Template";
        var template = await _api.GetEmailTemplateAsync(key);
        if (template == null) return NotFound();
        return View(template);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string key, [FromBody] UpdateEmailTemplateDto dto)
    {
        try
        {
            await _api.UpdateEmailTemplateAsync(key, dto);
            return Ok();
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendTest(string key, string toEmail)
    {
        try
        {
            await _api.SendTestEmailAsync(toEmail, key);
            return Ok(new { message = $"Test email queued to {toEmail}" });
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
