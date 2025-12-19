using amigosecreto.Data;
using amigosecreto.Entities;
using amigosecreto.Interfaces.Gifts;
using Microsoft.EntityFrameworkCore;

namespace amigosecreto.Repositories.Gifts;

public class GiftsRepository(AppDbContext context) : IGiftsRepository
{
    private readonly AppDbContext _context = context;

    public async Task<Gift?> GetGiftById(int id)
    {
        return await _context.Gifts.FindAsync(id);
    }
    public async Task<List<Gift>> GetGiftsByUserId(string userId)
    {
        return await _context.Gifts.Where(gift => gift.UserId == userId).ToListAsync();
    }

    public async Task<Gift?> CreateGift(Gift gift)
    {
        _context.Gifts.Add(gift);
        await _context.SaveChangesAsync();
        return gift;
    }

    public async Task<bool> DeleteGift(Gift gift)
    {
         _context.Gifts.Remove(gift);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Gift?> UpdateGift(Gift gift)
    {
        _context.Gifts.Update(gift);
        await _context.SaveChangesAsync();
        return gift;
    }
}

    