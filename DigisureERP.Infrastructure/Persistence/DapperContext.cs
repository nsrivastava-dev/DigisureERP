using System.Data;
using Dapper;

namespace DigisureERP.Infrastructure.Persistence;

public sealed class DapperContext : IDisposable
{
    public IDbConnection Connection { get; }
    public IDbTransaction? Transaction { get; private set; }
    public bool IsTransactionActive => Transaction != null;

    public DapperContext(DbConnectionFactory factory)
    {
        Connection = factory.CreateConnection();
        Connection.Open();
    }

    public void SetUserContext(int userId, string userName)
    {
        Connection.Execute(
            @"EXEC sp_set_session_context N'UserId', @UserId;
              EXEC sp_set_session_context N'UserName', @UserName;",
            new { UserId = userId, UserName = userName });
    }

    public void BeginTransaction() => Transaction = Connection.BeginTransaction();

    public void Commit()
    {
        Transaction?.Commit();
        Transaction?.Dispose();
        Transaction = null;
    }

    public void Rollback()
    {
        Transaction?.Rollback();
        Transaction?.Dispose();
        Transaction = null;
    }

    public void Dispose()
    {
        Transaction?.Dispose();
        Connection.Dispose();
    }
}
