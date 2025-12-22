using amigosecreto.Entities;

namespace amigosecreto.Interfaces.Groups;

public interface IGroupsRepository
{
    public Task<Group?> GetGroupById(int id);
    public Task<List<Group>> GetGroupsByUserId(string userId);
    public Task<Group?> CreateGroup(Group group);
    public Task<bool> DeleteGroup(Group group);
    public Task<Group?> UpdateGroup(Group group);
    
}