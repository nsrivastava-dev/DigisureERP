
using FinanceReportInterface = DigisureERP.Application.Interfaces.Reports.Finance;
using MaterialReportInterface = DigisureERP.Application.Interfaces.Reports.Material;
using SalesReportInterface = DigisureERP.Application.Interfaces.Reports.Sales;
using HRMSReportInterface = DigisureERP.Application.Interfaces.Reports.HRMS;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork
{
    #region Finance 
    FinanceReportInterface.IFinanceReportRepository financeReport { get; }

    #endregion


    #region Sales
    SalesReportInterface.ISalesReportRepository salesReport { get; }

    #endregion


    #region HRMS 
    HRMSReportInterface.IHRMSReportRepository hrmsReport { get; }
    #endregion


    #region Material
    MaterialReportInterface.IMaterialReportRepository materialReport { get; }

    #endregion
}