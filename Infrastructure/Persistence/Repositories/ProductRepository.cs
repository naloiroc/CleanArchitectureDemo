using System.Data;
using Application.Interfaces.Repositories;
using Application.Persistence;
using Dapper;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(IUnitOfWork unitOfWork) : IProductRepository
{
    private IDbConnection Connection => unitOfWork.Connection;
    private IDbTransaction? Transaction => unitOfWork.Transaction;

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Name, Price, Stock, CreatedAt
            FROM Products
            WHERE Id = @Id
            """;

        var command = new CommandDefinition(sql, new { Id = id }, Transaction, cancellationToken: cancellationToken);
        return await Connection.QueryFirstOrDefaultAsync<Product>(command);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Name, Price, Stock, CreatedAt
            FROM Products
            ORDER BY Id
            """;

        var command = new CommandDefinition(sql, transaction: Transaction, cancellationToken: cancellationToken);
        var products = await Connection.QueryAsync<Product>(command);
        return products.AsList();
    }

    public async Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO Products (Name, Price, Stock, CreatedAt)
            VALUES (@Name, @Price, @Stock, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;

        var command = new CommandDefinition(sql, product, Transaction, cancellationToken: cancellationToken);
        return await Connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE Products
            SET Name = @Name, Price = @Price, Stock = @Stock
            WHERE Id = @Id
            """;

        var command = new CommandDefinition(sql, product, Transaction, cancellationToken: cancellationToken);
        var rows = await Connection.ExecuteAsync(command);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM Products WHERE Id = @Id";

        var command = new CommandDefinition(sql, new { Id = id }, Transaction, cancellationToken: cancellationToken);
        var rows = await Connection.ExecuteAsync(command);
        return rows > 0;
    }
}
