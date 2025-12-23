using amigosecreto.DTOs.GroupMembers;
using amigosecreto.DTOs.Groups;

namespace amigosecreto.Interfaces.GroupMembers;

public interface IGroupMembersService
{
    public Task<List<GroupDto>> GetGroupsByUserId(string userId);
    public Task<GroupMemberDto> AddGroupMember(CreateGroupMemberDto dto);
    public Task<bool> DeleteGroupMember(int groupId, string userId);
    public Task<List<GroupMemberDto>> GetGroupMembersByGroupId(int groupId);


}