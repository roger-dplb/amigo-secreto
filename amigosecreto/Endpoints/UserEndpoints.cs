using amigosecreto.DTOs.User;
using amigosecreto.Interfaces.User;

namespace amigosecreto.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/users").WithTags("Users");
        group.MapGet("/{id:guid}", GetById);
        group.MapPost("/", Create);
        group.MapGet("", GetUsers);

    }

    private static async Task<IResult> GetById(string id, IUserService userService)
    {
        var user = await userService.GetUserById(id);
        return Results.Ok(user);
    }
    private static async Task<IResult> Create(CreateUserDto dto, IUserService userService)
    {
        var user = await userService.CreateUser(dto);
        return Results.Created($"/users/{user.Id}", user);
    }

    private static async Task<IResult> GetUsers(IUserService userService)
    {
        return await userService.GetUsersAsync() is List<UserDto> users
            ? Results.Ok(users)
            : Results.NotFound();
    }
}