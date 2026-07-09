using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudyLens.Application.Common.Interfaces;
using StudyLens.Infrastructure.Authentication;
using StudyLens.Infrastructure.Persistence;

namespace StudyLens.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
            });

            // Consider configuring detailed errors and sensitive data logging based on environment
            // options.EnableDetailedErrors();
            // options.EnableSensitiveDataLogging();
        });

        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}
