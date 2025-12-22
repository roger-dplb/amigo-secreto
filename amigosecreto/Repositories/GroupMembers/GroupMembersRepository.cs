using amigosecreto.Data;
using amigosecreto.Entities;
using amigosecreto.Interfaces.GroupMembers;
using Microsoft.EntityFrameworkCore;

namespace amigosecreto.Repositories.GroupMembers;

public class GroupMembersRepository (AppDbContext dbContext) : IGroupMembersRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    public async Task<List<Group>> GetGroupsByUserId(string userId)
    {
        var groupIds = await _dbContext.GroupMembers
            .Where(gm => gm.UserId == userId)
            .Select(gm => gm.GroupId)
            .Distinct()
            .ToListAsync();

        if (groupIds.Count == 0)
            return new List<Group>();

        return await _dbContext.Groups
            .Where(g => groupIds.Contains(g.Id))
            .ToListAsync();
    }

    public async Task<List<GroupMember>> GetGroupMembersByGroupId(int groupId)
    {
        return await _dbContext.GroupMembers
            .Where(gm => gm.GroupId == groupId)
            .ToListAsync();
    }

    public async Task<GroupMember?> AddGroupMember(GroupMember groupMember)
    {
        _dbContext.GroupMembers.Add(groupMember);
        await _dbContext.SaveChangesAsync();
        return groupMember;
    }

    public async Task<bool> DeleteGroupMember(GroupMember groupMember)
    {
        _dbContext.GroupMembers.Remove(groupMember);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}