using amigosecreto.DTOs.User;
using amigosecreto.Entities;

namespace amigosecreto.Interfaces.User;

public interface IUserService
{

    Task<UserDto> GetUserById(string id);
    Task<UserDto> CreateUser(CreateUserDto user);
    Task<List<UserDto>> GetUsersAsync();

}