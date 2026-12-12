using DigisureERP.Application.DTOs.Reports.Sales;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Reports.Sales;
using Syncfusion.EJ2.Diagrams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Reports.Sales
{
    public interface ISalesReportRepository
    {
        #region SIR Register
        Task<IEnumerable<SIRRegisterReportResponseDto>> SIRRegisterReportAsync(SIRRegisterReportRequestDto request);
        #endregion


        #region SIR Register 1
        Task<IEnumerable<SIRRegisterReportResponseDto1>> SIRRegisterReportAsync1(SIRRegisterReportRequestDto request);
        #endregion

        #region Sugar Sale Account Register
        Task<IEnumerable<SugarSaleAccountRegisterReportResponseDto>> SugarSaleAccountRegisterReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Stock Status
        Task<IEnumerable<StockStatusReportResponseDto>> StockStatusReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Sugar Sale Register
        Task<IEnumerable<SugarSaleRegisterReportResponseDto>> SugarSaleRegisterReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Sales Advice
        Task<IEnumerable<SalesAdviceReportResponseDto>> SalesAdviceReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Party Ledger
        Task<IEnumerable<SalesPartyLedgerBalanceResponseDto>> PartyLedgerReportAsync(SIRRegisterReportRequestDto request);
        #endregion


        #region Closing Sugar Stock
        Task<IEnumerable<SalesClosingSugarStockResponseDto>> ClosingSugarStockReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Agent wise Despatch Free Sale Sugar
        Task<IEnumerable<AgentwiseDespatchFreeSaleSugarReportResponseDto>> AgentwiseDespatchFreeSaleSugarAsync(SIRRegisterReportRequestDto request);
        #endregion


        #region Release Order Sales Summary
        Task<IEnumerable<ReleaseOrderSalesSummaryReportResponseDto>> ReleaseOrderSalesSummaryAsync(SIRRegisterReportRequestDto request);
        #endregion


        #region Release Order Sales Summary
        Task<IEnumerable<AgentSaleSummaryReportResponseDto>> AgentSaleSummaryAsync(SIRRegisterReportRequestDto request);
        #endregion


        #region Product Type Sale Summary
        Task<IEnumerable<ProductTypeSaleSummaryReportResponseDto>> ProductTypeSaleSummaryAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Sale Order Report
        Task<IEnumerable<SaleOrderReportResponseDto>> SaleOrderReportAsync(SIRRegisterReportRequestDto request);
        #endregion

        #region Daily Production Report
        Task<IEnumerable<DailyProductionReportResponseDto>> DailyProductionReportAsync(SIRRegisterReportRequestDto request);
        #endregion


    }
}
