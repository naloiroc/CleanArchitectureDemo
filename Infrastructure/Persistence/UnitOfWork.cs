using System.Data;
using Application.Persistence;

namespace Infrastructure.Persistence;

public sealed class UnitOfWork(IDbConnectionFactory factory) : IUnitOfWork
{
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;
    
    // 讓 Repository 拿到「共用的那條連線與交易」
    public IDbConnection Connection
    {
        get
        {
            _connection ??= factory.Create();
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            return _connection;
        }
    }

    public IDbTransaction? Transaction => _transaction;

    public void Begin()
        => _transaction = Connection.BeginTransaction();

    public void Commit()
    {
        try { _transaction?.Commit(); }
        catch { _transaction?.Rollback(); throw; }
        finally { DisposeTransaction(); }
    }

    public void Rollback()
    {
        _transaction?.Rollback();
        DisposeTransaction();
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _connection?.Dispose();
    }
}