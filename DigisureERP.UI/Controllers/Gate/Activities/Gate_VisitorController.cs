using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Gate.Activities
{
    [Authorize]
    [Module("Gate")]
    [Route("Gate/Activities/Visitor/[action]")]
    public class Gate_VisitorController : Controller
    {
        private readonly DigisureERPApiClient _api;


    public Gate_VisitorController(DigisureERPApiClient api)
        => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "Visitor";

            return View(
                "~/Views/Gate/Activities/Visitor/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetVisitorAsync();

            return Json(new
            {
                result = data,
                count = data.Count
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromBody] Gate_CreateVisitorDto dto)
        {
            try
            {
                var res = await _api.CreateVisitorAsync(dto);

                return Ok(res);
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
        public async Task<IActionResult> Update(
            decimal id,
            [FromBody] Gate_UpdateVisitorDto dto)
        {
            try
            {
                var res = await _api.UpdateVisitorAsync(id, dto);

                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(decimal id)
        {
            try
            {
                var res = await _api.DeleteVisitorAsync(id);

                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }
    }


}
