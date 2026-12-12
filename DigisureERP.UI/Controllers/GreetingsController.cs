using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize]
public class GreetingsController : Controller
{
    private readonly DigisureERPApiClient _api;

    public GreetingsController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Greetings";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetGreetingsAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateGreetingDto dto)
    {
        try { return Ok(await _api.CreateGreetingAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
