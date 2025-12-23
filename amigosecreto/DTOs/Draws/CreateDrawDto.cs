namespace amigosecreto.DTOs.Draws;

public class CreateDrawDto
{
    public string Name { get; set; }
    public int GroupId { get; set; }
    public decimal? MinGiftValue { get; set; }
    public DateTime DrawDate { get; set; }
}