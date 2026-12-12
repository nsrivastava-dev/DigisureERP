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
    [Route("Gate/Activities/TruckSlip/[action]")]
    public class Gate_TruckSlipController : Controller
    {
        private readonly DigisureERPApiClient _api;

        public Gate_TruckSlipController(DigisureERPApiClient api)
            => _api = api;

        public IActionResult Index()
        {
            ViewData["Title"] = "Truck Slip";

            return View(
                "~/Views/Gate/Activities/TruckSlip/Index.cshtml");
        }

        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetTruckSlipAsync();

            return Json(new
            {
                result = data,
                count = data.Count
            });
        }

        #endregion

        #region Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromBody] Gate_CreateTruckSlipDto dto)
        {
            try
            {
                var res = await _api.CreateTruckSlipAsync(dto);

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

        #endregion

        #region Update

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Gate_UpdateTruckSlipDto dto)
        {
            try
            {
                var res = await _api.UpdateTruckSlipAsync(id, dto);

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

        #endregion

        #region Delete

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var res = await _api.DeleteTruckSlipAsync(id);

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

        #endregion
    }
}