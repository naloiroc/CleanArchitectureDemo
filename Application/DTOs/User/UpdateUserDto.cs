namespace Application.DTOs.User;

public record UpdateUserDto(
    int Id,
    string Name,
    string Email,
    string Phone
);