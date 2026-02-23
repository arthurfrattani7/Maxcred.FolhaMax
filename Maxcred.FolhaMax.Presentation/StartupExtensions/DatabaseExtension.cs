using Maxcred.FolhaMax.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Maxcred.FolhaMax.Presentation.StartupExtensions;

public static class DatabaseExtension
{
    public static IServiceCollection AddCustomizedDatabase(this IServiceCollection services,  IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<SqlContext>(options => options.UseMySQL(connectionString));

        return services;
    }
}