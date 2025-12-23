using amigosecreto.Entities;

namespace amigosecreto.Interfaces.DrawResults;

public interface IDrawResultsRepository
{
    public Task<DrawResult?> AddDrawResult(DrawResult drawResult);
    public Task<List<DrawResult>> GetDrawResultsByDrawId(int drawId);
}