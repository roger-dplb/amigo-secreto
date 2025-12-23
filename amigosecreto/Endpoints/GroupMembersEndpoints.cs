using amigosecreto.DTOs.GroupMembers;
using amigosecreto.Interfaces.GroupMembers;

namespace amigosecreto.Endpoints;

using Microsoft.AspNetCore.Mvc;


public static class GroupMembersEndpoints
{
    public static void MapGroupMembersEndpoint(this WebApplication app)
    {
        var group = app
            .MapGroup("/groupmembers")
            .WithTags("GroupMembers");

        // 🔹 Buscar grupos de um usuário
        group.MapGet("/user/{userId}", async (
            string userId,
            IGroupMembersService service
        ) =>
        {
            var groups = await service.GetGroupsByUserId(userId);
            return Results.Ok(groups);
        });

        // 🔹 Adicionar usuário a um grupo
        group.MapPost("/", async (
            CreateGroupMemberDto dto,
            IGroupMembersService service
        ) =>
        {
            var result = await service.AddGroupMember(dto);
            return Results.Created($"/groupmembers/{result.UserId}", result);
        });

        // 🔹 Remover usuário do grupo
        group.MapDelete("/{id:int}/{userId:alpha}", async (
            int id,
            string userId,
            IGroupMembersService service
        ) =>
        {
            await service.DeleteGroupMember(id, userId);
            return Results.NoContent();
        });
        group.MapGet("{groupId:int}", async (int groupId, IGroupMembersService service) =>
        {
            var members = await service.GetGroupMembersByGroupId(groupId);
            return Results.Ok(members);
        });
    }
}

