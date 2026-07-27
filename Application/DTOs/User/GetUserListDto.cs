namespace Application.DTOs.User;

public record GetUserListDto(
    string? Keyword,
    bool? IsActive,
    int PageIndex = 1,
    int PageSize = 20
);