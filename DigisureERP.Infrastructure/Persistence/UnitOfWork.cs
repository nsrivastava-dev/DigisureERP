using DigisureERP.Application.Interfaces;
using DigisureERP.Application.Interfaces.HRMS.Master;
using DigisureERP.Application.Interfaces.HRMS.Activities;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork : IUnitOfWork
{
    private readonly DapperContext _ctx;

    public UnitOfWork(DbConnectionFactory factory)
    {
        _ctx = new DapperContext(factory);

        InitializeGeneralRepositories();
        InitializeFinanceRepositories();
        InitializeHRMSReportRepositories()
;        InitializeFinanceReportRepositories();
        InitializeGateRepositories();
        InitializeHRMSRepositories();
        InitializeMaterialRepositories();
        InitializeSalesRepositories();
        InitializeMaterialReportRepositories();

        InitializeSalesReportRepositories();
    }

    partial void InitializeGeneralRepositories();
    partial void InitializeFinanceRepositories();
    partial void InitializeFinanceReportRepositories();
    partial void InitializeGateRepositories();
    partial void InitializeHRMSRepositories();
    partial void InitializeHRMSReportRepositories();
    partial void InitializeMaterialRepositories();
    partial void InitializeSalesRepositories();
    partial void InitializeMaterialReportRepositories();

    partial void InitializeSalesReportRepositories();


    public void SetUserContext(int userId, string userName) => _ctx.SetUserContext(userId, userName);

    public bool IsTransactionActive => _ctx.IsTransactionActive;

    public void BeginTransaction() => _ctx.BeginTransaction();

    public void Commit() => _ctx.Commit();

    public void Rollback() => _ctx.Rollback();

    public void Dispose() => _ctx.Dispose();
}