namespace amigosecreto.Entities;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string OwnerId { get; set; }
    public ApplicationUser Owner { get; set; }
}