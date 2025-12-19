namespace amigosecreto.Entities;

public class Draw
{
    public int Id { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = default!;

    public DateTime DrawDate { get; set; } = DateTime.UtcNow;
    public decimal? MinGiftValue { get; set; }
}