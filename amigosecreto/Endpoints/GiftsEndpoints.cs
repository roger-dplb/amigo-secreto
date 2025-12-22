using amigosecreto.DTOs.Gifts;
using amigosecreto.Interfaces.Gifts;

namespace amigosecreto.Endpoints;

public static class GiftsEndpoints
{
    public static void MapGiftsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("").WithTags("Gifts");
        group.MapGet("/users/{userId}/gifts", GetGiftByUserId);
        group.MapGet("/gifts/{id:int}", GetGiftById);
        group.MapPost("/gifts", CreateGift);
        group.MapPatch("/gifts/{id:int}", UpdateGift);
        group.MapDelete("/gifts/{id:int}", DeleteGift);
    }
    private static async Task<IResult> GetGiftByUserId(string userId, IGiftsService giftsService)
    {
        var gifts = await giftsService.GetGiftsByUserId(userId);
        return Results.Ok(gifts);
    }
    private static async Task<IResult> GetGiftById(int id, IGiftsService giftsService)
    {
        var gift = await giftsService.GetGiftById(id);
        return Results.Ok(gift);
    }

    private static async Task<IResult> CreateGift(CreateGiftDto gift, IGiftsService giftsService)
    {
        var createdGift = await giftsService.CreateGift(gift);
        return Results.Created($"/gifts/{createdGift.Id}", createdGift);
    }

    private static async Task<IResult> UpdateGift(int id, UpdateGiftDto gift, IGiftsService giftsService)
    {
        var updatedGift = await giftsService.UpdateGift(id, gift);
        return Results.Ok(updatedGift);
    }
    private static async Task<IResult> DeleteGift(int id, IGiftsService giftsService)
    {
        await giftsService.DeleteGift(id);
        return Results.NoContent();
    }
}