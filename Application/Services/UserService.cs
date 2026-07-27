using FluentValidation;
using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Persistence;
using Application.Interfaces.Services;
using Application.Mappings;
using Domain.Entities;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IUserRepository _userRepo;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<UpdateUserDto> _updateValidator;
    private readonly IValidator<GetUserListDto> _listValidator;

    public UserService(
        IUnitOfWork uow,
        IUserRepository userRepo,
        IValidator<CreateUserDto> createValidator,
        IValidator<UpdateUserDto> updateValidator,
        IValidator<GetUserListDto> listValidator)
    {
        _uow = uow;
        _userRepo = userRepo;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _listValidator = listValidator;
    }

    public async Task<UserDto?> GetByIdAsync(GetUserByIdDto dto)
    {
        var user = await _userRepo.GetByIdAsync(dto.Id);
        return user?.ToDto();
    }

    public async Task<UserListResultDto> GetListAsync(GetUserListDto dto)
    {
        var validation = await _listValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var (items, totalCount) = await _userRepo.GetListAsync(
            dto.Keyword, dto.IsActive, dto.PageIndex, dto.PageSize);

        return new UserListResultDto(
            items.Select(m => m.ToDto()).ToList(),
            totalCount,
            dto.PageIndex,
            dto.PageSize
        );
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var existing = await _userRepo.GetByEmailAsync(dto.Email);
        if (existing is not null)
            throw new InvalidOperationException("Email 已被使用");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _userRepo.AddAsync(user);
        user.Id = id;

        return user.ToDto();
    }

    public async Task<UserDto> UpdateAsync(UpdateUserDto dto)
    {
        var validation = await _updateValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var user = await _userRepo.GetByIdAsync(dto.Id) ?? throw new KeyNotFoundException("找不到使用者");

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Phone = dto.Phone;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepo.UpdateAsync(user);

        return user.ToDto();
    }

    public async Task DeleteAsync(DeleteUserDto dto)
    {
        var user = await _userRepo.GetByIdAsync(dto.Id)
                   ?? throw new KeyNotFoundException("找不到使用者");

        await _userRepo.DeleteAsync(user.Id);
    }

}