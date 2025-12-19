using amigosecreto.DTOs.Gifts;
using amigosecreto.Entities;

namespace amigosecreto.Interfaces.Gifts;

public interface IGiftsService
{
    Task<List<GiftsDto>> GetGiftsByUserId(string userId);
    Task<GiftsDto> GetGiftById(int id);
    Task<GiftsDto> CreateGift(CreateGiftDto dto);
    Task<GiftsDto> UpdateGift(int id, UpdateGiftDto dto);
    Task DeleteGift(int id);

}