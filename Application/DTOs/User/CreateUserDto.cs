namespace Application.DTOs.User;

/// <summary>新增使用者請求</summary>
/// <param name="Name">姓名，必填，最長 50 字</param>
/// <param name="Email">Email，必填，需符合 Email 格式</param>
/// <param name="Phone">手機號碼，必填，格式需為 09 開頭共 10 碼</param>
public record CreateUserDto(
    string Name,
    string Email,
    string Phone
);