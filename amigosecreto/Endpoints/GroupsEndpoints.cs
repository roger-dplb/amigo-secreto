using amigosecreto.DTOs.Groups;
using amigosecreto.Interfaces.Groups;

namespace amigosecreto.Endpoints;

public static class GroupsEndpoints 

{
    public static void MapGroupsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/groups").WithTags("Groups");
        group.MapGet("{userId}", GetGroupsByUserId);
        group.MapGet("/{id:int}", GetGroupById);
        group.MapPost("", CreateGroup);
        group.MapPut("/{id:int}", UpdateGroup);
        group.MapDelete("/{id:int}", DeleteGroup);
    }

    private static async Task<IResult> GetGroupsByUserId(string userId, IGroupsService groupsService)
    {
        var groups = await groupsService.GetGroupsByUserId(userId);
        return Results.Ok(groups);
    }
    private static async Task<IResult> GetGroupById(int id, IGroupsService groupsService)
    {
        var group = await groupsService.GetGroupById(id);
        return Results.Ok(group);
    }

    private static async Task<IResult> CreateGroup(CreateGroupDto group, IGroupsService groupsService)
    {
        var createdGroup = await groupsService.CreateGroup(group);
        return Results.Created($"/groups/{createdGroup.Id}", createdGroup);
    }
    private static async Task<IResult> UpdateGroup(UpdateGroupDto group, IGroupsService groupsService)
    {
        var updatedGroup = await groupsService.UpdateGroup(group);
        return Results.Ok(updatedGroup);
    }
    private static async Task<IResult> DeleteGroup(int id, IGroupsService groupsService)
    {
        await groupsService.DeleteGroup(id);
        return Results.NoContent();
    }
    
}