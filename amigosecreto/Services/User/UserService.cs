using amigosecreto.DTOs.User;
using amigosecreto.Entities;
using amigosecreto.Exceptions;
using amigosecreto.Interfaces.User;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace amigosecreto.Services.User;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public UserService(UserManager<ApplicationUser> userManager, IMapper mapper)
    {
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<UserDto> GetUserById(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user != null)
        {
            return _mapper.Map<UserDto>(user);
        }

        throw new NotFoundException("Usuario", id);
    }
    



    public async Task<UserDto> CreateUser(CreateUserDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            throw new Exception("Usuario ja existe");
        }

        var newUser = _mapper.Map<ApplicationUser>(dto);
        var result = await _userManager.CreateAsync(newUser, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new Exception($"Erro ao criar usuario: {errors}");
        }

        return _mapper.Map<UserDto>(newUser);
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        var users = _userManager.Users.ToList();
        return _mapper.Map<List<UserDto>>(users);
    }
}