using Microsoft.Extensions.DependencyInjection;

namespace StudyLens.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Application layer services will be registered here
        return services;
    }
}
