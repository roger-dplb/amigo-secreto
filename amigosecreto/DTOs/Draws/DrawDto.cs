namespace amigosecreto.DTOs.Draws;

public record DrawDto(int Id,
    string Name,
    int GroupId,
    DateTime DrawDate,
    decimal? MinGiftValue
    )
{ }