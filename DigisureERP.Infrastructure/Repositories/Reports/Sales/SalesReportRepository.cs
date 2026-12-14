using Dapper;
using DigisureERP.Application.DTOs.Reports.Sales;
using DigisureERP.Application.Interfaces.Reports.Sales;
using DigisureERP.Domain.Entities.Reports.Sales;
using DigisureERP.Infrastructure.Persistence;
using Syncfusion.EJ2.Diagrams;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.Reports.Sales
{
    public class SalesReportRepository : ISalesReportRepository
    {
        private readonly DapperContext _ctx;
        public SalesReportRepository(DapperContext ctx) => _ctx = ctx;

        #region Party Ledger Balance
        public async Task<IEnumerable<SalesPartyLedgerBalanceResponseDto>> PartyLedgerReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    PartyCode = request.PartyCode

                };

                return await _ctx.Connection.QueryAsync<SalesPartyLedgerBalanceResponseDto>(
                    "ReportDB_Sales_PartyLadgerBalance",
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


        #region SIR Register
        public async Task<IEnumerable<SIRRegisterReportResponseDto>> SIRRegisterReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductCode = request.ProductCode,
                    TaxInvoiceNumber = request.TaxInvoiceNumber,
                    PartyCode =request.PartyCode,
                    AgentCode = request.AgentCode,
                    DealNo=request.DealNumber,

                };

                return await _ctx.Connection.QueryAsync<SIRRegisterReportResponseDto>(
                    "ReportDB_Sales_SIR_Register",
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


        #region SIR Register 1
        public async Task<IEnumerable<SIRRegisterReportResponseDto1>> SIRRegisterReportAsync1(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductCode = request.ProductCode,
                    TaxInvoiceNumber = request.TaxInvoiceNumber,
                    PartyCode = request.PartyCode
                };

                return await _ctx.Connection.QueryAsync<SIRRegisterReportResponseDto1>(
                    "ReportDB_Sales_SIR_Register",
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


        #region Sales Advice
        public async Task<IEnumerable<SalesAdviceReportResponseDto>> SalesAdviceReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    DealNumber = request.DealNumber,              
                    AgentCode = request.AgentCode,

                };

                var res = await _ctx.Connection.QueryAsync<SalesAdviceReportResponseDto>(
                    "ReportDB_Sales_AdviceReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Sugar Sale Account Register
        public async Task<IEnumerable<SugarSaleAccountRegisterReportResponseDto>> SugarSaleAccountRegisterReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductType = request.ProductType
                };

                return await _ctx.Connection.QueryAsync<SugarSaleAccountRegisterReportResponseDto>(
                    "ReportDB_Sales_SugarSaleAccountRegister",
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

        #region Stock Status
        public async Task<IEnumerable<StockStatusReportResponseDto>> StockStatusReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductCode = request.ProductCode

                };

                return await _ctx.Connection.QueryAsync<StockStatusReportResponseDto>(
                    "ReportDB_Sales_StockStatus",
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

        #region Sugar Sale Register
        public async Task<IEnumerable<SugarSaleRegisterReportResponseDto>> SugarSaleRegisterReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductType = request.ProductType 
                };

                return await _ctx.Connection.QueryAsync<SugarSaleRegisterReportResponseDto>(
                    "ReportDB_Sales_SugarSaleRegister",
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


        #region Sales Closing Sugar Stock
        public async Task<IEnumerable<SalesClosingSugarStockResponseDto>> ClosingSugarStockReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    StockDate = request.StockDate
                };

                return await _ctx.Connection.QueryAsync<SalesClosingSugarStockResponseDto>(
                    "Report_Sales_ClosingSugarStock",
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

        #region Agent wise Despatch Free Sale Sugar
        public async Task<IEnumerable<AgentwiseDespatchFreeSaleSugarReportResponseDto>> AgentwiseDespatchFreeSaleSugarAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    InvoiceFromDate = request.DateFrom,
                    InvoiceToDate = request.DateTill
                };

                return await _ctx.Connection.QueryAsync<AgentwiseDespatchFreeSaleSugarReportResponseDto>(
                    "Report_Sales_AgentwiseDespatchFreeSaleSugar",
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


        #region Release Order Sales Summary
        public async Task<IEnumerable<ReleaseOrderSalesSummaryReportResponseDto>> ReleaseOrderSalesSummaryAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    InvoiceDate = request.InvoiceDate
                };

                return await _ctx.Connection.QueryAsync<ReleaseOrderSalesSummaryReportResponseDto>(
                    "Report_Sales_ReleaseOrderSalesSummary",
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


        #region Agent Sale Summary
        public async Task<IEnumerable<AgentSaleSummaryReportResponseDto>> AgentSaleSummaryAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    InvoiceDate = request.InvoiceDate
                };

                return await _ctx.Connection.QueryAsync<AgentSaleSummaryReportResponseDto>(
                    "Report_Sales_AgentSaleSummary",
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



        #region Product Type Sale Summary
        public async Task<IEnumerable<ProductTypeSaleSummaryReportResponseDto>> ProductTypeSaleSummaryAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    StockDate = request.StockDate
                };

                return await _ctx.Connection.QueryAsync<ProductTypeSaleSummaryReportResponseDto>(
                    "Report_Sales_ProductTypeSaleSummary",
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


        #region Sale Order Report
        public async Task<IEnumerable<SaleOrderReportResponseDto>> SaleOrderReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    SaleOrderNumber = request.SaleOrderNumber,
                    PartyCode = request.PartyCode,

                };

                var res = await _ctx.Connection.QueryAsync<SaleOrderReportResponseDto>(
                    "ReportDB_Sales_SaleOrderReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Daily Production Report
        public async Task<IEnumerable<DailyProductionReportResponseDto>> DailyProductionReportAsync(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductCode = request.ProductCode

                };

                var res = await _ctx.Connection.QueryAsync<DailyProductionReportResponseDto>(
                    "ReportDB_Sales_DailyProductionReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Daily Production Report
        public async Task<IEnumerable<DailyProductionReportResponseDto>> DailyProductionReportAsynct(SIRRegisterReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    ProductCode = request.ProductCode

                };

                var res = await _ctx.Connection.QueryAsync<DailyProductionReportResponseDto>(
                    "ReportDB_Sales_DailyProductionReport",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: _ctx.Transaction);
                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

    }
}
