using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Reports.Material;
using DigisureERP.Application.Services.Reports.Material;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Reports.Material
{
    [Route("api/Material/Reports")]
    [ApiController]
    //[HasPermission(PermissionCodes.ManageReports)]
    [Authorize]
    public class MaterialReportController : ControllerBase
    {
        private readonly MaterialReportService _service;
        public MaterialReportController(MaterialReportService service) => _service = service;


        #region Material Purchase Order Details
        [HttpPost("MaterialPurchaseOrderDetails")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_PURCHASE_ORDER_DETAILS", PermissionOp.View)]
        public async Task<IActionResult> MaterialPurchaseOrderDetails(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.PurchaseOrderDetailsReportAsync(request));

        #endregion


        #region Material Purchase Order LOI
        [HttpPost("MaterialPurchaseOrderLOI")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_PURCHASE_ORDER_LOI", PermissionOp.View)]
        public async Task<IActionResult> MaterialPurchaseOrderLOI(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.PurchaseOrderLOIReportAsync(request));

        #endregion


        #region Material Contractor Chargeable
        [HttpPost("MaterialContractorChargeable")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_CONTRACTOR_CHARGEABLE", PermissionOp.View)]
        public async Task<IActionResult> MaterialContractorChargeable(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.ContractorChargeableReportAsync(request));

        #endregion


        #region Material Indent
        [HttpPost("MaterialIndent")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_INDENT", PermissionOp.View)]
        public async Task<IActionResult> MaterialIndent(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.IndentReportAsync(request));

        #endregion


        #region Material NRGP_RGP

        [HttpPost("MaterialNRGP_RGP")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_NRGP_RGP", PermissionOp.View)]
        public async Task<IActionResult> MaterialNRGP_RGP(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.NRGP_RGPReportAsync(request));

        #endregion


        #region Material Pending PO

        [HttpPost("MaterialPendingPO")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_PENDING_PO", PermissionOp.View)]
        public async Task<IActionResult> MaterialPendingPO(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.PendingPOReportAsync(request));

        #endregion


        #region Material Pending PR

        [HttpPost("MaterialPendingPR")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_PENDING_PR", PermissionOp.View)]
        public async Task<IActionResult> MaterialPendingPR(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.PendingPRReportAsync(request));

        #endregion


        #region Material Receipt Register

        [HttpPost("MaterialReceiptRegister")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_RECEIPT_REGSITER", PermissionOp.View)]
        public async Task<IActionResult> MaterialReceiptRegister(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.ReceiptRegisterReportAsync(request));

        #endregion


        #region Material Stock Inventory

        [HttpPost("MaterialStockInventory")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_STOCK_INVENTORY", PermissionOp.View)]
        public async Task<IActionResult> MaterialStockInventory()
            => Ok(await _service.StockInventoryReportAsync());

        #endregion


        #region Material Stock Ledger Summary

        [HttpPost("MaterialStockLedgerSummary")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_STOCK_LEDGER_SUMMARY", PermissionOp.View)]
        public async Task<IActionResult> MaterialStockLedgerSummary(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.StockLedgerSummaryReportAsync(request));

        #endregion




        #region Material  Purchase Order Register

        [HttpPost("MaterialPurchaseOrderRegister")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_PURCHASE_ORDER_REGISTER", PermissionOp.View)]
        public async Task<IActionResult> MaterialPurchaseOrderRegister(PurchaseOrderDetailsReportRequestDto request)
            => Ok(await _service.PurchaseOrderRegisterReportAsync(request));

        #endregion


        #region Quotation Comparative Report

        [HttpPost("QuotationComparativeReport")]
        //[RequiresPermission("MANAGE_MATERIAL_REPORT_QUOTATION_COMPARATIVE", PermissionOp.View)]
        public async Task<IActionResult> QuotationComparativeReport(QuotationComparativeReportRequestDto request)
            => Ok(await _service.QuotationComparativeReportAsync(request));

        #endregion


        //#region Stock Position Receipt Issue Report

        //[HttpPost("StockPositionReport")]
        ////[RequiresPermission("VIEW_MATERIAL_STOCK_POSITION_REPORT", PermissionOp.View)]
        //public async Task<IActionResult> StockPositionReport(StockPositionReportRequestDto request)
        //    => Ok(await _service.StockPositionReportAsync(request));

        //#endregion


    }
}
