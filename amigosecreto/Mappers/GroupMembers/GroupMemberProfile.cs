using AutoMapper;

namespace amigosecreto.Mappers.GroupMembers;

public class GroupMemberProfile : Profile
{
    public GroupMemberProfile()
    {
        CreateMap<DTOs.GroupMembers.CreateGroupMemberDto, Entities.GroupMember>().ReverseMap();
        CreateMap<Entities.GroupMember, DTOs.GroupMembers.GroupMemberDto>()
            .ForMember(dest => dest.UserName, opt => opt.Ignore())
            .ReverseMap();
    }
}