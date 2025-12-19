using amigosecreto.Data;
using amigosecreto.Entities;
using Microsoft.EntityFrameworkCore;
namespace amigosecreto.Extensions;

public static class AddInfraestructure
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? string.Empty)
        );
        services.AddIdentityCore<ApplicationUser>().AddEntityFrameworkStores<AppDbContext>();
        return services;
    }
}
