

using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.Application.Interfaces.Reports.Finance;
using DigisureERP.Domain.Entities.Reports.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Services.Reports.Finance
{
    public class FinanceReportService
    {
        private readonly IFinanceReportRepository _repo;
        public FinanceReportService(IFinanceReportRepository repo) => _repo = repo;

        #region Direct Purchase
        public async Task<IEnumerable<DirectPurchaseReportResponseDto>> DirectPurchaseReportAsync(
        DirectPurchaseReportRequestDto request)
        {
            try
            {
                return await _repo.DirectPurchaseReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Sales Register
        public async Task<IEnumerable<SalesRegisterReportResponseDto>> SalesRegisterReportAsync(
        DirectPurchaseReportRequestDto request)
        {
            try
            {
                return await _repo.SalesRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Purchase Register
        public async Task<IEnumerable<PurchaseRegisterReportResponseDto>> PurchaseRegisterReportAsync(
        DirectPurchaseReportRequestDto request)
        {
            try
            {
                return await _repo.PurchaseRegisterReportAsync(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        //#region Freight Register
        //public async Task<IEnumerable<FreightRegisterReportResponseDto>> FreightRegisterReportAsync(
        //DirectPurchaseReportRequestDto request)
        //{
        //    try
        //    {
        //        return await _repo.FreightRegisterReportAsync(request);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //#endregion

        #region Freight Register1
        public async Task<IEnumerable<FreightRegisterReportResponseDto1>> FreightRegisterReportAsync1(
        DirectPurchaseReportRequestDto request)
        {
            try
            {
                return await _repo.FreightRegisterReportAsync1(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
