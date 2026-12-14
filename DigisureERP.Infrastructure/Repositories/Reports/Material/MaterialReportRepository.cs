using Dapper;
using DigisureERP.Application.DTOs.Reports.Material;
using DigisureERP.Application.Interfaces.Reports.Material;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.Reports.Material
{
    public class MaterilReportRepository : IMaterialReportRepository
    {
        private readonly DapperContext _ctx;
        public MaterilReportRepository(DapperContext ctx) => _ctx = ctx;


        #region Material Purchase Order Details
        public async Task<IEnumerable<PurchaseOrderDetailsReportResponseDto>> PurchaseOrderDetailsReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill
                };

                return await _ctx.Connection.QueryAsync<PurchaseOrderDetailsReportResponseDto>(
                    "ReportDB_Material_PurchaseOrderDetails",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Material Purchase Order LOI
        public async Task<IEnumerable<PurchaseOrderLOIReportResponseDto>> PurchaseOrderLOIReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    OrderType = request.OrderType
                };

                return await _ctx.Connection.QueryAsync<PurchaseOrderLOIReportResponseDto>(
                    "ReportDB_Material_PurchaseOrder",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Material Contractor Chargeable Report
        public async Task<IEnumerable<ContractorChargeableReportResponseDto>> ContractorChargeableReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<ContractorChargeableReportResponseDto>(
                    "ReportDB_Material_ContractorChargeableReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Material Indent
        public async Task<IEnumerable<IndentReportResponseDto>> IndentReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<IndentReportResponseDto>(
                    "ReportDB_Material_IndentReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Material NRGP_RGP
        public async Task<IEnumerable<NRGP_RGPReportResponseDto>> NRGP_RGPReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<NRGP_RGPReportResponseDto>(
                    "ReportDB_Material_NRGP_RGPReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Material Pending PO
        public async Task<IEnumerable<PendingPOReportResponseDto>> PendingPOReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<PendingPOReportResponseDto>(
                    "ReportDB_Material_PendingPOReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Material Pending PR
        public async Task<IEnumerable<PendingPRReportResponseDto>> PendingPRReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<PendingPRReportResponseDto>(
                    "ReportDB_Material_PendingPRReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Material Receipt Register
        public async Task<IEnumerable<ReceiptRegisterReportResponseDto>> ReceiptRegisterReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<ReceiptRegisterReportResponseDto>(
                    "ReportDB_Material_ReceiptRegsiter",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Material  Stock Inventory
        public async Task<IEnumerable<StockInventoryReportResponseDto>> StockInventoryReportAsync()
        {
            try
            {
                return await _ctx.Connection.QueryAsync<StockInventoryReportResponseDto>(
                    "ReportDB_Material_StockInventoryReport",            
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Material Stock Ledger Summary
        public async Task<IEnumerable<StockLedgerSummaryReportResponseDto>> StockLedgerSummaryReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<StockLedgerSummaryReportResponseDto>(
                    "ReportDB_Material_StockLedgerSummary",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Material Purchase Order Register
        public async Task<IEnumerable<PurchaseOrderRegisterReportResponseDto>> PurchaseOrderRegisterReportAsync(PurchaseOrderDetailsReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                };

                return await _ctx.Connection.QueryAsync<PurchaseOrderRegisterReportResponseDto>(
                    "ReportDB_Material_PORegister",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Quotation Comparative Report
        public async Task<IEnumerable<QuotationComparativeReportRowDto>> QuotationComparativeReportAsync(QuotationComparativeReportRequestDto request)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("IndNo",      request.IndNo,      DbType.Int32);
                parameters.Add("DataPeriod", request.DataPeriod, DbType.Int16);
                parameters.Add("DateFrom",   !string.IsNullOrEmpty(request.DateFrom) ? Convert.ToDateTime(request.DateFrom) : (DateTime?)null, DbType.DateTime);
                parameters.Add("DateTill",   !string.IsNullOrEmpty(request.DateTill) ? Convert.ToDateTime(request.DateTill) : (DateTime?)null, DbType.DateTime);

                return await _ctx.Connection.QueryAsync<QuotationComparativeReportRowDto>(
                    "Material.QuotationComparativeReport_Get",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


        #region Stock Position Receipt Issue Report
        public async Task<IEnumerable<StockPositionReportRowDto>> StockPositionReportAsync(StockPositionReportRequestDto request)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("DateFrom", !string.IsNullOrEmpty(request.DateFrom) ? Convert.ToDateTime(request.DateFrom) : (DateTime?)null, DbType.DateTime);
                parameters.Add("DateTill", !string.IsNullOrEmpty(request.DateTill) ? Convert.ToDateTime(request.DateTill) : (DateTime?)null, DbType.DateTime);

                return await _ctx.Connection.QueryAsync<StockPositionReportRowDto>(
                    "Material.StockPositionReceiptIssueReport_Get",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Stock Position Receipt Issue Report
        public async Task<IEnumerable<StockPositionReportRowDto>> StockPositionReportAsync2(StockPositionReportRequestDto request)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("DateFrom", !string.IsNullOrEmpty(request.DateFrom) ? Convert.ToDateTime(request.DateFrom) : (DateTime?)null, DbType.DateTime);
                parameters.Add("DateTill", !string.IsNullOrEmpty(request.DateTill) ? Convert.ToDateTime(request.DateTill) : (DateTime?)null, DbType.DateTime);

                return await _ctx.Connection.QueryAsync<StockPositionReportRowDto>(
                    "Material.StockPositionReceiptIssueReport_Get",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300,
                    transaction: _ctx.Transaction);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion


    }
}
