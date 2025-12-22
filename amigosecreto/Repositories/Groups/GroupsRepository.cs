using amigosecreto.Data;
using amigosecreto.Entities;
using amigosecreto.Interfaces.Groups;
using Microsoft.EntityFrameworkCore;

namespace amigosecreto.Repositories.Groups;

public class GroupsRepository (AppDbContext dbContext): IGroupsRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    public async Task<Group?> GetGroupById(int id)
    {
       return await _dbContext.Groups.FindAsync(id);
    }

    public async Task<List<Group>> GetGroupsByUserId(string userId)
    {
        return await _dbContext.Groups
            .Where(g => g.OwnerId == userId)
            .ToListAsync();
    }

    public async Task<Group?> CreateGroup(Group group)
    {
        _dbContext.Groups.Add(group);
        await _dbContext.SaveChangesAsync();
        
        return group;
    }

    public async Task<bool> DeleteGroup(Group group)
    {
        _dbContext.Groups.Remove(group);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<Group?> UpdateGroup(Group group)
    {
        _dbContext.Groups.Update(group);
        await _dbContext.SaveChangesAsync();
        return group;
    }
}