using Application.DTOs.User;
using Domain.Entities;

namespace Application.Mappings;

public static class UserMappings
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Id, user.Name,  user.Email, user.Phone);
    }

    public static User ToEntity(this CreateUserDto dto)
    {
        return new Domain.Entities.User
        {
        };
    }
}
