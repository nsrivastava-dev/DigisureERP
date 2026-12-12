using Dapper;
using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.Application.Interfaces.Reports.Finance;
using DigisureERP.Domain.Entities.Material.Master;
using DigisureERP.Domain.Entities.Reports.Finance;
using DigisureERP.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Infrastructure.Repositories.Reports.Finance
{
    public class FinanceReportRepository : IFinanceReportRepository
    {
        private readonly DapperContext _ctx;
        public FinanceReportRepository(DapperContext ctx) => _ctx = ctx;

        #region Direct Purchase
        public async Task<IEnumerable<DirectPurchaseReportResponseDto>> DirectPurchaseReportAsync(DirectPurchaseReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    VoucherType = request.VoucherType
                };

                return await _ctx.Connection.QueryAsync<DirectPurchaseReportResponseDto>(
                    "ReportDB_Finance_Direct_Purchase",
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

        #region Sales Register
        public async Task<IEnumerable<SalesRegisterReportResponseDto>> SalesRegisterReportAsync(DirectPurchaseReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    VoucherType = request.VoucherType
                };

                return await _ctx.Connection.QueryAsync<SalesRegisterReportResponseDto>(
                    "ReportDB_Finance_Sale_Register",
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

        #region Purchase Register
        public async Task<IEnumerable<PurchaseRegisterReportResponseDto>> PurchaseRegisterReportAsync(DirectPurchaseReportRequestDto request)
        {
            try
            {
                var parameters = new
                {
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    VoucherType = request.VoucherType
                };

                return await _ctx.Connection.QueryAsync<PurchaseRegisterReportResponseDto>(
                    "ReportDB_Finance_Purchase_Register",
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

        //#region Freight Register
        //public async Task<IEnumerable<FreightRegisterReportResponseDto>> FreightRegisterReportAsync(DirectPurchaseReportRequestDto request)
        //    {
        //    try
        //    {
        //        var parameters = new
        //        {   
        //            DateFrom = request.DateFrom,
        //            DateTill = request.DateTill,
        //            VoucherType = request.VoucherType
        //        };

        //        return await _ctx.Connection.QueryAsync<FreightRegisterReportResponseDto>(
        //            "ReportDB_Finance_Freight_Register",
        //            parameters,
        //            commandType: CommandType.StoredProcedure,
        //            transaction: _ctx.Transaction);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
        //#endregion

        #region Freight Register1
        public async Task<IEnumerable<FreightRegisterReportResponseDto1>> FreightRegisterReportAsync1(DirectPurchaseReportRequestDto request)
            {
            try
            {
                var parameters = new
                {   
                    DateFrom = request.DateFrom,
                    DateTill = request.DateTill,
                    VoucherType = request.VoucherType
                };

                return await _ctx.Connection.QueryAsync<FreightRegisterReportResponseDto1>(
                    "ReportDB_Finance_Freight_Register_2",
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
    }
}
