
using DigisureERP.Application.Interfaces.Finance.Master;
using DigisureERP.Application.Interfaces.Material.Master;

namespace DigisureERP.Application.Interfaces;

public partial interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IRoleRepository Roles { get; }
    IPermissionRepository Permissions { get; }
    IGreetingRepository Greetings { get; }
    IAuditLogRepository AuditLogs { get; }

    void SetUserContext(int userId, string userName);
    bool IsTransactionActive { get; }
    void BeginTransaction();
    void Commit();
    void Rollback();
}
