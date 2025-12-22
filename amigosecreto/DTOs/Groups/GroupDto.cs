namespace amigosecreto.DTOs.Groups;

public record GroupDto(
    int Id,
    string Name,
    string? Description,
    string OwnerId);