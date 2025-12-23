using amigosecreto.DTOs.GroupMembers;
using amigosecreto.DTOs.Groups;
using amigosecreto.Entities;
using amigosecreto.Exceptions;
using amigosecreto.Interfaces.GroupMembers;
using AutoMapper;

namespace amigosecreto.Services.GroupMembers;

public class GroupMembersService(IGroupMembersRepository repository, IMapper mapper) : IGroupMembersService
{
    private readonly IGroupMembersRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    public async Task<List<GroupDto>> GetGroupsByUserId(string userId)
    {
        var groups = await _repository.GetGroupsByUserId(userId);
        if (groups == null)
        {
            throw new NotFoundException("No groups found for the user.", userId);
        }
        return _mapper.Map<List<GroupDto>>(groups);
    }

    public async Task<GroupMemberDto> AddGroupMember(CreateGroupMemberDto dto)
    {
        var groupMember = _mapper.Map<GroupMember>(dto);
        var createdGroupMember = await _repository.AddGroupMember(groupMember);
        if (createdGroupMember == null)
        {
            throw new Exception("Erro ao adicionar membro ao grupo");
        }
        return _mapper.Map<GroupMemberDto>(createdGroupMember);
    }

    public async Task<bool> DeleteGroupMember(int groupId, string userId)
    {
        var groupMembers = await _repository.GetGroupMembersByGroupId(groupId);
        var groupMember = groupMembers.FirstOrDefault(gm => gm.UserId == userId);
        if (groupMember == null)
        {
            throw new NotFoundException("GroupMember", $"{groupId} - {userId}");
        }
        return await _repository.DeleteGroupMember(groupMember);
    }

    public async Task<List<GroupMemberDto>> GetGroupMembersByGroupId(int groupId)
    {
        var groupMembers = await _repository.GetGroupMembersByGroupId(groupId);
        if (groupMembers == null || !groupMembers.Any())
        {
            throw new NotFoundException("No members found for the group.", groupId);
        }
        return _mapper.Map<List<GroupMemberDto>>(groupMembers);
    }
}

