using AutoMapper;

namespace amigosecreto.Mappers.Gifts;

public class GiftsProfile : Profile
{
    public GiftsProfile()
    {
        CreateMap<Entities.Gift, DTOs.Gifts.GiftsDto>().ReverseMap();
        CreateMap<DTOs.Gifts.CreateGiftDto, Entities.Gift>().ReverseMap();
        CreateMap<DTOs.Gifts.UpdateGiftDto, Entities.Gift>().ReverseMap();
    }
}