using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Application.Services.Gate.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static DigisureERP.Application.Services.Gate.Activities.Gate_TruckSlipService;

namespace DigisureERP.API.Controllers.Gate.Activities
{
    [ApiController]
    [Route("api/Gate/Activities/truckslip")]
    //[HasPermission("MANAGE_GATE_TRUCKSLIP")]
    [Authorize]
    public class Gate_TruckSlipController : ControllerBase
    {
        private readonly Gate_TruckSlipService _service;

        public Gate_TruckSlipController(Gate_TruckSlipService service)
        {
            _service = service;
        }

        #region GetAll

        [HttpGet]
        //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        #endregion

        #region GetById

        [HttpGet("{id}")]
        //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.View)]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);

            return item == null
                ? NotFound()
                : Ok(item);
        }

        #endregion

        #region Create

        [HttpPost]
        //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Add)]
        public async Task<IActionResult> Create(
            [FromBody] Gate_CreateTruckSlipDto dto)
        {
            CommonResponse res = await _service.CreateAsync(dto);

            return Ok(res);
        }

        #endregion

        #region Update

        [HttpPost("{id}")]
        //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Edit)]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Gate_UpdateTruckSlipDto dto)
        {
            CommonResponse res = await _service.UpdateAsync(id, dto);

            return Ok(res);
        }

        #endregion

        #region Delete

        [HttpDelete("{id}")]
        //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            CommonResponse res = await _service.DeleteAsync(id);

            return Ok(res);
        }

        #endregion


        [ApiController]
        [Route("api/Gate/Activities/truckslipdetail")]
        //[HasPermission("MANAGE_GATE_TRUCKSLIP")]
        [Authorize]
        public class Gate_TruckSlipDetailController : ControllerBase
        {
            private readonly Gate_TruckSlipDetailService _service;

            public Gate_TruckSlipDetailController(
                Gate_TruckSlipDetailService service)
            {
                _service = service;
            }

            #region GetAll

            [HttpGet]
            //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.View)]
            public async Task<IActionResult> GetAll()
            {
                return Ok(await _service.GetAllAsync());
            }

            #endregion

            #region GetById

            [HttpGet("{slipNo}/{serialNo}")]
            //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.View)]
            public async Task<IActionResult> GetById(
                int slipNo,
                int serialNo)
            {
                var item = await _service.GetByIdAsync(
                    slipNo,
                    serialNo);

                return item is null
                    ? NotFound()
                    : Ok(item);
            }

            #endregion

            #region Create

            [HttpPost]
            //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Add)]
            public async Task<IActionResult> Create(
                [FromBody] Gate_CreateTruckSlipDetailDto dto)
            {
                CommonResponse res =
                    await _service.CreateAsync(dto);

                return Ok(res);
            }

            #endregion

            #region Update

            [HttpPost("{slipNo}/{serialNo}")]
            //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Edit)]
            public async Task<IActionResult> Update(
                int slipNo,
                int serialNo,
                [FromBody] Gate_UpdateTruckSlipDetailDto dto)
            {
                CommonResponse res =
                    await _service.UpdateAsync(
                        slipNo,
                        serialNo,
                        dto);

                return Ok(res);
            }

            #endregion

            #region Delete

            [HttpDelete("{slipNo}/{serialNo}")]
            //[RequiresPermission("MANAGE_GATE_TRUCKSLIP", PermissionOp.Delete)]
            public async Task<IActionResult> Delete(
                int slipNo,
                int serialNo)
            {
                CommonResponse res =
                    await _service.DeleteAsync(
                        slipNo,
                        serialNo);

                return Ok(res);
            }

            #endregion
        }
    }
}