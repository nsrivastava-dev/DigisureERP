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
    [Route("Gate/Master/TransactionType/[action]")]
    public class Gate_TransactionTypeController : Controller
    {
        private readonly DigisureERPApiClient _api;
        public Gate_TransactionTypeController(DigisureERPApiClient api) => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "Transaction Type";
            return View("~/Views/Gate/Master/TransactionType/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetTransactionTypeAsync();
            return Json(new { result = data, count = data.Count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] Gate_CreateTransactionTypeDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.CreateTransactionTypeAsync(dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string id, [FromBody] Gate_UpdateTransactionTypeDto dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.UpdateTransactionTypeAsync(id, dto);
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
                res = await _api.DeleteTransactionTypeAsync(id);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }


    }
}