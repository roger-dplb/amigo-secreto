namespace amigosecreto.DTOs.Groups;

public class UpdateGroupDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? OwnerId { get; set; }
    public int Id { get; set; }
}