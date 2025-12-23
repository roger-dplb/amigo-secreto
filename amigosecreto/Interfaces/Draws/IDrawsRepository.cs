using amigosecreto.Entities;

namespace amigosecreto.Interfaces.Draws;

public interface IDrawsRepository
{
    public Task<Draw?> AddAsync(Draw draw);
    public Task<Draw?> GetDrawById(int id);
    public Task<bool> DeleteDraw(Draw draw);

    public Task<Draw?> GetDrawByGroupId(int groupId);
}