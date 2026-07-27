using Application.DTOs.User;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>查詢單一使用者</summary>
    [HttpPost("get")]
    public async Task<IActionResult> Get([FromBody] GetUserByIdDto dto)
    {
        var result = await _userService.GetByIdAsync(dto);
        if (result is null)
            return NotFound(new { message = "找不到使用者" });

        return Ok(result);
    }

    /// <summary>查詢使用者列表（可帶條件與分頁）</summary>
    [HttpPost("list")]
    public async Task<IActionResult> GetList([FromBody] GetUserListDto dto)
    {
        var result = await _userService.GetListAsync(dto);
        return Ok(result);
    }

    /// <summary>新增使用者</summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var result = await _userService.CreateAsync(dto);
        return Ok(result);
    }

    /// <summary>修改使用者</summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] UpdateUserDto dto)
    {
        var result = await _userService.UpdateAsync(dto);
        return Ok(result);
    }

    /// <summary>刪除使用者（軟刪除）</summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteUserDto dto)
    {
        await _userService.DeleteAsync(dto);
        return Ok(new { message = "刪除成功" });
    }
}