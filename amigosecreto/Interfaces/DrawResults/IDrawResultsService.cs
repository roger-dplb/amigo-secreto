using amigosecreto.DTOs.DrawResults;
using amigosecreto.Entities;

namespace amigosecreto.Interfaces.DrawResults;

public interface IDrawResultsService
{
    public Task<bool> AddDrawResult(CreateDrawResultsDto dto);
    public Task<List<DrawResult>> GetDrawResultsByDrawId(int drawId);
}