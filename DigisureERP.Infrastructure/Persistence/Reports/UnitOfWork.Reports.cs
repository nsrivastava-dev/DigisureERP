
using DigisureERP.Application.Interfaces.Reports.Finance;

using DigisureERP.Application.Interfaces.Reports.Material;

using DigisureERP.Application.Interfaces.Reports.HRMS;
using DigisureERP.Infrastructure.Repositories.Reports.Finance;
using DigisureERP.Infrastructure.Repositories.Reports.HRMS;

using SalesReportInterface = DigisureERP.Application.Interfaces.Reports.Sales;

using SalesReportRepositories = DigisureERP.Infrastructure.Repositories.Reports.Sales;


using materialReportInterfaces = DigisureERP.Application.Interfaces.Reports.Material;
using materialReportRepositories = DigisureERP.Infrastructure.Repositories.Reports.Material;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    #region Finance Reports

    public IFinanceReportRepository financeReport { get; private set; } = null!;

    #endregion

    #region HRMS Reports

    public IHRMSReportRepository hrmsReport { get; private set; } = null!;

    #endregion

    #region Material Reports
    public IMaterialReportRepository materialReport { get; private set; } = null!;

    #endregion

    #region Sales Reports
    public SalesReportInterface.ISalesReportRepository salesReport { get; private set; } = null!;

    #endregion


    partial void InitializeFinanceReportRepositories()
    {
        financeReport = new FinanceReportRepository(_ctx);
    }


    partial void InitializeSalesReportRepositories()
    {

        salesReport = new SalesReportRepositories.SalesReportRepository(_ctx);
    }



    partial void InitializeMaterialReportRepositories()
    {
        materialReport = new materialReportRepositories.MaterilReportRepository(_ctx);
    }


    partial void InitializeHRMSReportRepositories()
    {

        hrmsReport = new HRMSReportRepository(_ctx);

    }


 
    
    
}

