using Application.DTOs.User;

namespace Application.Interfaces.Services;

/*
public interface IUserService
{
    Task<UserDto> GetByUidAsync(string uid, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(string uid, UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(string uid, CancellationToken cancellationToken = default);
}
*/

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(GetUserByIdDto dto);
    Task<UserListResultDto> GetListAsync(GetUserListDto dto);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> UpdateAsync(UpdateUserDto dto);
    Task DeleteAsync(DeleteUserDto dto);
}