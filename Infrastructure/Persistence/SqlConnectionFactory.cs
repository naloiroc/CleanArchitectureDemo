using System.Data;
using Microsoft.Data.SqlClient;
using Application.Persistence;

namespace Infrastructure.Persistence;

public sealed class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public IDbConnection Create() => new SqlConnection(connectionString);
}