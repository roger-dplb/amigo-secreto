namespace amigosecreto.DTOs.Gifts;

public class CreateGiftDto
{
    public required string Name { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
    public required string UserId { get; set; }


}