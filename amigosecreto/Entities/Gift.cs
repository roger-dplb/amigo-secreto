namespace amigosecreto.Entities;

public class Gift
{

    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; } 
    public string? Url { get; set; } 
    public string UserId { get; set; } //FK
    public ApplicationUser User { get; set; } // Navigation property
}