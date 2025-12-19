using Microsoft.AspNetCore.Identity;

namespace amigosecreto.Entities;

public class ApplicationUser : IdentityUser
{
    public ICollection<Gift> Gifts { get; set; }
}