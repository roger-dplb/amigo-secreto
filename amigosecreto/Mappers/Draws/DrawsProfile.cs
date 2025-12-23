using amigosecreto.DTOs.Draws;
using amigosecreto.Entities;
using AutoMapper;

namespace amigosecreto.Mappers.Draws;

public class DrawsProfile : Profile
{
    public DrawsProfile()
    {
        CreateMap<Draw, DrawDto>().ReverseMap();
        CreateMap<CreateDrawDto, Draw>().ReverseMap();

    }
}