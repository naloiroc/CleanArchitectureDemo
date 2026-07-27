namespace Application.DTOs.User;

public record UserDto(
    int Id,
    string Name,
    string Email,
    string Phone
);

public record UserListResultDto(
    List<UserDto> Items,
    int TotalCount,
    int PageIndex,
    int PageSize
);