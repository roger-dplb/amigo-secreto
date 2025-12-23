namespace amigosecreto.DTOs.GroupMembers;

public class GroupMemberDto
{
    public string UserId { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime JoinDate { get; set; }
    public string? UserName { get; set; }
}