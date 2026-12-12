using DigisureERP.Application.Interfaces;
using DigisureERP.Infrastructure.Repositories;

namespace DigisureERP.Infrastructure.Persistence;

public partial class UnitOfWork
{
    public IUserRepository Users { get; private set; } = null!;
    public IRoleRepository Roles { get; private set; } = null!;
    public IPermissionRepository Permissions { get; private set; } = null!;
    public IGreetingRepository Greetings { get; private set; } = null!;
    public IAuditLogRepository AuditLogs { get; private set; } = null!;

    partial void InitializeGeneralRepositories()
    {
        Users = new UserRepository(_ctx);
        Roles = new RoleRepository(_ctx);
        Permissions = new PermissionRepository(_ctx);
        Greetings = new GreetingRepository(_ctx);
        AuditLogs = new AuditLogRepository(_ctx);
    }
}