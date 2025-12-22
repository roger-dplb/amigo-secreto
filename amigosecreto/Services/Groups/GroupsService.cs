using amigosecreto.DTOs.GroupMembers;
using amigosecreto.DTOs.Groups;
using amigosecreto.Entities;
using amigosecreto.Exceptions;
using amigosecreto.Interfaces.GroupMembers;
using amigosecreto.Interfaces.Groups;
using amigosecreto.Interfaces.User;
using AutoMapper;

namespace amigosecreto.Services.Groups;

public class GroupsService(IGroupsRepository repository, IMapper mapper, IUserService userService, IGroupMembersRepository groupMembersRepository) : IGroupsService
{
    private readonly IGroupsRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly IUserService _userService = userService;
    public async Task<GroupDto> GetGroupById(int id)
    {
        var group = _repository.GetGroupById(id);
        if (group == null)
        {
            throw new NotFoundException("Group", id);
        }
        return _mapper.Map<GroupDto>(group);
    }

    public async Task<List<GroupDto>> GetGroupsByUserId(string userId)
    {
        var groups = await _repository.GetGroupsByUserId(userId);
        if (groups == null || !groups.Any())
        {
            throw new NotFoundException("Groups for User", userId);
        }
        return _mapper.Map<List<GroupDto>>(groups);
    }

    public async Task<GroupDto> CreateGroup(CreateGroupDto dto)
    {
        var ownerId = await _userService.GetUserById(dto.OwnerId);
        if (ownerId == null)
        {
            throw new NotFoundException("User", dto.OwnerId);
        }
        var groupEntity = _mapper.Map<Group>(dto);
        var createdGroup = await _repository.CreateGroup(groupEntity);
        if (createdGroup == null)
        {
            throw new Exception("Erro ao criar grupo");
        }
        var groupMember = new GroupMember
        {
            GroupId = createdGroup.Id,
            UserId = dto.OwnerId,
            IsAdmin = true
        };
        await groupMembersRepository.AddGroupMember(groupMember);
        return _mapper.Map<GroupDto>(createdGroup);
    }

    public async Task<bool> DeleteGroup(int groupId)
    {
        var groupExists = await _repository.GetGroupById(groupId);
        if (groupExists == null)
        {
            throw new NotFoundException("Group", groupId);
        }
        ;
        return await _repository.DeleteGroup(groupExists);
    }

    public async Task<GroupDto> UpdateGroup(UpdateGroupDto group)
    {
        var groupExists = await _repository.GetGroupById(group.Id);
        if (groupExists == null)
        {
            throw new NotFoundException("Group", group.Id);
        }
        var groupEntity = _mapper.Map<Group>(group);
        var updatedGroup = await _repository.UpdateGroup(groupEntity);
        if (updatedGroup == null)
        {
            throw new Exception("Erro ao atualizar grupo");
        }
        return _mapper.Map<GroupDto>(updatedGroup);
    }
}