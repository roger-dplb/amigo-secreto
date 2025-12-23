using amigosecreto.Data;
using amigosecreto.Entities;
using amigosecreto.Interfaces.Draws;
using Microsoft.EntityFrameworkCore;

namespace amigosecreto.Repositories.Draws;

public class DrawsRepository(AppDbContext dbContext) : IDrawsRepository

{
    private readonly AppDbContext _dbContext = dbContext;
    public async Task<Draw?> AddAsync(Draw draw)
    {
        await _dbContext.Draws.AddAsync(draw);
        await _dbContext.SaveChangesAsync();
        return draw;
    }

    public async Task<Draw?> GetDrawById(int id)
    {
        return await _dbContext.Draws.FindAsync(id);
    }

    public async Task<bool> DeleteDraw(Draw draw)
    {
        _dbContext.Draws.Remove(draw);
        await _dbContext.SaveChangesAsync();
        return true;
    }


    public async Task<Draw?> GetDrawByGroupId(int groupId) =>
        await _dbContext.Draws
            .FirstOrDefaultAsync(d => d.GroupId == groupId);
}