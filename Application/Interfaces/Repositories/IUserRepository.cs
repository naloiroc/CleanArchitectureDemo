using Domain.Entities;

namespace Application.Interfaces.Repositories;
/*
public interface IUserRepository
{
    Task<User?> GetByUidAsync(string uid, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> AddAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string uid, CancellationToken cancellationToken = default);
}
*/

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<(List<User> Items, int TotalCount)> GetListAsync(string? keyword, bool? isActive, int pageIndex, int pageSize);
    Task<User?> GetByEmailAsync(string email);
    Task<int> AddAsync(User user);
    Task<bool> UpdateAsync(User user);
    Task<bool> DeleteAsync(int id);
}
