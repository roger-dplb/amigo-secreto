using amigosecreto.DTOs.Draws;
using amigosecreto.Interfaces.Draws;
using amigosecreto.Interfaces.User;

namespace amigosecreto.Endpoints;

public static class DrawsEndpoints
{
    public static void MapDrawsEndpoints(this WebApplication app)
    {
        var draws = app.MapGroup("/draws").WithTags("Draws");

        draws.MapGet("/{id:int}", GetDrawById);
        draws.MapPost("/", CreateDraw);
        draws.MapDelete("/{id:int}", DeleteDraw);
    }

    private static async Task<IResult> CreateDraw(HttpContext context, IDrawsService drawsService, CreateDrawDto drawDto)
    {
        var draw = await drawsService.CreateDraw(drawDto);
        return Results.Created($"draws/{draw.Id}", draw);
    }

    private static Task GetDrawById(HttpContext context, IDrawsService drawsService, int id)

    {
        return drawsService.GetDrawById(id);
    }
    private static Task DeleteDraw(HttpContext context, IDrawsService drawsService, int id)
    {
        return drawsService.DeleteDraw(id);
    }
}