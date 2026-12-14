

using DigisureERP.Application.DTOs.Reports.Sales;
using DigisureERP.Application.Interfaces.Reports.Sales;
using DigisureERP.Domain.Entities.Reports.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.Reports.Sales
{
    public class SalesReportService
    {
        private readonly ISalesReportRepository _repo;
        public SalesReportService(ISalesReportRepository repo) => _repo = repo;

        #region SIR Register
        public async Task<IEnumerable<SIRRegisterReportResponseDto>> SIRRegisterReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SIRRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region SIR Register 1
        public async Task<IEnumerable<SIRRegisterReportResponseDto1>> SIRRegisterReportAsync1(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SIRRegisterReportAsync1(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Sugar Sale Account Register
        public async Task<IEnumerable<SugarSaleAccountRegisterReportResponseDto>> SugarSaleAccountRegisterReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SugarSaleAccountRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Stock Status
        public async Task<IEnumerable<StockStatusReportResponseDto>> StockStatusReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.StockStatusReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Sugar Sale Register
        public async Task<IEnumerable<SugarSaleRegisterReportResponseDto>> SugarSaleRegisterReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SugarSaleRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Sales Advice
        public async Task<IEnumerable<SalesAdviceReportResponseDto>> SalesAdviceReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SalesAdviceReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Party Ledger
        public async Task<IEnumerable<SalesPartyLedgerBalanceResponseDto>> PartyLedgerReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.PartyLedgerReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Sales Closing Sugar Stock
        public async Task<IEnumerable<SalesClosingSugarStockResponseDto>> ClosingSugarStockReportAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.ClosingSugarStockReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

       #region Agent wise Despatch Free Sale Sugar
        public async Task<IEnumerable<AgentwiseDespatchFreeSaleSugarReportResponseDto>> AgentwiseDespatchFreeSaleSugarAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.AgentwiseDespatchFreeSaleSugarAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion



        #region Release Order Sales Summary
        public async Task<IEnumerable<ReleaseOrderSalesSummaryReportResponseDto>> ReleaseOrderSalesSummaryAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.ReleaseOrderSalesSummaryAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Agent Sale Summary
        public async Task<IEnumerable<AgentSaleSummaryReportResponseDto>> AgentSaleSummaryAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.AgentSaleSummaryAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Product Type Sale Summary
        public async Task<IEnumerable<ProductTypeSaleSummaryReportResponseDto>> ProductTypeSaleSummaryAsync(
        SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.ProductTypeSaleSummaryAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Sale Order Report
       public async Task<IEnumerable<SaleOrderReportResponseDto>> SaleOrderReportAsync(
       SIRRegisterReportRequestDto request)
        {
            try
            {
                return await _repo.SaleOrderReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Daily Production Report
        public async Task<IEnumerable<DailyProductionReportResponseDto>> DailyProductionReportAsync(
       SIRRegisterReportRequestDto request,int id )
        {
            try
            {
                return await _repo.DailyProductionReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


    }
}
