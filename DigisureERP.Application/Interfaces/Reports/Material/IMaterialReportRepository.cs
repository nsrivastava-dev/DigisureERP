using DigisureERP.Application.DTOs.Reports.Material;
using DigisureERP.Domain.Entities.Sales.Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Reports.Material
{
    public interface IMaterialReportRepository
    {
        #region Material Purchase Order Report
        Task<IEnumerable<PurchaseOrderDetailsReportResponseDto>> PurchaseOrderDetailsReportAsync(PurchaseOrderDetailsReportRequestDto request);

        #endregion


        #region Material Purchase Order LOI
        Task<IEnumerable<PurchaseOrderLOIReportResponseDto>> PurchaseOrderLOIReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Material Contractor Chargeable
        Task<IEnumerable<ContractorChargeableReportResponseDto>> ContractorChargeableReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Material Indent
        Task<IEnumerable<IndentReportResponseDto>> IndentReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Material NRGP_RGP
        Task<IEnumerable<NRGP_RGPReportResponseDto>> NRGP_RGPReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Material PendingPO
        Task<IEnumerable<PendingPOReportResponseDto>> PendingPOReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Material PendingPR
        Task<IEnumerable<PendingPRReportResponseDto>> PendingPRReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion

        #region Material Receipt Register
        Task<IEnumerable<ReceiptRegisterReportResponseDto>> ReceiptRegisterReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion

        #region Material Stock Inventory
        Task<IEnumerable<StockInventoryReportResponseDto>> StockInventoryReportAsync();
        #endregion


        #region Material Stock Ledger Summary
        Task<IEnumerable<StockLedgerSummaryReportResponseDto>> StockLedgerSummaryReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion




        #region Material Purchase Order Register
        Task<IEnumerable<PurchaseOrderRegisterReportResponseDto>> PurchaseOrderRegisterReportAsync(PurchaseOrderDetailsReportRequestDto request);
        #endregion


        #region Quotation Comparative Report
        Task<IEnumerable<QuotationComparativeReportRowDto>> QuotationComparativeReportAsync(QuotationComparativeReportRequestDto request);
        #endregion

        #region Stock Position Receipt Issue Report
        Task<IEnumerable<StockPositionReportRowDto>> StockPositionReportAsync(StockPositionReportRequestDto request);
        #endregion

    }
}
