namespace amigosecreto.Entities;

public class DrawResult
{
    public int Id { get; set; }

    public int DrawId { get; set; }
    public Draw Draw { get; set; } = default!;

    public string GiverId { get; set; } = default!;
    public ApplicationUser Giver { get; set; } = default!;

    public string ReceiverId { get; set; } = default!;
    public ApplicationUser Receiver { get; set; } = default!;
}