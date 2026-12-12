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
    [Route("Gate/Master/User/[action]")]
    public class Gate_UserController : Controller
    {
        private readonly DigisureERPApiClient _api;
        public Gate_UserController(DigisureERPApiClient api) => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "User";
            return View("~/Views/Gate/Master/User/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetUserAsync();
            return Json(new { result = data, count = data.Count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] Gate_CreateUserDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.CreateUserAsync(dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, [FromBody] Gate_UpdateUserDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.UpdateUserAsync(id, dto);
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
                res = await _api.DeleteUserAsync(id);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


    }
}