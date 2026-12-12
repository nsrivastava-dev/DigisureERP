using DigisureERP.Application.DTOs.Reports.Material;
using DigisureERP.Application.Interfaces.Reports.Material;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.Reports.Material
{
    public class MaterialReportService
    {

        private readonly IMaterialReportRepository _repo;
        public MaterialReportService(IMaterialReportRepository repo) => _repo = repo;


        #region Material Purchase Order Details
        public async Task<IEnumerable<PurchaseOrderDetailsReportResponseDto>> PurchaseOrderDetailsReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.PurchaseOrderDetailsReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Material Purchase Order LOI
        public async Task<IEnumerable<PurchaseOrderLOIReportResponseDto>> PurchaseOrderLOIReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.PurchaseOrderLOIReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Material Contractor Chargeable
        public async Task<IEnumerable<ContractorChargeableReportResponseDto>> ContractorChargeableReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.ContractorChargeableReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Material Indent
        public async Task<IEnumerable<IndentReportResponseDto>>IndentReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.IndentReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Material NRGP_RGP
        public async Task<IEnumerable<NRGP_RGPReportResponseDto>> NRGP_RGPReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.NRGP_RGPReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Material PendingPO
        public async Task<IEnumerable<PendingPOReportResponseDto>> PendingPOReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.PendingPOReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Material Pending PR
        public async Task<IEnumerable<PendingPRReportResponseDto>> PendingPRReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.PendingPRReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Material Receipt Register
        public async Task<IEnumerable<ReceiptRegisterReportResponseDto>> ReceiptRegisterReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.ReceiptRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Material Stock Inventory
        public async Task<IEnumerable<StockInventoryReportResponseDto>> StockInventoryReportAsync()
        {
            try
            {
                return await _repo.StockInventoryReportAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Material Stock Ledger Summary
        public async Task<IEnumerable<StockLedgerSummaryReportResponseDto>> StockLedgerSummaryReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.StockLedgerSummaryReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion



        #region Material Purchase Order Register
        public async Task<IEnumerable<PurchaseOrderRegisterReportResponseDto>> PurchaseOrderRegisterReportAsync(
        PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                return await _repo.PurchaseOrderRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Quotation Comparative Report
        public async Task<IEnumerable<QuotationComparativeReportRowDto>> QuotationComparativeReportAsync(
        QuotationComparativeReportRequestDto request)
        {
            try
            {
                return await _repo.QuotationComparativeReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Stock Position Receipt Issue Report
        public async Task<IEnumerable<StockPositionReportRowDto>> StockPositionReportAsync(
        StockPositionReportRequestDto request)
        {
            try
            {
                return await _repo.StockPositionReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


    }
}
