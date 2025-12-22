namespace amigosecreto.DTOs.GroupMembers;

public class CreateGroupMemberDto
{
    public string UserId { get; set; }
    public int GroupId { get; set; }
    public bool IsAdmin { get; set; }
}