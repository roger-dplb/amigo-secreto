using amigosecreto.DTOs.Groups;

namespace amigosecreto.Interfaces.Groups;

public interface IGroupsService
{
    public Task<GroupDto> GetGroupById(int id);
    public Task<List<GroupDto>> GetGroupsByUserId(string userId);
    public Task<GroupDto> CreateGroup(CreateGroupDto group);
    public Task<bool> DeleteGroup(int groupId);
    public Task<GroupDto> UpdateGroup(UpdateGroupDto group);
}