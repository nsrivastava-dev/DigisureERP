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
    [Route("Gate/Master/Employee/[action]")]
    public class Gate_EmployeeController : Controller
    {
        private readonly DigisureERPApiClient _api;
        public Gate_EmployeeController(DigisureERPApiClient api) => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "Employee";
            return View("~/Views/Gate/Master/Employee/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetEmployeeAsync();
            return Json(new { result = data, count = data.Count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] Gate_CreateEmployeeDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.CreateEmployeeAsync(dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, [FromBody] Gate_UpdateEmployeeDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.UpdateEmployeeAsync(id, dto);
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
                res = await _api.DeleteEmployeeAsync(id);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


    }
}