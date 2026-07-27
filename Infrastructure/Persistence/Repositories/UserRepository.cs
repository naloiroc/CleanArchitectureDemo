using System.Data;
using Application.Interfaces.Repositories;
using Application.Persistence;
using Dapper;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IUnitOfWork _uow;

    public UserRepository(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        return await _uow.Connection.QuerySingleOrDefaultAsync<User>(
            sql, new { Id = id }, _uow.Transaction);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        return await _uow.Connection.QuerySingleOrDefaultAsync<User>(
            sql, new { Email = email }, _uow.Transaction);
    }

    public async Task<(List<User> Items, int TotalCount)> GetListAsync(
        string? keyword, bool? isActive, int pageIndex, int pageSize)
    {
        const string sql = @"
            SELECT * FROM Users
            WHERE (@Keyword IS NULL OR Name LIKE '%' + @Keyword + '%' OR Email LIKE '%' + @Keyword + '%')
              AND (@IsActive IS NULL OR IsActive = @IsActive)
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(1) FROM Users
            WHERE (@Keyword IS NULL OR Name LIKE '%' + @Keyword + '%' OR Email LIKE '%' + @Keyword + '%')
              AND (@IsActive IS NULL OR IsActive = @IsActive);";

        var parameters = new
        {
            Keyword = keyword,
            IsActive = isActive,
            Offset = (pageIndex - 1) * pageSize,
            PageSize = pageSize
        };

        using var multi = await _uow.Connection.QueryMultipleAsync(sql, parameters, _uow.Transaction);
        var items = (await multi.ReadAsync<User>()).ToList();
        var totalCount = await multi.ReadSingleAsync<int>();

        return (items, totalCount);
    }

    public async Task<int> AddAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (Name, Email, Phone, IsActive, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Email, @Phone, @IsActive, @CreatedAt)";
        return await _uow.Connection.ExecuteScalarAsync<int>(sql, user, _uow.Transaction);
    }

    public async Task<bool> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE Users
            SET Name = @Name, Email = @Email, Phone = @Phone, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";
        var affected = await _uow.Connection.ExecuteAsync(sql, user, _uow.Transaction);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "UPDATE Users SET IsActive = 0 WHERE Id = @Id";
        var affected = await _uow.Connection.ExecuteAsync(sql, new { Id = id }, _uow.Transaction);
        return affected > 0;
    }
}