using amigosecreto.DTOs.Gifts;
using amigosecreto.Entities;
using amigosecreto.Exceptions;
using amigosecreto.Interfaces.Gifts;
using AutoMapper;

namespace amigosecreto.Services.Gifts;

public class GiftsService(IGiftsRepository repository, IMapper mapper) : IGiftsService
{
    private readonly IGiftsRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    public async Task<List<GiftsDto>> GetGiftsByUserId(string userId)
    {
        var gifts = await _repository.GetGiftsByUserId(userId);
        return _mapper.Map<List<GiftsDto>>(gifts);
    }

    public async Task<GiftsDto> GetGiftById(int id)
    {
        var gift = await _repository.GetGiftById(id);
        if (gift == null)
        {
            throw new NotFoundException("Gift", id);
        }
        return _mapper.Map<GiftsDto>(gift);
    }

    public async Task<GiftsDto> CreateGift(CreateGiftDto gift)
    {
        var newGift = _mapper.Map<Gift>(gift);
        var createdGift = await _repository.CreateGift(newGift);
        return _mapper.Map<GiftsDto>(createdGift);
    }

    public async Task DeleteGift(int id)
    {
        var giftExists = await _repository.GetGiftById(id);
        if (giftExists == null)
        {
            throw new NotFoundException("Gift", id);
        }
        ;
        await _repository.DeleteGift(giftExists);

    }

    public async Task<GiftsDto> UpdateGift(int id, UpdateGiftDto gift)
    {
        var giftExists = await _repository.GetGiftById(id);
        if (giftExists == null)
        {
            throw new NotFoundException("Gift", id);
        }
        ;
        _mapper.Map(gift, giftExists);
        var updatedGift = await _repository.UpdateGift(giftExists);
        return _mapper.Map<GiftsDto>(updatedGift);
    }
}