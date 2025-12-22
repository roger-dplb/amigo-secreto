using amigosecreto.Entities;

namespace amigosecreto.Interfaces.GroupMembers;

public interface IGroupMembersRepository
{
    public Task<List<Group>> GetGroupsByUserId(string userId);
    public Task<List<GroupMember>> GetGroupMembersByGroupId(int groupId);
    public Task<GroupMember?> AddGroupMember(GroupMember groupMember);
    public Task<bool> DeleteGroupMember(GroupMember groupMember);
}