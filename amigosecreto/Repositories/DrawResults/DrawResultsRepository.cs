using amigosecreto.Data;
using amigosecreto.Entities;
using amigosecreto.Interfaces.DrawResults;
using Microsoft.EntityFrameworkCore;

namespace amigosecreto.Repositories.DrawResults;

public class DrawResultsRepository(AppDbContext dbContext) : IDrawResultsRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    public async Task<DrawResult?> AddDrawResult(DrawResult drawResult)
    {
        await _dbContext.DrawResults.AddAsync(drawResult);
        await _dbContext.SaveChangesAsync();
        return drawResult;
    }

    public async Task<List<DrawResult>> GetDrawResultsByDrawId(int drawId)

    {
        return await _dbContext.DrawResults
            .Where(dr => dr.DrawId == drawId)
            .ToListAsync();
    }
}