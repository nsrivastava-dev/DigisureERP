using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Material.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[Module("Material")]
[Route("material/master/ordertype/[action]")]
public class OrderTypeController : Controller
{
    private readonly MaterialApiClient _api;

    public OrderTypeController(MaterialApiClient api)
        => _api = api;

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Order Type";

        return View("~/Views/material/master/OrderType/Index.cshtml");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetOrderTypeAsync();

        return Json(new
        {
            result = data,
            count = data.Count
        });
    }
}