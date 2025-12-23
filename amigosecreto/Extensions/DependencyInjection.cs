using amigosecreto.Interfaces.DrawResults;
using amigosecreto.Interfaces.Draws;
using amigosecreto.Interfaces.Gifts;
using amigosecreto.Interfaces.GroupMembers;
using amigosecreto.Interfaces.Groups;
using amigosecreto.Interfaces.User;
using amigosecreto.Repositories.DrawResults;
using amigosecreto.Repositories.Draws;
using amigosecreto.Repositories.Gifts;
using amigosecreto.Repositories.GroupMembers;
using amigosecreto.Repositories.Groups;
using amigosecreto.Services.DrawResults;
using amigosecreto.Services.Draws;
using amigosecreto.Services.Gifts;
using amigosecreto.Services.GroupMembers;
using amigosecreto.Services.Groups;
using amigosecreto.Services.User;

namespace amigosecreto.Extensions;


public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGiftsRepository, GiftsRepository>();
        services.AddScoped<IGiftsService, GiftsService>();
        services.AddScoped<IGroupsService, GroupsService>();
        services.AddScoped<IGroupsRepository, GroupsRepository>();
        services.AddScoped<IGroupMembersRepository, GroupMembersRepository>();
        services.AddScoped<IGroupMembersService, GroupMembersService>();
        services.AddScoped<IDrawResultsRepository, DrawResultsRepository>();
        services.AddScoped<IDrawResultsService, DrawResultsService>();
        services.AddScoped<IDrawsService, DrawsService>();
        services.AddScoped<IDrawsRepository, DrawsRepository>();

        // outros services de aplicação aqui

        return services;
    }
}