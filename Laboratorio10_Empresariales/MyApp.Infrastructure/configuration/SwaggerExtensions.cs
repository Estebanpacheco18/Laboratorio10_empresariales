using Microsoft.Extensions.DependencyInjection;

namespace MyApp.Infrastructure.Configuration;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Laboratorio10 API",
                Version = "v1",
                Description = "API para gestionar recursos."
            });
        });

        return services;
    }
}