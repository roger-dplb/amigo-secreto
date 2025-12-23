using amigosecreto.DTOs.DrawResults;
using amigosecreto.DTOs.Draws;
using amigosecreto.Entities;
using amigosecreto.Exceptions;
using amigosecreto.Interfaces.DrawResults;
using amigosecreto.Interfaces.Draws;
using amigosecreto.Interfaces.GroupMembers;
using amigosecreto.Interfaces.User;
using amigosecreto.Services.GroupMembers;
using amigosecreto.Services.User;
using AutoMapper;

namespace amigosecreto.Services.Draws;

public class DrawsService(IDrawsRepository repository, IMapper mapper, IUserService userService, IGroupMembersService groupMembersService, IDrawResultsService drawResultsService) : IDrawsService
{
    private readonly IDrawsRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    public async Task<DrawDto> GetDrawById(int id)
    {
        var draw = await _repository.GetDrawById(id);
        if (draw == null)
        {
            throw new NotFoundException("Draw", id);
        }
        return _mapper.Map<DrawDto>(draw);
    }

    public async Task<DrawDto> CreateDraw(CreateDrawDto drawDto)
    {
        var draw = new Draw()
        {
            DrawDate = drawDto.DrawDate,
            GroupId = drawDto.GroupId,
            MinGiftValue = drawDto.MinGiftValue,
            Name = drawDto.Name
        };
        var drawExists = await _repository.GetDrawByGroupId(draw.GroupId);
        if (drawExists != null)
        {
            throw new Exception("A draw for this group already exists.");
        }
        var createdDraw = await _repository.AddAsync(draw);
        var usersInGroup = await groupMembersService.GetGroupMembersByGroupId(draw.GroupId);
        {

        }
        if (createdDraw != null)
        {
            var newDraw = new CreateDrawResultsDto
            {
                DrawId = createdDraw.Id,
                Users = usersInGroup
            };
            var drawResult = await drawResultsService.AddDrawResult(newDraw);
            if (drawResult == false)
            {
                throw new Exception("Failed to create draw results.");
            }
            return new DrawDto(GroupId: createdDraw.GroupId, DrawDate: createdDraw.DrawDate, MinGiftValue: createdDraw.MinGiftValue, Id: createdDraw.Id, Name: createdDraw.Name);

        }

        throw new Exception("Failed to create draw.");

    }

    public async Task<bool> DeleteDraw(int id)
    {
        var draw = await _repository.GetDrawById(id);
        if (draw == null)
        {
            throw new NotFoundException("Draw", id);
        }
        return await _repository.DeleteDraw(draw);
    }
}