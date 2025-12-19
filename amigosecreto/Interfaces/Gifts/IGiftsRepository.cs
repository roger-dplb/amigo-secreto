using amigosecreto.Entities;

namespace amigosecreto.Interfaces.Gifts;

public interface IGiftsRepository
{
    public Task<Gift?> GetGiftById(int id);
    public Task<List<Gift>> GetGiftsByUserId(string userId);
    public Task<Gift?> CreateGift(Gift gift);
    public Task<bool> DeleteGift(Gift gift);
    public Task<Gift?> UpdateGift(Gift gift);
}