using System.Data;

namespace Application.Persistence;

public interface IDbConnectionFactory
{
    IDbConnection Create();
}