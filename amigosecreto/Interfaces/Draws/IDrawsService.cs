using amigosecreto.DTOs.Draws;

namespace amigosecreto.Interfaces.Draws;

public interface IDrawsService
{
    public Task<DrawDto> GetDrawById(int id);
    public Task<DrawDto> CreateDraw(CreateDrawDto drawDto);
    public Task<bool> DeleteDraw(int id);
}