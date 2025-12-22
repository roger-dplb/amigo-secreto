using amigosecreto.Entities;
using AutoMapper;

namespace amigosecreto.Mappers.Groups;

public class GroupsProfile : Profile
{
    public GroupsProfile()
    {
        CreateMap<DTOs.Groups.CreateGroupDto, Group>().ReverseMap();
        CreateMap<Group, DTOs.Groups.GroupDto>().ReverseMap();
        CreateMap<DTOs.Groups.UpdateGroupDto, Group>().ReverseMap();
        CreateMap<Group, DTOs.Groups.UpdateGroupDto>().ReverseMap();
        CreateMap<Group, DTOs.Groups.GroupDto>().ReverseMap();
    }
}