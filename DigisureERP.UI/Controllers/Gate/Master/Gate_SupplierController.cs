using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Gate.Master
{
    [Authorize]
    [Module("Gate")]
    [Route("Gate/Master/Supplier/[action]")]
    public class Gate_SupplierController : Controller
    {
        private readonly DigisureERPApiClient _api;
        public Gate_SupplierController(DigisureERPApiClient api) => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "User";
            return View("~/Views/Gate/Master/Supplier/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetSupplierAsync();
            return Json(new { result = data, count = data.Count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] Gate_CreateSupplierDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.CreateSupplierAsync(dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, [FromBody] Gate_UpdateSupplierDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.UpdateSupplierAsync(id, dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.DeleteSupplierAsync(id);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


    }
}