using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.Reports.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.Application.Interfaces.Reports.Finance
{
    public interface IFinanceReportRepository
    {
        #region Direct Purchase
        Task<IEnumerable<DirectPurchaseReportResponseDto>> DirectPurchaseReportAsync(DirectPurchaseReportRequestDto request);

        #endregion

        #region Sales Register
        Task<IEnumerable<SalesRegisterReportResponseDto>> SalesRegisterReportAsync(DirectPurchaseReportRequestDto request);
        #endregion

        #region Purchase Register
        Task<IEnumerable<PurchaseRegisterReportResponseDto>> PurchaseRegisterReportAsync(DirectPurchaseReportRequestDto request);
        #endregion

        //#region Freight Register
        //Task<IEnumerable<FreightRegisterReportResponseDto>> FreightRegisterReportAsync(DirectPurchaseReportRequestDto request);
        //#endregion

        #region Freight Register1
        Task<IEnumerable<FreightRegisterReportResponseDto1>> FreightRegisterReportAsync1(DirectPurchaseReportRequestDto request);
        #endregion
    }
}
