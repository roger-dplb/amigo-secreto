using amigosecreto.Interfaces.Gifts;
using amigosecreto.Interfaces.User;
using amigosecreto.Repositories.Gifts;
using amigosecreto.Services.Gifts;
using amigosecreto.Services.User;

namespace amigosecreto.Extensions;


public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGiftsRepository, GiftsRepository>() ;
        services.AddScoped<IGiftsService, GiftsService>();

        // outros services de aplicação aqui

        return services;
    }
}