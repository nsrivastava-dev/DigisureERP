using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.Application.Services.Reports.Finance;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Reports.Finance
{
    [Route("api/Finance/Reports")]
    [ApiController]
    //[HasPermission(PermissionCodes.ManageReports)]
    [Authorize]
    public class FinanceReportController : ControllerBase
    {
        private readonly FinanceReportService _service;
        public FinanceReportController(FinanceReportService service) => _service = service;

        #region Direct Purchase
        [HttpPost("FinanceDirectPurchase")]
        //[RequiresPermission("MANAGE_FINANCE_REPORT_DIRECT_PURCHASE", PermissionOp.View)]
        public async Task<IActionResult> FinanceDirectPurchase(DirectPurchaseReportRequestDto request) 
            => Ok(await _service.DirectPurchaseReportAsync(request));

        #endregion

        #region Sales Register
        [HttpPost("FinanceSalesRegister")]
        //[RequiresPermission("MANAGE_FINANCE_REPORT_SALES_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> FinanceSaleRegister(DirectPurchaseReportRequestDto request) => Ok(await _service.SalesRegisterReportAsync(request));
        #endregion

        #region Purchase Register
        [HttpPost("FinancePurchaseRegister")]
        //[RequiresPermission("MANAGE_FINANCE_REPORT_PURCHASE_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> FinancePurchaseRegister(DirectPurchaseReportRequestDto request) => Ok(await _service.PurchaseRegisterReportAsync(request));
        #endregion

        //#region Freight Register
        //[HttpPost("FinanceFreightRegister")]
        ////[RequiresPermission("MANAGE_FINANCE_REPORT_FREIGHT_REGISTER", PermissionOp.View)]
        //public async Task<IActionResult> FinanceFreightRegister(DirectPurchaseReportRequestDto request) => Ok(await _service.FreightRegisterReportAsync(request));
        //#endregion


        #region Freight Register
        [HttpPost("FinanceFreightRegister1")]
        //[RequiresPermission("MANAGE_FINANCE_REPORT_FREIGHT_REGISTER1", PermissionOp.View)]
        public async Task<IActionResult> FinanceFreightRegister1(DirectPurchaseReportRequestDto request) => Ok(await _service.FreightRegisterReportAsync1(request));
        #endregion


    }
}
