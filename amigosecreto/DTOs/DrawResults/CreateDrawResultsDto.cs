using amigosecreto.DTOs.GroupMembers;
using amigosecreto.Entities;

namespace amigosecreto.DTOs.DrawResults;

public class CreateDrawResultsDto
{
    public int DrawId { get; set; }
    public List<GroupMemberDto> Users { get; set; } = new();
}