using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Reports.Sales;
using DigisureERP.Application.Services.Reports.Sales;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Reports.Sales
{
    [Route("api/Sales/Reports")]
    [ApiController]
    //[HasPermission(PermissionCodes.ManageReports)]
    [Authorize]
    public class SalesReportController : ControllerBase
    {
        private readonly SalesReportService _service;
        public SalesReportController(SalesReportService service) => _service = service;

        #region SIR Register
        [HttpPost("SalesSIRRegister")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SIR_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> SalesSIRRegister(SIRRegisterReportRequestDto request) => Ok(await _service.SIRRegisterReportAsync(request));
        #endregion


        #region SIR Register 1
        [HttpPost("SalesSIRRegister1")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SIR_REGISTER1", PermissionOp.View)]
        public async Task<IActionResult> SalesSIRRegister1(SIRRegisterReportRequestDto request) => Ok(await _service.SIRRegisterReportAsync1(request));
        #endregion


        #region Sales Advice
        [HttpPost("SalesAdvice")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SALES_ADVICE", PermissionOp.View)]
        public async Task<IActionResult> SalesAdvice(SIRRegisterReportRequestDto request) => Ok(await _service.SalesAdviceReportAsync(request));
        #endregion

        #region Party Ledger
        [HttpPost("PartyLedger")]
        //[RequiresPermission("MANAGE_SALES_REPORT_PARTY_LEDGER", PermissionOp.View)]
        public async Task<IActionResult> PartyLedger(SIRRegisterReportRequestDto request) => Ok(await _service.PartyLedgerReportAsync(request));
        #endregion

        #region Sugar Sale Account Register
        [HttpPost("SalesSugarSaleAccountRegister")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SUGAR_SALE_ACCOUNT_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> SalesSugarSaleAccountRegister(SIRRegisterReportRequestDto request) => Ok(await _service.SugarSaleAccountRegisterReportAsync(request));
        #endregion

        #region Stock Status
        [HttpPost("SalesStockStatus")]
        //[RequiresPermission("MANAGE_SALES_REPORT_STOCK_STATUS", PermissionOp.View)]
        public async Task<IActionResult> SalesStockStatus(SIRRegisterReportRequestDto request) => Ok(await _service.StockStatusReportAsync(request));
        #endregion


        #region Sugar Sale Register
        [HttpPost("SalesSugarSaleRegister")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SUGAR_SALE_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> SalesSugarSaleRegister(SIRRegisterReportRequestDto request) => Ok(await _service.SugarSaleRegisterReportAsync(request));
        #endregion


        #region Sales Closing Sugar Stock
        [HttpPost("SalesClosingSugarStock")]
        //[RequiresPermission("MANAGE_SALES_REPORT_CLOSING_SUGAR_STOCK", PermissionOp.View)]
        public async Task<IActionResult> SalesClosingSugarStock(SIRRegisterReportRequestDto request) => Ok(await _service.ClosingSugarStockReportAsync(request));
        #endregion



        #region Agentwise Despatch Free Sale Sugar
        [HttpPost("AgentwiseDespatchFreeSaleSugar")]
        //[RequiresPermission("MANAGE_SALES_REPORT_AGENT_WISE_DESPATCH_FREE_SALE_SUGAR", PermissionOp.View)]
        public async Task<IActionResult> AgentwiseDespatchFreeSaleSugar(SIRRegisterReportRequestDto request) => Ok(await _service.AgentwiseDespatchFreeSaleSugarAsync(request));
        #endregion



        #region Release Order Sales Summary
        [HttpPost("ReleaseOrderSalesSummary")]
        //[RequiresPermission("MANAGE_SALES_REPORT_RELEASE_ORDER_SALES_SUMMARY", PermissionOp.View)]
        public async Task<IActionResult> ReleaseOrderSalesSummary(SIRRegisterReportRequestDto request) => Ok(await _service.ReleaseOrderSalesSummaryAsync(request));
        #endregion


        #region Agent Sale Summary
        [HttpPost("AgentSaleSummary")]
        //[RequiresPermission("MANAGE_SALES_REPORT_AGENT_SALE_SUMMARY", PermissionOp.View)]
        public async Task<IActionResult> AgentSaleSummary(SIRRegisterReportRequestDto request) => Ok(await _service.AgentSaleSummaryAsync(request));
        #endregion

        #region Product Type Sale Summary
        [HttpPost("ProductTypeSaleSummary")]
        //[RequiresPermission("MANAGE_SALES_REPORT_PRODUCT_TYPE_SALE_SUMMARY", PermissionOp.View)]
        public async Task<IActionResult> ProductTypeSaleSummary(SIRRegisterReportRequestDto request) => Ok(await _service.ProductTypeSaleSummaryAsync(request));
        #endregion


        #region Sale Order Report

        [HttpPost("SaleOrder")]
        //[RequiresPermission("MANAGE_SALES_REPORT_SALE_ORDER", PermissionOp.View)]
        public async Task<IActionResult> SaleOrder(SIRRegisterReportRequestDto request) => Ok(await _service.SaleOrderReportAsync(request));

        #endregion

        #region Daily Production Report

        [HttpPost("DailyProductionReport")]
        //[RequiresPermission("MANAGE_SALES_REPORT_DAILY_PRODCTION", PermissionOp.View)]
        public async Task<IActionResult> DailyProductionReport(SIRRegisterReportRequestDto request ,int id) => Ok(await _service.DailyProductionReportAsync(request,id ));

        #endregion
    }
}
