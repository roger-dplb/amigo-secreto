using amigosecreto.DTOs.GroupMembers;
using amigosecreto.DTOs.User;
using amigosecreto.Entities;

namespace amigosecreto.Mappers.User;

using AutoMapper;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<ApplicationUser, UserDto>().ReverseMap();
        CreateMap<CreateUserDto, ApplicationUser>().ReverseMap();
        CreateMap<UserDto, GroupMemberDto>().ReverseMap();
    }
}
